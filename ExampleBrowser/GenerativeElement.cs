using System;
using System.Collections.Generic;
using SkiaSharp;
using Generative;
using UILayout;

namespace ExampleBrowser
{
    /// <summary>
    /// Shows an example, painted progressively a step each update (<see cref="Update"/>) into a bitmap at the screen's
    /// pixels. The painting has the example's aspect ratio, as large as fits and centered; it starts over when its size
    /// changes.
    /// </summary>
    public class GenerativeElement : UIElement
    {
        GenerativeExample example;
        IEnumerator<bool> paintEnumerator;
        bool restart;

        SKBitmap bitmap;
        SKCanvas canvas;

        // Where the bitmap is drawn, in layout units (whole pixels)
        SKRect paintBounds;

        public GenerativeExample Example
        {
            get => example;
            set
            {
                example = value;

                RePaint();
            }
        }

        /// <summary>Paints the example again, from a new random seed.</summary>
        public void RePaint()
        {
            paintEnumerator = null;
            restart = true;
        }

        /// <summary>Paints the next step (or starts over); call it every update.</summary>
        public void Update()
        {
            if (example == null)
                return;

            if (!UpdateBitmap())
                return;

            if (restart)
                StartPaint();

            if (paintEnumerator == null)
                return;

            try
            {
                // Up to the step that asks to be shown, or the end
                do
                {
                    if (!paintEnumerator.MoveNext())
                        paintEnumerator = null;
                }
                while ((paintEnumerator != null) && !paintEnumerator.Current);
            }
            catch (Exception ex)
            {
                paintEnumerator = null;

                GenerativeExample.ShowError("Error Running Example", ex);
            }

            Layout.Current.AddDirtyRect(new RectF(paintBounds.Left, paintBounds.Top, paintBounds.Width, paintBounds.Height));
        }

        // The bitmap the size of the painting in pixels: a new one (and the painting starts over) when that changed.
        // False if there's no room to paint.
        bool UpdateBitmap()
        {
            float scale = Layout.Current.TotalScale;

            int left = (int)Math.Round(ContentBounds.X * scale);
            int top = (int)Math.Round(ContentBounds.Y * scale);
            int width = (int)Math.Round(ContentBounds.Right * scale) - left;
            int height = (int)Math.Round(ContentBounds.Bottom * scale) - top;

            float aspectRatio = example.Value.DesiredAspectRatio;

            int paintWidth = width;
            int paintHeight = height;

            if (width > (height * aspectRatio))
                paintWidth = (int)Math.Round(height * aspectRatio);
            else
                paintHeight = (int)Math.Round(width / aspectRatio);

            if ((paintWidth <= 0) || (paintHeight <= 0))
                return false;

            left += (width - paintWidth) / 2;
            top += (height - paintHeight) / 2;

            paintBounds = SKRect.Create(left / scale, top / scale, paintWidth / scale, paintHeight / scale);

            if ((bitmap != null) && (bitmap.Width == paintWidth) && (bitmap.Height == paintHeight))
                return true;

            canvas?.Dispose();
            bitmap?.Dispose();

            bitmap = new SKBitmap(paintWidth, paintHeight);
            canvas = new SKCanvas(bitmap);

            // The theme's background around the painting
            Layout.Current.AddDirtyRect(ContentBounds);

            RePaint();

            return true;
        }

        void StartPaint()
        {
            restart = false;

            canvas.Clear(SKColors.White);

            BoundsPainter drawer = example.Value;

            drawer.RandomSeed = (int)(DateTime.Now.Ticks % uint.MaxValue);

            drawer.SetCanvas(canvas);

            try
            {
                paintEnumerator = drawer.ProgressivePaint(new SKRect(0, 0, bitmap.Width, bitmap.Height)).GetEnumerator();
            }
            catch (Exception ex)
            {
                GenerativeExample.ShowError("Error Running Example", ex);
            }
        }

        protected override void DrawContents()
        {
            base.DrawContents();

            if (bitmap == null)
                return;

            // At the screen's pixels: the layout's canvas is scaled to layout units
            SkiaLayout.Current.GraphicsContext.Canvas.DrawBitmap(bitmap, paintBounds, SKSamplingOptions.Default);
        }
    }
}
