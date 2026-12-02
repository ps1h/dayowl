#region header

// DayOwl - TrayIcons.cs
//
// Selectable, state-coloured tray icons.

#endregion

#region using

using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;

#endregion

namespace DayOwl;

/// <summary>
///     The picture used for the tray icon. Every style is recoloured green while jiggling and red while not.
/// </summary>
public enum TrayIconStyle
{
  // Order is the order shown in the menus; settings store the name, so reordering is safe.
  Owl,
  Classic,
  Coffee,
  Ghost,
  Robot,
  Cat,
  Rocket
}

internal static class TrayIcons
{
  internal static readonly Color JigglingColor = Color.FromArgb (0x22, 0xC5, 0x5E);
  internal static readonly Color NotJigglingColor = Color.FromArgb (0xEF, 0x44, 0x44);

  /// <summary>
  ///     16x16 pixel-art sprites. Palette: '.' transparent, 'K' outline, 'D' dark shade, 'M' main colour,
  ///     'L' light shade, 'W' white, 'B' black. K/D/M/L are derived from the state colour.
  /// </summary>
  private static readonly Dictionary<TrayIconStyle, string[]> Sprites = new ()
  {
    [TrayIconStyle.Coffee] = new[]
    {
      "................",
      "....L....L......",
      ".....L....L.....",
      "....L....L......",
      "................",
      ".KKKKKKKKKKK....",
      ".KDDDDDDDDDK....",
      ".KLMMMMMMMMKKK..",
      ".KLMMMMMMMMK.K..",
      ".KLMMMMMMMMK.K..",
      ".KLMMMMMMMMKKK..",
      ".KLMMMMMMMMK....",
      "..KMMMMMMMK.....",
      "...KKKKKKK......",
      "KKKKKKKKKKKKK...",
      "................"
    },
    [TrayIconStyle.Owl] = new[]
    {
      "................",
      "..KK........KK..",
      "..KMKKKKKKKKMK..",
      "..KMMMMMMMMMMK..",
      "..KWWWWMMWWWWK..",
      "..KWBBWMMWBBWK..",
      "..KWBBWDDWBBWK..",
      "..KWWWWDDWWWWK..",
      "..KMLLLLLLLLMK..",
      "..KMLDLLLLDLMK..",
      "..KMLLLLLLLLMK..",
      "..KMLLDLLDLLMK..",
      "...KMLLLLLLMK...",
      "....KKKKKKKK....",
      "....D.D..D.D....",
      "................"
    },
    [TrayIconStyle.Ghost] = new[]
    {
      "................",
      ".....KKKKKK.....",
      "...KKMMMMMMKK...",
      "..KMLLMMMMMMMK..",
      "..KMLMMMMMMMMK..",
      "..KMWWMMMWWMMK..",
      "..KMWBMMMWBMMK..",
      "..KMWBMMMWBMMK..",
      "..KMMMMMMMMMMK..",
      "..KMMMMDDMMMMK..",
      "..KMMMMDDMMMMK..",
      "..KMMMMMMMMMMK..",
      "..KMMMMMMMMMMK..",
      "..KMMKKMMKKMMK..",
      "...KK..KK..KK...",
      "................"
    },
    [TrayIconStyle.Robot] = new[]
    {
      ".......K........",
      "......KLK.......",
      ".......K........",
      "..KKKKKKKKKKKK..",
      "..KMMMMMMMMMMK..",
      ".KKMWWMMMMWWMKK.",
      ".KDMWBMMMMWBMDK.",
      ".KKMWWMMMMWWMKK.",
      "..KMMMMMMMMMMK..",
      "..KMKKKKKKKKMK..",
      "..KMKWWWWWWKMK..",
      "..KMKKKKKKKKMK..",
      "..KMMMMMMMMMMK..",
      "..KKKKKKKKKKKK..",
      "....KDDDDDDK....",
      "................"
    },
    [TrayIconStyle.Cat] = new[]
    {
      "................",
      ".KK..........KK.",
      ".KMK........KMK.",
      ".KMLK......KLMK.",
      ".KMMMKKKKKKMMMK.",
      ".KMMMMMMMMMMMMK.",
      ".KMWWMMMMMMWWMK.",
      ".KMWBMMMMMMWBMK.",
      ".KMMMMMMMMMMMMK.",
      ".KMMMMMDDMMMMMK.",
      ".KMLLMKMMKMLLMK.",
      ".KMMMMMKKMMMMMK.",
      "..KMMMMMMMMMMK..",
      "...KKMMMMMMKK...",
      ".....KKKKKK.....",
      "................"
    },
    [TrayIconStyle.Rocket] = new[]
    {
      ".......KK.......",
      "......KMMK......",
      ".....KMLLMK.....",
      ".....KMLLMK.....",
      ".....KMMMMK.....",
      ".....KMWWMK.....",
      ".....KWBBWK.....",
      ".....KMWWMK.....",
      ".....KMMMMK.....",
      "....KKMMMMKK....",
      "...KDKMMMMKDK...",
      "..KDDKMMMMKDDK..",
      "..KDKKKKKKKKDK..",
      "..KK..WLLW..KK..",
      ".......LL.......",
      "................"
    }
  };

  /// <summary>
  ///     Renders <paramref name="style" /> at <paramref name="size" /> in the given state colour.
  ///     <paramref name="classicIcon" /> is the application's original icon, used for <see cref="TrayIconStyle.Classic" />.
  /// </summary>
  internal static Bitmap Render (TrayIconStyle style, Icon classicIcon, Size size, Color color)
  {
    if (!Sprites.TryGetValue (style, out var sprite))
      return TintClassic (classicIcon, size, color);

    var palette = new Dictionary<char, Color>
    {
      ['K'] = Scale (color, 0.25),
      ['D'] = Scale (color, 0.6),
      ['M'] = color,
      ['L'] = Mix (color, Color.White, 0.5),
      ['W'] = Color.FromArgb (245, 245, 245),
      ['B'] = Color.FromArgb (25, 25, 25)
    };

    using var native = new Bitmap (16, 16);
    for (var y = 0; y < 16; y++)
    {
      for (var x = 0; x < 16; x++)
      {
        if (palette.TryGetValue (sprite[y][x], out var c))
          native.SetPixel (x, y, c);
      }
    }

    // Scale up with hard pixel edges so the art stays crisp at higher DPI.
    var result = new Bitmap (size.Width, size.Height);
    using (var g = Graphics.FromImage (result))
    {
      g.InterpolationMode = InterpolationMode.NearestNeighbor;
      g.PixelOffsetMode = PixelOffsetMode.Half;
      g.DrawImage (native, new Rectangle (Point.Empty, size));
    }

    return result;
  }

  /// <summary>
  ///     Converts a bitmap into an <see cref="Icon" /> that owns its own handle.
  /// </summary>
  internal static Icon ToIcon (Bitmap bitmap)
  {
    var handle = bitmap.GetHicon ();
    try
    {
      using var temporary = Icon.FromHandle (handle);
      return (Icon)temporary.Clone ();
    }
    finally
    {
      _ = Windows.Win32.PInvoke.DestroyIcon (new Windows.Win32.UI.WindowsAndMessaging.HICON (handle));
    }
  }

  /// <summary>
  ///     The original mouse icon, recoloured while keeping its shape (alpha) and shading (brightness).
  /// </summary>
  private static Bitmap TintClassic (Icon source, Size size, Color color)
  {
    using var sized = new Icon (source, size);
    var bitmap = sized.ToBitmap ();

    for (var y = 0; y < bitmap.Height; y++)
    {
      for (var x = 0; x < bitmap.Width; x++)
      {
        var pixel = bitmap.GetPixel (x, y);
        if (pixel.A == 0)
          continue;

        var luminance = ((0.299 * pixel.R) + (0.587 * pixel.G) + (0.114 * pixel.B)) / 255.0;
        var scaled = Scale (color, 0.35 + (0.65 * luminance));
        bitmap.SetPixel (x, y, Color.FromArgb (pixel.A, scaled));
      }
    }

    return bitmap;
  }

  private static Color Scale (Color c, double factor) =>
      Color.FromArgb ((int)(c.R * factor), (int)(c.G * factor), (int)(c.B * factor));

  private static Color Mix (Color c, Color with, double amount) =>
      Color.FromArgb ((int)((c.R * (1 - amount)) + (with.R * amount)),
          (int)((c.G * (1 - amount)) + (with.G * amount)),
          (int)((c.B * (1 - amount)) + (with.B * amount)));
}
