#region header

// MouseJiggler - TrayPromotion.cs
//
// Keeps the tray icon on the taskbar itself rather than in the overflow ("^") flyout.

#endregion

#region using

using Microsoft.Win32;
using System;
using System.IO;

#endregion

namespace ArkaneSystems.MouseJiggler;

/// <summary>
///     Windows 11 remembers, per executable path, whether a notification-area icon is shown on the taskbar
///     ("promoted") or tucked into the overflow flyout, under HKCU\Control Panel\NotifyIconSettings. Explorer
///     creates the entry the first time the icon is shown and watches the key, so changing IsPromoted takes
///     effect immediately. On older Windows versions the key does not exist and this is a no-op.
/// </summary>
internal static class TrayPromotion
{
  private const string SettingsKeyPath = @"Control Panel\NotifyIconSettings";
  private const string ExecutablePathValue = "ExecutablePath";
  private const string IsPromotedValue = "IsPromoted";

  /// <summary>
  ///     Sets the promoted state of this executable's tray icon(s).
  /// </summary>
  /// <returns><c>true</c> if Explorer's entry for this executable was found (whether or not it changed).</returns>
  internal static bool SetPromoted (bool promoted)
  {
    var exePath = Environment.ProcessPath;
    if (string.IsNullOrEmpty (exePath))
      return false;

    try
    {
      using var root = Registry.CurrentUser.OpenSubKey (SettingsKeyPath, writable: true);
      if (root is null)
        return false;

      var found = false;
      foreach (var name in root.GetSubKeyNames ())
      {
        using var key = root.OpenSubKey (name, writable: true);
        if (key?.GetValue (ExecutablePathValue) is not string storedPath || !PathsMatch (storedPath, exePath))
          continue;

        found = true;
        var desired = promoted ? 1 : 0;
        if (key.GetValue (IsPromotedValue) is not int current || current != desired)
          key.SetValue (IsPromotedValue, desired, RegistryValueKind.DWord);
      }

      return found;
    }
    catch (Exception ex) when (ex is UnauthorizedAccessException or System.Security.SecurityException or IOException)
    {
      return false;
    }
  }

  /// <summary>
  ///     Explorer stores either the plain path or one starting with a known-folder GUID
  ///     (e.g. "{374DE290-...}\MouseJiggler\MouseJiggler.exe" for Downloads), so compare the part after the GUID
  ///     against the end of our path in that case.
  /// </summary>
  private static bool PathsMatch (string storedPath, string exePath)
  {
    if (string.Equals (storedPath, exePath, StringComparison.OrdinalIgnoreCase))
      return true;

    if (!storedPath.StartsWith ('{'))
      return false;

    var close = storedPath.IndexOf ('}');
    if (close < 0)
      return false;

    var relative = storedPath[(close + 1)..];
    return relative.Length > 1 && exePath.EndsWith (relative, StringComparison.OrdinalIgnoreCase);
  }
}
