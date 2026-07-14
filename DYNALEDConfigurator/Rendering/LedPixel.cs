using System.Windows.Media;

namespace DYNALEDConfigurator.Rendering
{
    public class LedPixel
    {
        public Color Color { get; set; } = Color.FromRgb(70, 0, 0);

        public byte Brightness { get; set; } = 255;

        public bool IsOn =>
            Color.R != 0 ||
            Color.G != 0 ||
            Color.B != 0;
    }
}