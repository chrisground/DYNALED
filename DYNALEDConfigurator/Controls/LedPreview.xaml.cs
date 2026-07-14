using DYNALEDConfigurator.Rendering;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace DYNALEDConfigurator.Controls
{
    public partial class LedPreview : UserControl
    {
        private readonly List<Ellipse> _leds = new();

        public int LedCount { get; } = 71;

        public LedPreview()
        {
            InitializeComponent();

            Loaded += (_, _) => BuildStrip();
            SizeChanged += (_, _) => LayoutStrip();
        }

        private void BuildStrip()
        {
            LedCanvas.Children.Clear();
            _leds.Clear();

            for (int i = 0; i < LedCount; i++)
            {
                Ellipse led = new()
                {
                    Width = 12,
                    Height = 12,
                    Fill = new SolidColorBrush(Color.FromRgb(70, 0, 0))
                };

                _leds.Add(led);
                LedCanvas.Children.Add(led);
            }

            LayoutStrip();
        }

        private void LayoutStrip()
        {
            if (_leds.Count == 0)
                return;

            double spacing = LedCanvas.ActualWidth / LedCount;

            if (spacing <= 0)
                return;

            double y = LedCanvas.ActualHeight / 2.0 - 6;

            for (int i = 0; i < LedCount; i++)
            {
                Canvas.SetLeft(_leds[i], i * spacing + (spacing - 12) / 2);
                Canvas.SetTop(_leds[i], y);
            }
        }

        public void Display(LedStrip strip)
        {
            int count = strip.Count;

            if (count > _leds.Count)
                count = _leds.Count;

            for (int i = 0; i < count; i++)
            {
                if (_leds[i].Fill is SolidColorBrush brush)
                {
                    brush.Color = strip.GetLed(i).Color;
                }
            }
        }
    }
}