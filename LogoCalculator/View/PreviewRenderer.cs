using System.Collections.Generic;
using System.Linq;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using LogoCalculator.Core.Ldpa;

namespace LogoCalculator.View
{
    public class PreviewRenderer
    {
        private readonly Canvas _canvas;

        public PreviewRenderer(Canvas canvas)
        {
            _canvas = canvas;
        }

        public void Clear()
        {
            _canvas.Children.Clear();
        }

        public void RenderAntenna(IEnumerable<LdpaElement> elements)
        {
            Clear();

            var list = elements?.ToList() ?? new List<LdpaElement>();
            if (list.Count == 0)
                return;

            double canvasWidth = _canvas.Width;
            double canvasHeight = _canvas.Height;

            double margin = 40.0;
            double centerY = canvasHeight / 2.0;

            double maxX = list.Max(e => e.XCenterMm);
            double maxLength = list.Max(e => e.FullLengthMm);
            double maxWidth = list.Max(e => e.WidthMm);

            double totalLengthMm = maxX;
            double totalHeightMm = maxLength;

            if (totalLengthMm <= 0)
                totalLengthMm = 1;

            if (totalHeightMm <= 0)
                totalHeightMm = 1;

            double scaleX = (canvasWidth - 2 * margin) / totalLengthMm;
            double scaleY = (canvasHeight - 2 * margin) / totalHeightMm;
            double scale = scaleX < scaleY ? scaleX : scaleY;

            // ---- БУМ ----
            // Толщина бума берётся условно, чтобы его было видно.
            double boomThicknessMm = maxWidth * 1.5;
            if (boomThicknessMm < 4.0)
                boomThicknessMm = 4.0;

            double boomHeightPx = boomThicknessMm * scale;
            if (boomHeightPx < 4.0)
                boomHeightPx = 4.0;

            var boom = new Rectangle
            {
                Width = totalLengthMm * scale,
                Height = boomHeightPx,
                Fill = Brushes.DimGray
            };

            Canvas.SetLeft(boom, margin);
            Canvas.SetTop(boom, centerY - boomHeightPx / 2.0);
            _canvas.Children.Add(boom);

            // ---- ЭЛЕМЕНТЫ / CRISS-CROSS ----
            foreach (var element in list)
            {
                double armHeightPx = element.ArmLengthMm * scale;
                double elementWidthPx = element.WidthMm * scale;

                double x =
                    margin +
                    (element.XCenterMm * scale) -
                    (elementWidthPx / 2.0);

                Brush topBrush;
                Brush bottomBrush;

                if (element.IsPhaseReversed)
                {
                    topBrush = Brushes.SteelBlue;
                    bottomBrush = Brushes.OrangeRed;
                }
                else
                {
                    topBrush = Brushes.OrangeRed;
                    bottomBrush = Brushes.SteelBlue;
                }

                // Верхнее плечо
                var topArm = new Rectangle
                {
                    Width = elementWidthPx,
                    Height = armHeightPx,
                    Fill = topBrush,
                    Stroke = Brushes.Black,
                    StrokeThickness = 1
                };

                Canvas.SetLeft(topArm, x);
                Canvas.SetTop(
                    topArm,
                    centerY - boomHeightPx / 2.0 - armHeightPx);

                _canvas.Children.Add(topArm);

                // Нижнее плечо
                var bottomArm = new Rectangle
                {
                    Width = elementWidthPx,
                    Height = armHeightPx,
                    Fill = bottomBrush,
                    Stroke = Brushes.Black,
                    StrokeThickness = 1
                };

                Canvas.SetLeft(bottomArm, x);
                Canvas.SetTop(
                    bottomArm,
                    centerY + boomHeightPx / 2.0);

                _canvas.Children.Add(bottomArm);
            }
        }
    }
}