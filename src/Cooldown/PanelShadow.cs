using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Effects;
using System.Windows.Media.Imaging;

namespace Cooldown
{
    // The panel's shadow, drawn once and cut into pieces that stretch with the panel.
    // A live DropShadowEffect is blurred again on every frame the panel slides or grows,
    // which held those animations to about 80 frames a second.
    sealed class PanelShadow : Grid
    {
        const double Blur = 24;
        const double Depth = 4;
        const double Radius = 8;
        const double Reach = 36; // how far the shadow spreads past the panel's edge
        const double Inner = 40; // how far a corner piece reaches under the panel, past where the corner bends the blur
        const double Sample = 2 * Inner + 16;

        double _opacity = -1;
        double _scale;

        public PanelShadow()
        {
            Margin = new Thickness(-Reach);
            IsHitTestVisible = false;
            RenderOptions.SetBitmapScalingMode(this, BitmapScalingMode.Linear);
            var corner = new GridLength(Reach + Inner);
            ColumnDefinitions.Add(new ColumnDefinition { Width = corner });
            ColumnDefinitions.Add(new ColumnDefinition());
            ColumnDefinitions.Add(new ColumnDefinition { Width = corner });
            RowDefinitions.Add(new RowDefinition { Height = corner });
            RowDefinitions.Add(new RowDefinition());
            RowDefinitions.Add(new RowDefinition { Height = corner });
        }

        // Takes whatever size the panel ends up, and never asks for any: stretching pieces would ask for all the room there is.
        protected override Size MeasureOverride(Size constraint)
        {
            base.MeasureOverride(new Size(2 * (Reach + Inner), 2 * (Reach + Inner)));
            return new Size(0, 0);
        }

        public void Update(double opacity, double scale)
        {
            if (opacity == _opacity && scale == _scale) return;
            _opacity = opacity;
            _scale = scale;

            var size = Sample + 2 * Reach;
            var sample = new Border
            {
                Width = Sample,
                Height = Sample,
                CornerRadius = new CornerRadius(Radius),
                Background = Brushes.Black,
                Effect = new DropShadowEffect { BlurRadius = Blur, ShadowDepth = Depth, Direction = 270, Color = Colors.Black, Opacity = opacity },
            };
            var host = new Grid { Width = size, Height = size };
            host.Children.Add(sample);
            host.Measure(new Size(size, size));
            host.Arrange(new Rect(0, 0, size, size));
            var pixels = (int)Math.Ceiling(size * scale);
            var bitmap = new RenderTargetBitmap(pixels, pixels, 96 * scale, 96 * scale, PixelFormats.Pbgra32);
            bitmap.Render(host);
            bitmap.Freeze();

            Children.Clear();
            var cuts = new[] { 0, Reach + Inner, size - Reach - Inner, size };
            for (var row = 0; row < 3; row++)
            {
                for (var column = 0; column < 3; column++)
                {
                    if (row == 1 && column == 1) continue; // under the panel
                    int x0 = Px(cuts[column]), x1 = Px(cuts[column + 1]), y0 = Px(cuts[row]), y1 = Px(cuts[row + 1]);
                    var piece = new CroppedBitmap(bitmap, new Int32Rect(x0, y0, Math.Min(x1, pixels) - x0, Math.Min(y1, pixels) - y0));
                    piece.Freeze();
                    var image = new Image { Source = piece, Stretch = Stretch.Fill };
                    SetRow(image, row);
                    SetColumn(image, column);
                    Children.Add(image);
                }
            }

            int Px(double dip) => (int)Math.Round(dip * scale);
        }
    }
}
