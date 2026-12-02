#region header

// MouseJiggler - Localization.cs
//
// User-selectable UI language.

#endregion

#region using

using System.Globalization;
using System.Threading;

#endregion

namespace ArkaneSystems.MouseJiggler;

internal static class Localization
{
  /// <summary>
  ///     Language codes offered in the settings panel. The empty string means "follow the system".
  /// </summary>
  internal static readonly string[] LanguageCodes = ["", "en", "ru", "zh-CN"];

  /// <summary>
  ///     The UI culture Windows gave us at startup, captured before any override is applied, so that
  ///     "follow the system" can be restored at runtime.
  /// </summary>
  private static readonly CultureInfo SystemUiCulture = CultureInfo.CurrentUICulture;

  /// <summary>
  ///     Applies the given language code to the UI culture of the current thread and of any thread
  ///     created afterwards. Unknown or empty codes fall back to the system UI language.
  /// </summary>
  internal static void Apply (string? code)
  {
    var culture = SystemUiCulture;

    if (!string.IsNullOrEmpty (code))
    {
      try
      {
        culture = CultureInfo.GetCultureInfo (code);
      }
      catch (CultureNotFoundException)
      {
        // Keep the system culture.
      }
    }

    CultureInfo.DefaultThreadCurrentUICulture = culture;
    Thread.CurrentThread.CurrentUICulture = culture;
  }

  /// <summary>
  ///     Returns the language's own name for the given code (so it is recognizable whatever language the
  ///     UI is currently in), or <c>null</c> for the "follow the system" entry.
  /// </summary>
  internal static string? GetNativeName (string code) => code switch
  {
    ""      => null,
    "en"    => "English",
    "ru"    => "Русский",
    "zh-CN" => "中文（简体）",
    _       => code
  };
}
