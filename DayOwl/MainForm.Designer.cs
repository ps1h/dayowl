namespace DayOwl
{
  partial class MainForm
  {
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    ///  Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose (bool disposing)
    {
      if (disposing && (this.components != null))
      {
        this.components.Dispose ();
      }
      base.Dispose (disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    ///  Required method for Designer support - do not modify
    ///  the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent ()
    {
      this.components = new System.ComponentModel.Container ();
      System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
      this.jiggleTimer = new System.Windows.Forms.Timer (this.components);
      this.flpLayout = new System.Windows.Forms.FlowLayoutPanel ();
      this.panelBase = new System.Windows.Forms.Panel ();
      this.cmdAbout = new System.Windows.Forms.Button ();
      this.cmdTrayify = new System.Windows.Forms.Button ();
      this.cbSettings = new System.Windows.Forms.CheckBox ();
      this.toolTip = new System.Windows.Forms.ToolTip (this.components);
      this.cbJiggling = new System.Windows.Forms.CheckBox ();
      this.panelSettings = new System.Windows.Forms.Panel ();
      this.nudPeriod = new System.Windows.Forms.NumericUpDown ();
      this.lblPeriodLabel = new System.Windows.Forms.Label ();
      this.lbPeriod = new System.Windows.Forms.Label ();
      this.nudDistance = new System.Windows.Forms.NumericUpDown ();
      this.lblDistanceLabel = new System.Windows.Forms.Label ();
      this.cbMinimize = new System.Windows.Forms.CheckBox ();
      this.cbRespectLockedState = new System.Windows.Forms.CheckBox ();
      this.cbRandom = new System.Windows.Forms.CheckBox ();
      this.cmbJiggleMode = new System.Windows.Forms.ComboBox ();
      this.cbAutoStop = new System.Windows.Forms.CheckBox ();
      this.dtpAutoStop = new System.Windows.Forms.DateTimePicker ();
      this.lblLanguage = new System.Windows.Forms.Label ();
      this.cmbLanguage = new System.Windows.Forms.ComboBox ();
      this.lblTrayIcon = new System.Windows.Forms.Label ();
      this.cmbTrayIcon = new System.Windows.Forms.ComboBox ();
      this.cbAlwaysInTray = new System.Windows.Forms.CheckBox ();
      this.scheduleTimer = new System.Windows.Forms.Timer (this.components);
      this.trayMenu = new System.Windows.Forms.ContextMenuStrip (this.components);
      this.tsmiOpen = new System.Windows.Forms.ToolStripMenuItem ();
      this.tsmiJiggle = new System.Windows.Forms.ToolStripMenuItem ();
      this.tsmiAutoStop = new System.Windows.Forms.ToolStripMenuItem ();
      this.tsmiTrayIcon = new System.Windows.Forms.ToolStripMenuItem ();
      this.tsmiSeparator = new System.Windows.Forms.ToolStripSeparator ();
      this.tsmiExit = new System.Windows.Forms.ToolStripMenuItem ();
      this.niTray = new System.Windows.Forms.NotifyIcon (this.components);
      this.flpLayout.SuspendLayout ();
      this.panelBase.SuspendLayout ();
      this.panelSettings.SuspendLayout ();
      ((System.ComponentModel.ISupportInitialize)this.nudPeriod).BeginInit ();
      ((System.ComponentModel.ISupportInitialize)this.nudDistance).BeginInit ();
      this.trayMenu.SuspendLayout ();
      this.SuspendLayout ();
      // 
      // jiggleTimer
      // 
      this.jiggleTimer.Interval = 1000;
      this.jiggleTimer.Tick += this.jiggleTimer_Tick;
      // 
      // scheduleTimer
      // 
      this.scheduleTimer.Interval = 15000;
      this.scheduleTimer.Tick += this.scheduleTimer_Tick;
      // 
      // flpLayout
      // 
      this.flpLayout.AutoSize = true;
      this.flpLayout.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
      this.flpLayout.Controls.Add (this.panelBase);
      this.flpLayout.Controls.Add (this.panelSettings);
      this.flpLayout.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
      this.flpLayout.Location = new System.Drawing.Point (0, 0);
      this.flpLayout.Name = "flpLayout";
      this.flpLayout.Padding = new System.Windows.Forms.Padding (5);
      this.flpLayout.Size = new System.Drawing.Size (325, 170);
      this.flpLayout.TabIndex = 0;
      // 
      // panelBase
      // 
      this.panelBase.Controls.Add (this.cmdAbout);
      this.panelBase.Controls.Add (this.cmdTrayify);
      this.panelBase.Controls.Add (this.cbSettings);
      this.panelBase.Controls.Add (this.cbJiggling);
      this.panelBase.Location = new System.Drawing.Point (8, 8);
      this.panelBase.Name = "panelBase";
      this.panelBase.Size = new System.Drawing.Size (309, 28);
      this.panelBase.TabIndex = 0;
      // 
      // cmdAbout
      // 
      this.cmdAbout.Location = new System.Drawing.Point (218, 2);
      this.cmdAbout.Name = "cmdAbout";
      this.cmdAbout.Size = new System.Drawing.Size (40, 23);
      this.cmdAbout.TabIndex = 2;
      this.cmdAbout.Text = "?";
      this.cmdAbout.UseVisualStyleBackColor = true;
      this.cmdAbout.Click += this.cmdAbout_Click;
      // 
      // cmdTrayify
      // 
      this.cmdTrayify.Location = new System.Drawing.Point (264, 2);
      this.cmdTrayify.Name = "cmdTrayify";
      this.cmdTrayify.Size = new System.Drawing.Size (40, 23);
      this.cmdTrayify.TabIndex = 3;
      this.cmdTrayify.Text = "🔽";
      this.cmdTrayify.UseVisualStyleBackColor = true;
      this.cmdTrayify.Click += this.cmdTrayify_Click;
      // 
      // cbSettings
      // 
      this.cbSettings.Appearance = System.Windows.Forms.Appearance.Button;
      this.cbSettings.Location = new System.Drawing.Point (88, 2);
      this.cbSettings.Name = "cbSettings";
      this.cbSettings.Size = new System.Drawing.Size (124, 23);
      this.cbSettings.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
      this.cbSettings.TabIndex = 1;
      this.cbSettings.Text = resources.GetString ("cbSettings.Text");
      this.cbSettings.UseVisualStyleBackColor = true;
      this.cbSettings.CheckedChanged += this.cbSettings_CheckedChanged;
      // 
      // cbJiggling
      // 
      this.cbJiggling.AutoSize = true;
      this.cbJiggling.Location = new System.Drawing.Point (3, 5);
      this.cbJiggling.Name = "cbJiggling";
      this.cbJiggling.Size = new System.Drawing.Size (72, 19);
      this.cbJiggling.TabIndex = 0;
      this.cbJiggling.Text = resources.GetString ("cbJiggling.Text");
      this.cbJiggling.UseVisualStyleBackColor = true;
      this.cbJiggling.CheckedChanged += this.cbJiggling_CheckedChanged;
      // 
      // panelSettings
      // 
      this.panelSettings.Controls.Add (this.nudPeriod);
      this.panelSettings.Controls.Add (this.lblPeriodLabel);
      this.panelSettings.Controls.Add (this.lbPeriod);
      this.panelSettings.Controls.Add (this.nudDistance);
      this.panelSettings.Controls.Add (this.lblDistanceLabel);
      this.panelSettings.Controls.Add (this.cbMinimize);
      this.panelSettings.Controls.Add (this.cbRespectLockedState);
      this.panelSettings.Controls.Add (this.cbRandom);
      this.panelSettings.Controls.Add (this.cmbJiggleMode);
      this.panelSettings.Controls.Add (this.cbAutoStop);
      this.panelSettings.Controls.Add (this.dtpAutoStop);
      this.panelSettings.Controls.Add (this.lblLanguage);
      this.panelSettings.Controls.Add (this.cmbLanguage);
      this.panelSettings.Controls.Add (this.lblTrayIcon);
      this.panelSettings.Controls.Add (this.cmbTrayIcon);
      this.panelSettings.Controls.Add (this.cbAlwaysInTray);
      this.panelSettings.Location = new System.Drawing.Point (8, 42);
      this.panelSettings.Name = "panelSettings";
      this.panelSettings.Size = new System.Drawing.Size (309, 236);
      this.panelSettings.TabIndex = 1;
      this.panelSettings.Visible = false;
      // 
      // nudPeriod
      // 
      this.nudPeriod.Location = new System.Drawing.Point (156, 36);
      this.nudPeriod.Maximum = new decimal (new int[] { 10800, 0, 0, 0 });
      this.nudPeriod.Minimum = new decimal (new int[] { 1, 0, 0, 0 });
      this.nudPeriod.Name = "nudPeriod";
      this.nudPeriod.Size = new System.Drawing.Size (147, 23);
      this.nudPeriod.TabIndex = 4;
      this.nudPeriod.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
      this.nudPeriod.Value = new decimal (new int[] { 1, 0, 0, 0 });
      this.nudPeriod.ValueChanged += this.nudPeriod_ValueChanged;
      // 
      // lblPeriodLabel
      // 
      this.lblPeriodLabel.AutoSize = true;
      this.lblPeriodLabel.Location = new System.Drawing.Point (10, 40);
      this.lblPeriodLabel.Name = "lblPeriodLabel";
      this.lblPeriodLabel.Size = new System.Drawing.Size (65, 15);
      this.lblPeriodLabel.TabIndex = 3;
      this.lblPeriodLabel.Text = resources.GetString ("lblPeriodLabel.Text");
      // 
      // lbPeriod
      // 
      this.lbPeriod.Location = new System.Drawing.Point (258, 12);
      this.lbPeriod.Name = "lbPeriod";
      this.lbPeriod.Size = new System.Drawing.Size (45, 15);
      this.lbPeriod.TabIndex = 2;
      this.lbPeriod.Text = resources.GetString ("lbPeriod.Text");
      this.lbPeriod.TextAlign = System.Drawing.ContentAlignment.TopRight;
      // 
      // nudDistance
      // 
      this.nudDistance.Location = new System.Drawing.Point (156, 65);
      this.nudDistance.Maximum = new decimal (new int[] { 120, 0, 0, 0 });
      this.nudDistance.Minimum = new decimal (new int[] { 1, 0, 0, 0 });
      this.nudDistance.Name = "nudDistance";
      this.nudDistance.Size = new System.Drawing.Size (147, 23);
      this.nudDistance.TabIndex = 6;
      this.nudDistance.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
      this.nudDistance.Value = new decimal (new int[] { 1, 0, 0, 0 });
      this.nudDistance.ValueChanged += this.nudDistance_ValueChanged;
      // 
      // lblDistanceLabel
      // 
      this.lblDistanceLabel.AutoSize = true;
      this.lblDistanceLabel.Location = new System.Drawing.Point (10, 69);
      this.lblDistanceLabel.Name = "lblDistanceLabel";
      this.lblDistanceLabel.Size = new System.Drawing.Size (117, 15);
      this.lblDistanceLabel.TabIndex = 5;
      this.lblDistanceLabel.Text = resources.GetString ("lblDistanceLabel.Text");
      // 
      // cbMinimize
      // 
      this.cbMinimize.AutoSize = true;
      this.cbMinimize.Location = new System.Drawing.Point (165, 94);
      this.cbMinimize.Name = "cbMinimize";
      this.cbMinimize.Size = new System.Drawing.Size (123, 19);
      this.cbMinimize.TabIndex = 7;
      this.cbMinimize.Text = resources.GetString ("cbMinimize.Text");
      this.cbMinimize.UseVisualStyleBackColor = true;
      this.cbMinimize.CheckedChanged += this.cbMinimize_CheckedChanged;
      // 
      // cbRespectLockedState
      // 
      this.cbRespectLockedState.AutoSize = true;
      this.cbRespectLockedState.Location = new System.Drawing.Point (10, 94);
      this.cbRespectLockedState.Name = "cbRespectLockedState";
      this.cbRespectLockedState.Size = new System.Drawing.Size (128, 19);
      this.cbRespectLockedState.TabIndex = 8;
      this.cbRespectLockedState.Text = resources.GetString ("cbRespectLockedState.Text");
      this.cbRespectLockedState.UseVisualStyleBackColor = true;
      this.cbRespectLockedState.CheckedChanged += this.cbRespectLockedState_CheckedChanged;
      // 
      // cbRandom
      // 
      this.cbRandom.AutoSize = true;
      this.cbRandom.Location = new System.Drawing.Point (158, 11);
      this.cbRandom.Name = "cbRandom";
      this.cbRandom.Size = new System.Drawing.Size (90, 19);
      this.cbRandom.TabIndex = 1;
      this.cbRandom.Text = resources.GetString ("cbRandom.Text");
      this.cbRandom.UseVisualStyleBackColor = true;
      this.cbRandom.CheckedChanged += this.cbRandom_CheckedChanged;
      // 
      // cmbJiggleMode
      // 
      this.cmbJiggleMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
      this.cmbJiggleMode.FormattingEnabled = true;
      this.cmbJiggleMode.Location = new System.Drawing.Point (10, 7);
      this.cmbJiggleMode.Name = "cmbJiggleMode";
      this.cmbJiggleMode.Size = new System.Drawing.Size (115, 23);
      this.cmbJiggleMode.TabIndex = 0;
      this.cmbJiggleMode.SelectedIndexChanged += this.cmbJiggleMode_SelectedIndexChanged;
      // 
      // cbAutoStop
      // 
      this.cbAutoStop.AutoSize = true;
      this.cbAutoStop.Location = new System.Drawing.Point (10, 124);
      this.cbAutoStop.Name = "cbAutoStop";
      this.cbAutoStop.Size = new System.Drawing.Size (128, 19);
      this.cbAutoStop.TabIndex = 9;
      this.cbAutoStop.Text = "Auto-stop at";
      this.cbAutoStop.UseVisualStyleBackColor = true;
      this.cbAutoStop.CheckedChanged += this.cbAutoStop_CheckedChanged;
      // 
      // dtpAutoStop
      // 
      this.dtpAutoStop.CustomFormat = "HH:mm";
      this.dtpAutoStop.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
      this.dtpAutoStop.Location = new System.Drawing.Point (156, 121);
      this.dtpAutoStop.Name = "dtpAutoStop";
      this.dtpAutoStop.ShowUpDown = true;
      this.dtpAutoStop.Size = new System.Drawing.Size (147, 23);
      this.dtpAutoStop.TabIndex = 10;
      this.dtpAutoStop.ValueChanged += this.dtpAutoStop_ValueChanged;
      // 
      // lblLanguage
      // 
      this.lblLanguage.AutoSize = true;
      this.lblLanguage.Location = new System.Drawing.Point (10, 154);
      this.lblLanguage.Name = "lblLanguage";
      this.lblLanguage.Size = new System.Drawing.Size (62, 15);
      this.lblLanguage.TabIndex = 11;
      this.lblLanguage.Text = "Language:";
      // 
      // cmbLanguage
      // 
      this.cmbLanguage.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
      this.cmbLanguage.FormattingEnabled = true;
      this.cmbLanguage.Location = new System.Drawing.Point (156, 150);
      this.cmbLanguage.Name = "cmbLanguage";
      this.cmbLanguage.Size = new System.Drawing.Size (147, 23);
      this.cmbLanguage.TabIndex = 12;
      this.cmbLanguage.SelectedIndexChanged += this.cmbLanguage_SelectedIndexChanged;
      // 
      // lblTrayIcon
      // 
      this.lblTrayIcon.AutoSize = true;
      this.lblTrayIcon.Location = new System.Drawing.Point (10, 183);
      this.lblTrayIcon.Name = "lblTrayIcon";
      this.lblTrayIcon.Size = new System.Drawing.Size (33, 15);
      this.lblTrayIcon.TabIndex = 13;
      this.lblTrayIcon.Text = "Icon:";
      // 
      // cmbTrayIcon
      // 
      this.cmbTrayIcon.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
      this.cmbTrayIcon.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
      this.cmbTrayIcon.FormattingEnabled = true;
      this.cmbTrayIcon.ItemHeight = 18;
      this.cmbTrayIcon.Location = new System.Drawing.Point (156, 179);
      this.cmbTrayIcon.Name = "cmbTrayIcon";
      this.cmbTrayIcon.Size = new System.Drawing.Size (147, 24);
      this.cmbTrayIcon.TabIndex = 14;
      this.cmbTrayIcon.DrawItem += this.cmbTrayIcon_DrawItem;
      this.cmbTrayIcon.SelectedIndexChanged += this.cmbTrayIcon_SelectedIndexChanged;
      // 
      // cbAlwaysInTray
      // 
      this.cbAlwaysInTray.AutoSize = true;
      this.cbAlwaysInTray.Location = new System.Drawing.Point (10, 210);
      this.cbAlwaysInTray.Name = "cbAlwaysInTray";
      this.cbAlwaysInTray.Size = new System.Drawing.Size (140, 19);
      this.cbAlwaysInTray.TabIndex = 15;
      this.cbAlwaysInTray.Text = "Always show in tray";
      this.cbAlwaysInTray.UseVisualStyleBackColor = true;
      this.cbAlwaysInTray.CheckedChanged += this.cbAlwaysInTray_CheckedChanged;
      // 
      // trayMenu
      // 
      this.trayMenu.Items.AddRange (new System.Windows.Forms.ToolStripItem[] { this.tsmiJiggle, this.tsmiAutoStop, this.tsmiTrayIcon, this.tsmiSeparator, this.tsmiOpen, this.tsmiExit });
      this.trayMenu.Opening += this.trayMenu_Opening;
      this.trayMenu.Name = "trayMenu";
      this.trayMenu.Size = new System.Drawing.Size (143, 92);
      // 
      // tsmiOpen
      // 
      this.tsmiOpen.Name = "tsmiOpen";
      this.tsmiOpen.Size = new System.Drawing.Size (142, 22);
      this.tsmiOpen.Text = resources.GetString ("tsmiOpen.Text");
      this.tsmiOpen.Click += this.niTray_DoubleClick;
      // 
      // tsmiJiggle
      // 
      this.tsmiJiggle.Name = "tsmiJiggle";
      this.tsmiJiggle.ShortcutKeyDisplayString = "Ctrl+Shift+J";
      this.tsmiJiggle.Size = new System.Drawing.Size (142, 22);
      this.tsmiJiggle.Text = "Jiggle the mouse";
      this.tsmiJiggle.Click += this.tsmiJiggle_Click;
      // 
      // tsmiAutoStop
      // 
      this.tsmiAutoStop.Name = "tsmiAutoStop";
      this.tsmiAutoStop.Size = new System.Drawing.Size (142, 22);
      this.tsmiAutoStop.Text = "Auto-stop at";
      this.tsmiAutoStop.Click += this.tsmiAutoStop_Click;
      // 
      // tsmiTrayIcon
      // 
      this.tsmiTrayIcon.Name = "tsmiTrayIcon";
      this.tsmiTrayIcon.Size = new System.Drawing.Size (142, 22);
      this.tsmiTrayIcon.Text = "Icon";
      // 
      // tsmiSeparator
      // 
      this.tsmiSeparator.Name = "tsmiSeparator";
      // 
      // tsmiExit
      // 
      this.tsmiExit.Name = "tsmiExit";
      this.tsmiExit.Size = new System.Drawing.Size (142, 22);
      this.tsmiExit.Text = resources.GetString ("tsmiExit.Text");
      this.tsmiExit.Click += this.trayMenu_ClickExit;
      // 
      // niTray
      // 
      this.niTray.ContextMenuStrip = this.trayMenu;
      this.niTray.Icon = (System.Drawing.Icon)resources.GetObject ("niTray.Icon");
      this.niTray.Text = resources.GetString ("niTray.Text");
      this.niTray.DoubleClick += this.niTray_DoubleClick;
      // 
      // MainForm
      // 
      this.AutoScaleDimensions = new System.Drawing.SizeF (7F, 15F);
      this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
      this.AutoSize = true;
      this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
      this.ClientSize = new System.Drawing.Size (324, 168);
      this.Controls.Add (this.flpLayout);
      this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
      this.Icon = (System.Drawing.Icon)resources.GetObject ("$this.Icon");
      this.MaximizeBox = false;
      this.MinimizeBox = true;
      this.Name = "MainForm";
      this.Text = resources.GetString ("$this.Text");
      this.Load += this.MainForm_Load;
      this.Shown += this.MainForm_Shown;
      this.flpLayout.ResumeLayout (false);
      this.panelBase.ResumeLayout (false);
      this.panelBase.PerformLayout ();
      this.panelSettings.ResumeLayout (false);
      this.panelSettings.PerformLayout ();
      ((System.ComponentModel.ISupportInitialize)this.nudPeriod).EndInit ();
      ((System.ComponentModel.ISupportInitialize)this.nudDistance).EndInit ();
      this.trayMenu.ResumeLayout (false);
      this.ResumeLayout (false);
      this.PerformLayout ();
    }

    #endregion

    private System.Windows.Forms.Timer jiggleTimer;
    private System.Windows.Forms.FlowLayoutPanel flpLayout;
    private System.Windows.Forms.Panel panelSettings;
    private System.Windows.Forms.NumericUpDown nudPeriod;
    private System.Windows.Forms.Label lblPeriodLabel;
    private System.Windows.Forms.Label lbPeriod;
    private System.Windows.Forms.NumericUpDown nudDistance;
    private System.Windows.Forms.Label lblDistanceLabel;
    private System.Windows.Forms.CheckBox cbMinimize;
    private System.Windows.Forms.ComboBox cmbJiggleMode;
    private System.Windows.Forms.Panel panelBase;
    private System.Windows.Forms.CheckBox cbSettings;
    private System.Windows.Forms.ToolTip toolTip;
    private System.Windows.Forms.CheckBox cbJiggling;
    private System.Windows.Forms.Button cmdAbout;
    private System.Windows.Forms.NotifyIcon niTray;
    private System.Windows.Forms.Button cmdTrayify;
    private System.Windows.Forms.ContextMenuStrip trayMenu;
    private System.Windows.Forms.CheckBox cbRandom;
    private System.Windows.Forms.CheckBox cbRespectLockedState;
    private System.Windows.Forms.ToolStripMenuItem tsmiOpen;
    private System.Windows.Forms.ToolStripMenuItem tsmiJiggle;
    private System.Windows.Forms.ToolStripMenuItem tsmiAutoStop;
    private System.Windows.Forms.ToolStripMenuItem tsmiTrayIcon;
    private System.Windows.Forms.ToolStripSeparator tsmiSeparator;
    private System.Windows.Forms.ToolStripMenuItem tsmiExit;
    private System.Windows.Forms.CheckBox cbAutoStop;
    private System.Windows.Forms.DateTimePicker dtpAutoStop;
    private System.Windows.Forms.Label lblLanguage;
    private System.Windows.Forms.ComboBox cmbLanguage;
    private System.Windows.Forms.Label lblTrayIcon;
    private System.Windows.Forms.ComboBox cmbTrayIcon;
    private System.Windows.Forms.CheckBox cbAlwaysInTray;
    private System.Windows.Forms.Timer scheduleTimer;
  }
}
