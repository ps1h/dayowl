#region header

// DayOwl - MainForm.cs
// 
// Created by: Alistair J R Young (avatar) at 2021/01/24 1:57 AM.
// Updates by: Dimitris Panokostas (midwan)

#endregion

#region using

using DayOwl.Properties;
using Microsoft.Win32;
using System;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.Threading;
using System.Windows.Forms;
using Windows.Win32.UI.Input.KeyboardAndMouse;

#endregion

namespace DayOwl;

public partial class MainForm : Form
{
  private const int MaxNotifyIconTextLength = 63;
  private const int ToggleJigglingHotKeyId = 1;
  private const int HotKeyMessage = 0x0312;
  private const int PowerBroadcastMessage = 0x0218; // WM_POWERBROADCAST
  private const int ResumeSuspendEvent = 0x0007; // PBT_APMRESUMESUSPEND
  private const int ResumeAutomaticEvent = 0x0012; // PBT_APMRESUMEAUTOMATIC
  private const HOT_KEY_MODIFIERS ToggleJigglingHotKeyModifiers = HOT_KEY_MODIFIERS.MOD_CONTROL | HOT_KEY_MODIFIERS.MOD_SHIFT | HOT_KEY_MODIFIERS.MOD_NOREPEAT;
  private const VIRTUAL_KEY ToggleJigglingHotKeyKey = VIRTUAL_KEY.VK_J;
  private const string ToggleJigglingHotKeyText = "Ctrl+Shift+J";

  private bool _hotKeyRegistered;

  /// <summary>
  ///     Constructor for use by the form designer.
  /// </summary>
  public MainForm ()
      : this (false, false, JiggleMode.Normal, false, 1, 1, false, false)
  { }

  public MainForm (bool jiggleOnStartup, bool minimizeOnStartup, JiggleMode jiggleMode, bool randomTimer, int jigglePeriod, int jiggleDistance, bool showSettings, bool respectLockedState)
  {
    this.InitializeComponent ();
    this.cmbJiggleMode.Format += (_, e) =>
    {
      if (e.ListItem is JiggleMode mode)
        e.Value = GetJiggleModeDisplayName (mode);
    };

    // Initialize JiggleMode combo box with enum values
    this.cmbJiggleMode.Items.Clear ();
    foreach (JiggleMode mode in Enum.GetValues<JiggleMode> ())
    {
      _ = this.cmbJiggleMode.Items.Add (mode);
    }

    // Jiggling on startup?
    this.JiggleOnStartup = jiggleOnStartup;

    // Set settings properties
    // We do this by setting the controls, and letting them set the properties.

    this.cbMinimize.Checked = minimizeOnStartup;
    this.cmbJiggleMode.SelectedItem = jiggleMode;
    this.cbRandom.Checked = randomTimer;
    this.cbRespectLockedState.Checked = respectLockedState;

    // Validate jigglePeriod before setting it
    if (jigglePeriod >= this.nudPeriod.Minimum && jigglePeriod <= this.nudPeriod.Maximum)
      this.nudPeriod.Value = jigglePeriod;
    else
      // Handle invalid jigglePeriod value, e.g., set to default or raise an error
      this.nudPeriod.Value = this.nudPeriod.Minimum; // or any default value within the range
    this.JigglePeriod = (int)this.nudPeriod.Value;

    // Validate jiggleDistance before setting it
    if (jiggleDistance >= this.nudDistance.Minimum && jiggleDistance <= this.nudDistance.Maximum)
      this.nudDistance.Value = jiggleDistance;
    else
      // Handle invalid jiggleDistance value, e.g., set to default or raise an error
      this.nudDistance.Value = this.nudDistance.Minimum; // or any default value within the range
    this.JiggleDistance = (int)this.nudDistance.Value;

    // Show settings panel on startup if requested
    if (showSettings)
    {
      this.cbSettings.Checked = true;
      this.panelSettings.Visible = true;
    }

    this.Icon = AppIcon.Get ();

    // UI language selector.
    this.cmbLanguage.Format += (_, e) =>
    {
      if (e.ListItem is string code)
        e.Value = Localization.GetNativeName (code) ?? GetResourceString ("MainForm_LanguageSystem");
    };
    this.PopulateLanguageList ();

    // Scheduled auto-stop settings.
    this.cbAutoStop.Text = GetResourceString ("MainForm_AutoStopLabel");
    this.lblLanguage.Text = GetResourceString ("MainForm_LanguageLabel");
    this.dtpAutoStop.Value = DateTime.Today + ParseAutoStopTime (Settings.Default.AutoStopTime);
    this.cbAutoStop.Checked = Settings.Default.AutoStopEnabled;
    this.AutoStopEnabled = this.cbAutoStop.Checked;
    this.dtpAutoStop.Enabled = this.cbAutoStop.Checked;

    // Tray icons coloured by state: green = jiggling, red = not jiggling; picture chosen in settings.
    this._trayIconStyle = ParseTrayIconStyle (Settings.Default.TrayIconStyle);
    this.lblTrayIcon.Text = GetResourceString ("MainForm_IconLabel");
    this.cbAlwaysInTray.Text = GetResourceString ("MainForm_AlwaysInTrayLabel");
    this.cbAlwaysInTray.Checked = Settings.Default.AlwaysShowTrayIcon;
    this._alwaysShowTrayIcon = this.cbAlwaysInTray.Checked;
    this.CreateStateIcons ();
    this.PopulateIconList ();

    // Settings button text and tooltips for the icon-only buttons.
    this.UpdateSettingsButtonText ();
    this.ApplyToolTips ();

    // Component initial setting
    this.UpdateTrayMenu ();
    this.UpdateTrayIcon ();
  }

  public bool JiggleOnStartup { get; }

  private void MainForm_Load (object sender, EventArgs e)
  {
    SystemEvents.SessionSwitch += this.SystemEvents_SessionSwitch;

    // Listen for an external "--stop-jiggling" invocation asking us to stop, so that can be driven
    // from Task Scheduler (or similar) without building a timer into the app itself.
    this._stopJigglingEvent = new EventWaitHandle (false, EventResetMode.AutoReset, Helpers.StopJigglingEventName);
    this._stopJigglingWait = ThreadPool.RegisterWaitForSingleObject (this._stopJigglingEvent, this.OnStopJigglingRequested, null, Timeout.Infinite, false);

    if (this.JiggleOnStartup)
      this.cbJiggling.Checked = true;

    this.scheduleTimer.Start ();

    if (this.AlwaysShowTrayIcon)
      this.ApplyTrayVisibility ();
  }

  protected override void OnFormClosing (FormClosingEventArgs e)
  {
    SystemEvents.SessionSwitch -= this.SystemEvents_SessionSwitch;

    this._stopJigglingWait?.Unregister (null);
    this._stopJigglingEvent?.Dispose ();

    this.scheduleTimer.Stop ();

    base.OnFormClosing (e);
  }

  private EventWaitHandle? _stopJigglingEvent;

  private RegisteredWaitHandle? _stopJigglingWait;

  private void OnStopJigglingRequested (object? state, bool timedOut)
  {
    if (this.IsDisposed)
      return;

    if (this.InvokeRequired)
    {
      this.BeginInvoke (new WaitOrTimerCallback (this.OnStopJigglingRequested), state, timedOut);
      return;
    }

    this.cbJiggling.Checked = false;
  }

  private void UpdateNotificationAreaText ()
  {
    if (!this.cbJiggling.Checked)
    {
      this.niTray.Text = GetResourceString ("MainForm_TrayNotJiggling");
    }
    else
    {
      var randomSegment = this.RandomTimer ? GetResourceString ("MainForm_TrayRandomSegment") : string.Empty;
      var mode = GetJiggleModeDisplayName (this.JiggleMode);
      var text = string.Format (GetResourceString ("MainForm_TrayStatusFormat"), this.JigglePeriod, randomSegment, mode, this.JiggleDistance);
      var ellipsis = GetResourceString ("MainForm_TrayEllipsis");
      this.niTray.Text = text.Length > MaxNotifyIconTextLength ? text[..(MaxNotifyIconTextLength - ellipsis.Length)] + ellipsis : text;
    }
  }

  private static string GetJiggleModeDisplayName (JiggleMode mode) => mode switch
  {
    JiggleMode.Normal => GetResourceString ("JiggleMode_Normal_DisplayName"),
    JiggleMode.Zen => GetResourceString ("JiggleMode_Zen_DisplayName"),
    JiggleMode.Circle => GetResourceString ("JiggleMode_Circle_DisplayName"),
    JiggleMode.Linear => GetResourceString ("JiggleMode_Linear_DisplayName"),
    _ => mode.ToString ()
  };

  private static string GetResourceString (string key) => Resources.ResourceManager.GetString (key, Resources.Culture) ?? key;

  private void cmdAbout_Click (object sender, EventArgs e) => new AboutBox ().ShowDialog (this);

  private void trayMenu_ClickOpen (object sender, EventArgs e) => this.niTray_DoubleClick (sender, e);

  private void trayMenu_ClickExit (object sender, EventArgs e) => Application.Exit ();

  // Tray menu toggles drive the same controls as the window, so state, saving and the
  // tray icon all stay in one place.
  private void tsmiJiggle_Click (object? sender, EventArgs e) => this.cbJiggling.Checked = !this.cbJiggling.Checked;

  private void tsmiAutoStop_Click (object? sender, EventArgs e) => this.cbAutoStop.Checked = !this.cbAutoStop.Checked;

  private void trayMenu_Opening (object? sender, CancelEventArgs e) => this.UpdateTrayMenu ();

  protected override void OnHandleCreated (EventArgs e)
  {
    base.OnHandleCreated (e);
    this.RegisterToggleJigglingHotKey ();
  }

  protected override void OnHandleDestroyed (EventArgs e)
  {
    this.UnregisterToggleJigglingHotKey ();
    base.OnHandleDestroyed (e);
  }

  private const int SysCommandMessage = 0x0112; // WM_SYSCOMMAND
  private const int MinimizeCommand = 0xF020;   // SC_MINIMIZE

  protected override void WndProc (ref Message m)
  {
    // The title bar's minimize button tucks the owl into the tray, like the in-window button.
    if (m.Msg == SysCommandMessage && (m.WParam.ToInt64 () & 0xFFF0) == MinimizeCommand)
    {
      this.MinimizeToTray ();
      return;
    }

    if (m.Msg == HotKeyMessage && m.WParam == (IntPtr)ToggleJigglingHotKeyId)
      this.cbJiggling.Checked = !this.cbJiggling.Checked;
    else if (m.Msg == PowerBroadcastMessage
        && (m.WParam == (IntPtr)ResumeSuspendEvent || m.WParam == (IntPtr)ResumeAutomaticEvent))
    {
      // If the machine slept through the scheduled stop time, stop now rather than resuming.
      this.EnforceAutoStop ();
      this.RestartJiggleTimerIfActive ();
    }

    base.WndProc (ref m);
  }

  private void RegisterToggleJigglingHotKey ()
  {
    if (this._hotKeyRegistered)
      return;

    this._hotKeyRegistered = Helpers.RegisterHotKey (this.Handle,
        ToggleJigglingHotKeyId,
        ToggleJigglingHotKeyModifiers,
        ToggleJigglingHotKeyKey);

    if (!this._hotKeyRegistered)
    {
      _ = MessageBox.Show (this,
          string.Format (GetResourceString ("MainForm_HotKeyRegistrationFailed"), ToggleJigglingHotKeyText),
          GetResourceString ("AppName"),
          MessageBoxButtons.OK,
          MessageBoxIcon.Warning);
    }
  }

  private void UnregisterToggleJigglingHotKey ()
  {
    if (!this._hotKeyRegistered)
      return;

    Helpers.UnregisterHotKey (this.Handle, ToggleJigglingHotKeyId);
    this._hotKeyRegistered = false;
  }

  #region Property synchronization

  private void cbSettings_CheckedChanged (object sender, EventArgs e)
  {
    this.panelSettings.Visible = this.cbSettings.Checked;
    this.UpdateSettingsButtonText ();
  }

  /// <summary>
  ///     "⚙ Settings ▾" when the panel is closed, "⚙ Settings ▴" when it is open, so it reads as a button
  ///     that expands something rather than an option to tick.
  /// </summary>
  private void UpdateSettingsButtonText () =>
      this.cbSettings.Text = $"⚙ {GetResourceString ("MainForm_SettingsButton")} {(this.cbSettings.Checked ? "▴" : "▾")}";

  private void ApplyToolTips ()
  {
    this.toolTip.SetToolTip (this.cmdAbout, GetResourceString ("MainForm_AboutTooltip"));
    this.toolTip.SetToolTip (this.cmdTrayify, GetResourceString ("MainForm_TrayifyTooltip"));
  }

  private void cbMinimize_CheckedChanged (object sender, EventArgs e) => this.MinimizeOnStartup = this.cbMinimize.Checked;

  private void cmbJiggleMode_SelectedIndexChanged (object sender, EventArgs e)
  {
    if (this.cmbJiggleMode.SelectedItem is JiggleMode mode)
    {
      this.JiggleMode = mode;
      this.Pattern = mode switch
      {
        JiggleMode.Normal => JigglePatterns.Normal,
        JiggleMode.Zen => JigglePatterns.Zen,
        JiggleMode.Circle => JigglePatterns.Circle,
        JiggleMode.Linear => JigglePatterns.Linear,
        _ => throw new ArgumentOutOfRangeException (null, mode, GetResourceString ("Error_NoPatternForMode"))
      };
    }
  }

  private void cbRandom_CheckedChanged (object sender, EventArgs e) => this.RandomTimer = this.cbRandom.Checked;

  private void cbRespectLockedState_CheckedChanged (object sender, EventArgs e) => this.RespectLockedState = this.cbRespectLockedState.Checked;

  private void nudPeriod_ValueChanged (object sender, EventArgs e) => this.JigglePeriod = (int)this.nudPeriod.Value;

  private void nudDistance_ValueChanged (object sender, EventArgs e) => this.JiggleDistance = (int)this.nudDistance.Value;

  #endregion Property synchronization

  #region Do the Jiggle!

  protected (int deltax, int deltay)[] Pattern = null!;
  protected int Step = 0;

  private bool _workstationLocked;

  /// <summary>
  ///     Whether the mouse should currently be jiggled, taking into account both the user's "Jiggling?"
  ///     setting and whether jiggling is being suppressed because the workstation is locked.
  /// </summary>
  private bool JigglingActive => this.cbJiggling.Checked && !(this.RespectLockedState && this._workstationLocked);

  private void cbJiggling_CheckedChanged (object sender, EventArgs e)
  {
    this.ArmAutoStop ();
    this.UpdateJigglingState ();
    this.UpdateTrayMenu ();
    this.UpdateTrayIcon ();
    this.UpdateNotificationAreaText ();
  }

  /// <summary>
  ///     Applies <see cref="JigglingActive" /> to the timer and execution state, without touching
  ///     <c>cbJiggling.Checked</c> itself, so the checkbox (and the tray icon/menu it drives) always
  ///     reflects the user's actual setting rather than a transient lock-induced pause.
  /// </summary>
  private void UpdateJigglingState ()
  {
    if (this.JigglingActive)
      Helpers.StayAwake ();
    else
      Helpers.AllowSleep ();

    this.Step = 0;
    this.jiggleTimer.Enabled = this.JigglingActive;
  }

  /// <summary>
  ///     Forces <see cref="jiggleTimer" /> to stop and restart (rather than just reapplying its current
  ///     <c>Enabled</c> value, which is a no-op if it hasn't changed) and re-asserts the execution state.
  ///     On some Modern Standby (S0 low-power idle) laptops, display-off can silently stop WM_TIMER
  ///     delivery and drop the execution-state request without the process ever being told it happened;
  ///     a genuine resume broadcast is the one reliable signal that it's safe, and worth it, to recover.
  /// </summary>
  private void RestartJiggleTimerIfActive ()
  {
    this.jiggleTimer.Enabled = false;
    this.UpdateJigglingState ();
  }

  private void UpdateTrayMenu ()
  {
    this.tsmiJiggle.Text = GetResourceString ("Tray_Jiggle");
    this.tsmiJiggle.Checked = this.cbJiggling.Checked;

    this.tsmiAutoStop.Text = GetResourceString ("MainForm_AutoStopLabel") + " " + this.AutoStopTime.ToString (@"hh\:mm", CultureInfo.InvariantCulture);
    this.tsmiAutoStop.Checked = this.AutoStopEnabled;

    this.tsmiTrayIcon.Text = GetResourceString ("Tray_Icon");
    this.PopulateTrayIconSubmenu ();
  }

  /// <summary>
  ///     Fills the tray menu's "Icon" submenu with every style, a small preview, and a check on the current one.
  /// </summary>
  private void PopulateTrayIconSubmenu ()
  {
    var items = this.tsmiTrayIcon.DropDownItems;
    var oldItems = new ToolStripItem[items.Count];
    items.CopyTo (oldItems, 0);
    items.Clear ();
    foreach (var old in oldItems)
      old.Dispose ();

    foreach (var style in Enum.GetValues<TrayIconStyle> ())
    {
      var item = new ToolStripMenuItem (GetTrayIconStyleDisplayName (style))
      {
        Checked = style == this._trayIconStyle,
        Image = this.GetIconPreview (style),
        Tag = style
      };
      item.Click += (_, _) => this.cmbTrayIcon.SelectedItem = style;
      _ = items.Add (item);
    }
  }

  private void jiggleTimer_Tick (object sender, EventArgs e)
  {
    // Never jiggle past the scheduled stop time, even if the schedule timer hasn't fired yet.
    if (this.EnforceAutoStop ())
      return;

    // Re-assert on every tick rather than relying on the one call made when jiggling started: cheap,
    // and guards against the execution-state request silently lapsing (observed on some Modern Standby
    // hardware) without our ever being notified.
    Helpers.StayAwake ();

    // Don't jiggle if the user has moved the mouse since the last jiggle, to avoid interfering with user input.
    if (Helpers.HasMouseMoved ())
    {
      return;
    }

    if (this.Step >= this.Pattern.Length)
      this.Step = 0;

    var (deltax, deltay) = this.Pattern[this.Step];
    this.Step++;

    if (this.Step >= this.Pattern.Length)
      this.Step = 0;

    Helpers.Jiggle (deltax, deltay);

    Helpers.UpdateMousePosition ();

    if (this.RandomTimer)
    {
      var newInterval = Random.Shared.Next(1, this.JigglePeriod + 1) * 1000;
      this.lbPeriod.Text = string.Format (GetResourceString ("MainForm_PeriodValueFormat"), newInterval / 1000);
      this.jiggleTimer.Interval = newInterval;
    }
    else
      this.jiggleTimer.Interval = this.JigglePeriod * 1000;
  }

  #endregion Do the Jiggle!

  #region Scheduled auto-stop

  /// <summary>
  ///     The moment at which jiggling must be switched off, or <c>null</c> if no stop is pending. Armed
  ///     each time jiggling is switched on (as the next occurrence of the configured time), so turning
  ///     jiggling on again after the stop time keeps it on until the same time the following day.
  ///     Stored as an absolute moment rather than compared against the clock time of day, so that the
  ///     stop still happens if the machine was asleep or the timer stalled when the time went by.
  /// </summary>
  private DateTime? _autoStopDeadline;

  private bool _autoStopEnabled;

  [DesignerSerializationVisibility (DesignerSerializationVisibility.Hidden)]
  public bool AutoStopEnabled
  {
    get => this._autoStopEnabled;
    set
    {
      this._autoStopEnabled = value;
      Settings.Default.AutoStopEnabled = value;
      Settings.Default.Save ();
      this.ArmAutoStop ();
      this.OnPropertyChanged (nameof (this.AutoStopEnabled));
    }
  }

  [DesignerSerializationVisibility (DesignerSerializationVisibility.Hidden)]
  public TimeSpan AutoStopTime => new (this.dtpAutoStop.Value.Hour, this.dtpAutoStop.Value.Minute, 0);

  private static TimeSpan ParseAutoStopTime (string? value) =>
      TimeSpan.TryParseExact (value, @"hh\:mm", CultureInfo.InvariantCulture, out var time)
      && time >= TimeSpan.Zero && time < TimeSpan.FromDays (1)
          ? time
          : new TimeSpan (23, 0, 0);

  private void cbAutoStop_CheckedChanged (object sender, EventArgs e)
  {
    this.dtpAutoStop.Enabled = this.cbAutoStop.Checked;
    this.AutoStopEnabled = this.cbAutoStop.Checked;
  }

  private void dtpAutoStop_ValueChanged (object sender, EventArgs e)
  {
    Settings.Default.AutoStopTime = this.AutoStopTime.ToString (@"hh\:mm", CultureInfo.InvariantCulture);
    Settings.Default.Save ();
    this.ArmAutoStop ();
  }

  /// <summary>
  ///     (Re)computes <see cref="_autoStopDeadline" /> from the current state and settings.
  /// </summary>
  private void ArmAutoStop ()
  {
    if (!this.AutoStopEnabled || !this.cbJiggling.Checked)
    {
      this._autoStopDeadline = null;
      return;
    }

    var now = DateTime.Now;
    var deadline = now.Date + this.AutoStopTime;
    if (deadline <= now)
      deadline = deadline.AddDays (1);

    this._autoStopDeadline = deadline;
  }

  /// <summary>
  ///     Switches jiggling off if the scheduled stop time has been reached.
  /// </summary>
  /// <returns><c>true</c> if jiggling was stopped.</returns>
  private bool EnforceAutoStop ()
  {
    if (this._autoStopDeadline is not { } deadline || !this.cbJiggling.Checked || DateTime.Now < deadline)
      return false;

    this.cbJiggling.Checked = false;

    if (this.niTray.Visible)
      this.niTray.ShowBalloonTip (5000,
          GetResourceString ("AppName"),
          string.Format (GetResourceString ("MainForm_AutoStopBalloon"), deadline.ToString ("HH:mm", CultureInfo.InvariantCulture)),
          ToolTipIcon.Info);

    return true;
  }

  private void scheduleTimer_Tick (object sender, EventArgs e) => this.EnforceAutoStop ();

  #endregion Scheduled auto-stop

  #region UI language

  private bool _populatingLanguageList;

  private void PopulateLanguageList ()
  {
    this._populatingLanguageList = true;
    try
    {
      this.cmbLanguage.Items.Clear ();
      foreach (var code in Localization.LanguageCodes)
        _ = this.cmbLanguage.Items.Add (code);

      var current = Settings.Default.Language ?? string.Empty;
      this.cmbLanguage.SelectedItem = Array.IndexOf (Localization.LanguageCodes, current) >= 0 ? current : string.Empty;
    }
    finally
    {
      this._populatingLanguageList = false;
    }
  }

  private void cmbLanguage_SelectedIndexChanged (object sender, EventArgs e)
  {
    if (this._populatingLanguageList || this.cmbLanguage.SelectedItem is not string code)
      return;

    if (code == (Settings.Default.Language ?? string.Empty))
      return;

    Settings.Default.Language = code;
    Settings.Default.Save ();

    Localization.Apply (code);
    this.ApplyLocalizedTexts ();
  }

  /// <summary>
  ///     Re-reads every user-visible string for the current UI culture, so a language change takes
  ///     effect immediately without restarting. Only texts are re-applied (not the whole resource set),
  ///     so layout and the state-coloured tray icon are left alone.
  /// </summary>
  private void ApplyLocalizedTexts ()
  {
    var resources = new ComponentResourceManager (typeof (MainForm));

    void SetText (Control control)
    {
      var text = resources.GetString (control.Name + ".Text");
      if (text is not null)
        control.Text = text;
    }

    void SetItemText (ToolStripItem item)
    {
      var text = resources.GetString (item.Name + ".Text");
      if (text is not null)
        item.Text = text;
    }

    this.Text = resources.GetString ("$this.Text") ?? this.Text;

    foreach (var control in new Control[]
             {
               this.cbJiggling, this.cbRandom, this.cbMinimize, this.cbRespectLockedState,
               this.lblPeriodLabel, this.lblDistanceLabel
             })
      SetText (control);

    foreach (var item in new ToolStripItem[] { this.tsmiOpen, this.tsmiExit })
      SetItemText (item);

    this.cbAutoStop.Text = GetResourceString ("MainForm_AutoStopLabel");
    this.lblLanguage.Text = GetResourceString ("MainForm_LanguageLabel");
    this.lblTrayIcon.Text = GetResourceString ("MainForm_IconLabel");
    this.cbAlwaysInTray.Text = GetResourceString ("MainForm_AlwaysInTrayLabel");
    this.UpdateSettingsButtonText ();
    this.ApplyToolTips ();
    this.lbPeriod.Text = string.Format (GetResourceString ("MainForm_PeriodValueFormat"), this.JigglePeriod);

    // Combo boxes format their items on display; re-adding them makes them pick up the new names.
    var mode = this.JiggleMode;
    this.cmbJiggleMode.BeginUpdate ();
    this.cmbJiggleMode.Items.Clear ();
    foreach (JiggleMode m in Enum.GetValues<JiggleMode> ())
      _ = this.cmbJiggleMode.Items.Add (m);
    this.cmbJiggleMode.SelectedItem = mode;
    this.cmbJiggleMode.EndUpdate ();

    this.PopulateLanguageList ();
    this.PopulateIconList ();

    this.UpdateNotificationAreaText ();
  }

  #endregion UI language

  #region Always show in tray

  private bool _alwaysShowTrayIcon;

  /// <summary>
  ///     Retries promotion briefly after the icon is first shown, since Explorer only creates its
  ///     NotifyIconSettings entry for this executable once the icon has appeared.
  /// </summary>
  private System.Windows.Forms.Timer? _promotionRetryTimer;

  private int _promotionRetriesLeft;

  [DesignerSerializationVisibility (DesignerSerializationVisibility.Hidden)]
  public bool AlwaysShowTrayIcon
  {
    get => this._alwaysShowTrayIcon;
    set
    {
      this._alwaysShowTrayIcon = value;
      Settings.Default.AlwaysShowTrayIcon = value;
      Settings.Default.Save ();
      this.OnPropertyChanged (nameof (this.AlwaysShowTrayIcon));

      // Explicitly un-promote when the option is turned off, so the checkbox means what it says.
      if (!value)
        _ = TrayPromotion.SetPromoted (false);

      this.ApplyTrayVisibility ();
    }
  }

  private void cbAlwaysInTray_CheckedChanged (object sender, EventArgs e) => this.AlwaysShowTrayIcon = this.cbAlwaysInTray.Checked;

  /// <summary>
  ///     The tray icon is shown while the window is hidden, and also while it is open if
  ///     <see cref="AlwaysShowTrayIcon" /> is set.
  /// </summary>
  private void ApplyTrayVisibility ()
  {
    this.niTray.Visible = this.AlwaysShowTrayIcon || !this.Visible;
    this.PromoteTrayIconIfWanted ();
  }

  private void PromoteTrayIconIfWanted ()
  {
    if (!this.AlwaysShowTrayIcon || !this.niTray.Visible)
      return;

    if (TrayPromotion.SetPromoted (true))
      return;

    // Explorer hasn't registered the icon yet; try again a few times.
    this._promotionRetriesLeft = 10;
    if (this._promotionRetryTimer is null)
    {
      this._promotionRetryTimer = new System.Windows.Forms.Timer (this.components) { Interval = 1000 };
      this._promotionRetryTimer.Tick += (_, _) =>
      {
        if (TrayPromotion.SetPromoted (true) || --this._promotionRetriesLeft <= 0)
          this._promotionRetryTimer!.Stop ();
      };
    }

    this._promotionRetryTimer.Start ();
  }

  #endregion Always show in tray

  #region Tray icon state

  private Icon? _classicIcon;
  private Icon? _jigglingIcon;
  private Icon? _notJigglingIcon;
  private TrayIconStyle _trayIconStyle;
  private bool _populatingIconList;

  private static TrayIconStyle ParseTrayIconStyle (string? value) =>
      Enum.TryParse<TrayIconStyle> (value, true, out var style) && Enum.IsDefined (style) ? style : TrayIconStyle.Owl;

  /// <summary>
  ///     (Re)builds the green and red tray icons for the current <see cref="_trayIconStyle" />.
  /// </summary>
  private void CreateStateIcons ()
  {
    // The designer-assigned icon is the original mouse; keep it as the source for the Classic style.
    this._classicIcon ??= this.niTray.Icon ?? this.Icon;
    if (this._classicIcon is null)
      return;

    var size = SystemInformation.SmallIconSize;
    var oldJiggling = this._jigglingIcon;
    var oldNotJiggling = this._notJigglingIcon;

    using (var on = TrayIcons.Render (this._trayIconStyle, this._classicIcon, size, TrayIcons.JigglingColor))
      this._jigglingIcon = TrayIcons.ToIcon (on);
    using (var off = TrayIcons.Render (this._trayIconStyle, this._classicIcon, size, TrayIcons.NotJigglingColor))
      this._notJigglingIcon = TrayIcons.ToIcon (off);

    this.UpdateTrayIcon ();

    oldJiggling?.Dispose ();
    oldNotJiggling?.Dispose ();
  }

  private void UpdateTrayIcon ()
  {
    var icon = this.cbJiggling.Checked ? this._jigglingIcon : this._notJigglingIcon;
    if (icon is not null)
      this.niTray.Icon = icon;
  }

  private void PopulateIconList ()
  {
    this._populatingIconList = true;
    try
    {
      this.cmbTrayIcon.BeginUpdate ();
      this.cmbTrayIcon.Items.Clear ();
      foreach (var style in Enum.GetValues<TrayIconStyle> ())
        _ = this.cmbTrayIcon.Items.Add (style);
      this.cmbTrayIcon.SelectedItem = this._trayIconStyle;
      this.cmbTrayIcon.EndUpdate ();
    }
    finally
    {
      this._populatingIconList = false;
    }
  }

  private void cmbTrayIcon_SelectedIndexChanged (object sender, EventArgs e)
  {
    if (this._populatingIconList || this.cmbTrayIcon.SelectedItem is not TrayIconStyle style || style == this._trayIconStyle)
      return;

    this._trayIconStyle = style;
    Settings.Default.TrayIconStyle = style.ToString ();
    Settings.Default.Save ();

    this.CreateStateIcons ();
  }

  private static string GetTrayIconStyleDisplayName (TrayIconStyle style) => GetResourceString ($"TrayIconStyle_{style}_DisplayName");

  /// <summary>
  ///     Draws each entry of the icon list with a small green preview of the icon next to its name.
  /// </summary>
  private void cmbTrayIcon_DrawItem (object? sender, DrawItemEventArgs e)
  {
    e.DrawBackground ();

    if (e.Index >= 0 && this.cmbTrayIcon.Items[e.Index] is TrayIconStyle style && this._classicIcon is not null)
    {
      var side = Math.Min (16, e.Bounds.Height - 2);
      var preview = this.GetIconPreview (style)!;

      var previewBounds = new Rectangle (e.Bounds.Left + 2, e.Bounds.Top + ((e.Bounds.Height - side) / 2), side, side);
      e.Graphics.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.NearestNeighbor;
      e.Graphics.PixelOffsetMode = System.Drawing.Drawing2D.PixelOffsetMode.Half;
      e.Graphics.DrawImage (preview, previewBounds);

      var textBounds = Rectangle.FromLTRB (previewBounds.Right + 4, e.Bounds.Top, e.Bounds.Right, e.Bounds.Bottom);
      TextRenderer.DrawText (e.Graphics,
          GetTrayIconStyleDisplayName (style),
          e.Font ?? this.cmbTrayIcon.Font,
          textBounds,
          e.ForeColor,
          TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.EndEllipsis);
    }

    e.DrawFocusRectangle ();
  }

  private readonly System.Collections.Generic.Dictionary<TrayIconStyle, Bitmap> _iconPreviews = new ();

  /// <summary>
  ///     A small green preview of a tray icon style, cached; shared by the settings list and the tray menu.
  /// </summary>
  private Bitmap? GetIconPreview (TrayIconStyle style)
  {
    if (this._classicIcon is null)
      return null;

    if (!this._iconPreviews.TryGetValue (style, out var preview))
    {
      preview = TrayIcons.Render (style, this._classicIcon, new Size (16, 16), TrayIcons.JigglingColor);
      this._iconPreviews[style] = preview;
    }

    return preview;
  }

  #endregion Tray icon state

  private void SystemEvents_SessionSwitch (object sender, SessionSwitchEventArgs e)
  {
    if (e.Reason != SessionSwitchReason.SessionLock && e.Reason != SessionSwitchReason.SessionUnlock)
      return;

    if (this.IsDisposed)
      return;

    // SetThreadExecutionState (called from UpdateJigglingState via Helpers.StayAwake/AllowSleep) is
    // per-thread, so it must be set and cleared from the same (UI) thread. SystemEvents raises this
    // event on its own thread, so marshal to the UI thread before touching it.
    if (this.InvokeRequired)
    {
      this.BeginInvoke (new Action<object, SessionSwitchEventArgs> (this.SystemEvents_SessionSwitch), sender, e);
      return;
    }

    this._workstationLocked = e.Reason == SessionSwitchReason.SessionLock;

    if (this.RespectLockedState)
      this.UpdateJigglingState ();
  }

  #region Minimize and restore

  private void cmdTrayify_Click (object sender, EventArgs e) => this.MinimizeToTray ();

  private void niTray_DoubleClick (object sender, EventArgs e) => this.RestoreFromTray ();

  private void MinimizeToTray ()
  {
    this.Visible = false;
    this.ShowInTaskbar = false;
    this.niTray.Visible = true;
    this.PromoteTrayIconIfWanted ();

    this.UpdateNotificationAreaText ();
  }

  private void RestoreFromTray ()
  {
    this.Visible = true;
    this.ShowInTaskbar = true;
    this.niTray.Visible = this.AlwaysShowTrayIcon;
  }

  #endregion Minimize and restore

  #region Settings property backing fields

  private int _jigglePeriod;

  private bool _minimizeOnStartup;

  private bool _randomTimer;

  private JiggleMode _jiggleMode;

  private int _jiggleDistance;

  private bool _respectLockedState;

  #endregion Settings property backing fields

  #region Settings properties

  [DesignerSerializationVisibility (DesignerSerializationVisibility.Hidden)]

  public bool MinimizeOnStartup
  {
    get => this._minimizeOnStartup;
    set
    {
      this._minimizeOnStartup = value;
      Settings.Default.MinimizeOnStartup = value;
      Settings.Default.Save ();
      this.OnPropertyChanged (nameof (this.MinimizeOnStartup));
    }
  }

  [DesignerSerializationVisibility (DesignerSerializationVisibility.Hidden)]

  public bool RandomTimer
  {
    get => this._randomTimer;
    set
    {
      this._randomTimer = value;
      Settings.Default.RandomTimer = value;
      Settings.Default.Save ();
      this.OnPropertyChanged (nameof (this.RandomTimer));
    }
  }

  [DesignerSerializationVisibility (DesignerSerializationVisibility.Hidden)]

  public JiggleMode JiggleMode
  {
    get => this._jiggleMode;
    set
    {
      // Validate that the value is a defined enum value
      if (!Enum.IsDefined (value))
        throw new ArgumentOutOfRangeException (nameof (value), value, GetResourceString ("Error_InvalidJiggleModeValue"));

      this._jiggleMode = value;
      Settings.Default.JiggleMode = value.ToString ();
      Settings.Default.Save ();
      this.OnPropertyChanged (nameof (this.JiggleMode));
    }
  }

  [DesignerSerializationVisibility (DesignerSerializationVisibility.Hidden)]

  public int JigglePeriod
  {
    get => this._jigglePeriod;
    set
    {
      this._jigglePeriod = value;
      Settings.Default.JigglePeriod = value;
      Settings.Default.Save ();

      this.jiggleTimer.Interval = value * 1000;
      this.lbPeriod.Text = string.Format (GetResourceString ("MainForm_PeriodValueFormat"), value);

      this.OnPropertyChanged (nameof (this.JigglePeriod));
    }
  }

  [DesignerSerializationVisibility (DesignerSerializationVisibility.Hidden)]

  public int JiggleDistance
  {
    get => this._jiggleDistance;
    set
    {
      this._jiggleDistance = value;
      Settings.Default.JiggleDistance = value;
      Settings.Default.Save ();

      JigglePatterns.UpdatePatterns (value);

      this.Pattern = this.JiggleMode switch
      {
        JiggleMode.Normal => JigglePatterns.Normal,
        JiggleMode.Zen => JigglePatterns.Zen,
        JiggleMode.Circle => JigglePatterns.Circle,
        JiggleMode.Linear => JigglePatterns.Linear,
        _ => throw new ArgumentOutOfRangeException (null, this.JiggleMode, GetResourceString ("Error_NoPatternForMode"))
      };

      this.OnPropertyChanged (nameof (this.JiggleDistance));
    }
  }

  [DesignerSerializationVisibility (DesignerSerializationVisibility.Hidden)]

  public bool RespectLockedState
  {
    get => this._respectLockedState;
    set
    {
      this._respectLockedState = value;
      Settings.Default.RespectLockedState = value;
      Settings.Default.Save ();
      this.OnPropertyChanged (nameof (this.RespectLockedState));

      this.UpdateJigglingState ();
    }
  }

  private void OnPropertyChanged (string propertyName) => PropertyChanged?.Invoke (this, new PropertyChangedEventArgs (propertyName));

  public event PropertyChangedEventHandler? PropertyChanged;

  #endregion Settings properties

  #region Minimize on start

  private bool _firstShown = true;

  private void MainForm_Shown (object sender, EventArgs e)
  {
    if (this._firstShown && this.MinimizeOnStartup)
      this.MinimizeToTray ();

    this._firstShown = false;
  }

  #endregion
}
