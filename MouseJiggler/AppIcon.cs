#region header

// MouseJiggler - AppIcon.cs
//
// DayOwl application icon, embedded in the assembly.

#endregion

#region using

using System.Drawing;
using System.Reflection;

#endregion

namespace ArkaneSystems.MouseJiggler;

internal static class AppIcon
{
  private const string ResourceName = "DayOwl.ico";

  /// <summary>
  ///     Returns the DayOwl icon with all its sizes, so Windows picks the best one for each use.
  /// </summary>
  internal static Icon Get ()
  {
    using var stream = Assembly.GetExecutingAssembly ().GetManifestResourceStream (ResourceName)!;
    return new Icon (stream);
  }

  /// <summary>
  ///     Returns the icon as a bitmap of (at most) the given size, e.g. for the About box picture.
  /// </summary>
  internal static Bitmap GetBitmap (int size)
  {
    using var stream = Assembly.GetExecutingAssembly ().GetManifestResourceStream (ResourceName)!;
    using var icon = new Icon (stream, size, size);
    return icon.ToBitmap ();
  }
}
