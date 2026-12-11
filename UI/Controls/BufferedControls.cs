using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Windows.Forms;

namespace LibraryManagementSystem
{
    internal static class ScaledBackdropCache
    {
        private sealed class CacheEntry
        {
            public Image Source = null!;
            public Size Size;
            public Bitmap Bitmap = null!;
        }

        private static readonly List<CacheEntry> Entries = new List<CacheEntry>();
        private const int MaxEntries = 4;

        public static Bitmap GetScaled(Image source, Size size)
        {
            for (int i = 0; i < Entries.Count; i++)
            {
                var entry = Entries[i];
                if (ReferenceEquals(entry.Source, source) && entry.Size == size)
                {
                    if (i != Entries.Count - 1)
                    {
                        Entries.RemoveAt(i);
                        Entries.Add(entry);
                    }
                    return entry.Bitmap;
                }
            }

            var bmp = new Bitmap(size.Width, size.Height, PixelFormat.Format32bppPArgb);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.InterpolationMode = InterpolationMode.Bilinear;
                g.PixelOffsetMode = PixelOffsetMode.Half;
                g.DrawImage(source, 0, 0, size.Width, size.Height);
            }

            if (Entries.Count >= MaxEntries)
            {
                Entries[0].Bitmap.Dispose();
                Entries.RemoveAt(0);
            }

            Entries.Add(new CacheEntry
            {
                Source = source,
                Size = size,
                Bitmap = bmp
            });

            return bmp;
        }
    }

    /// <summary>
    /// Flicker-free Panel with full double buffering and a shared pre-scaled
    /// background image cache so hovering, scrolling, and switching views never
    /// triggers expensive per-paint GDI+ image stretching.
    /// </summary>
    public class BufferedPanel : Panel
    {
        private Image? _backdropImage;

        public BufferedPanel()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.UserPaint |
                     ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw |
                     ControlStyles.SupportsTransparentBackColor, true);
            DoubleBuffered = true;
            UpdateStyles();
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Image? BackdropImage
        {
            get => _backdropImage;
            set
            {
                if (ReferenceEquals(_backdropImage, value)) return;
                _backdropImage = value;
                Invalidate();
            }
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            if (_backdropImage != null && ClientSize.Width > 0 && ClientSize.Height > 0)
            {
                var scaled = ScaledBackdropCache.GetScaled(_backdropImage, ClientSize);
                e.Graphics.DrawImageUnscaled(scaled, 0, 0);
                return;
            }

            base.OnPaintBackground(e);
        }
    }

    /// <summary>
    /// Double-buffered TableLayoutPanel to prevent flicker on card hover.
    /// </summary>
    public class BufferedTableLayoutPanel : TableLayoutPanel
    {
        public BufferedTableLayoutPanel()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.UserPaint |
                     ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw |
                     ControlStyles.SupportsTransparentBackColor, true);
            DoubleBuffered = true;
            UpdateStyles();
        }
    }
}
