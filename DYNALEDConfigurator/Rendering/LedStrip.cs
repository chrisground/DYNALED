using System;
using System.Windows.Media;

namespace DYNALEDConfigurator.Rendering
{
    public class LedStrip
    {
        private readonly LedPixel[] _leds;

        public int Count => _leds.Length;

        public LedStrip(int ledCount)
        {
            if (ledCount <= 0)
                throw new ArgumentOutOfRangeException(nameof(ledCount));

            _leds = new LedPixel[ledCount];

            for (int i = 0; i < ledCount; i++)
                _leds[i] = new LedPixel();
        }

        public LedPixel GetLed(int index)
        {
            return _leds[index];
        }

        public void Clear()
        {
            Fill(Color.FromRgb(70, 0, 0));
        }

        public void Fill(Color color)
        {
            foreach (var led in _leds)
                led.Color = color;
        }

        public void SetLed(int index, Color color)
        {
            if (index < 0 || index >= Count)
                return;

            _leds[index].Color = color;
        }

        public void SetRange(int start, int end, Color color)
        {
            start = Math.Max(0, start);
            end = Math.Min(Count - 1, end);

            for (int i = start; i <= end; i++)
                _leds[i].Color = color;
        }

        public void TurnOffRange(int start, int end)
        {
            SetRange(start, end, Color.FromRgb(70, 0, 0));
        }

        public void SetLeftBlinker(int size)
        {
            Clear();
            SetRange(0, size - 1, Colors.Orange);
        }

        public void SetRightBlinker(int size)
        {
            Clear();
            SetRange(Count - size, Count - 1, Colors.Orange);
        }

        public void SetBrake()
        {
            Fill(Colors.Red);
        }

        public void SetReverse()
        {
            Fill(Colors.White);
        }

        public void Startup()
        {
            Clear();

            int center = Count / 2;

            SetLed(center, Colors.Red);

            for (int i = 1; i <= center; i++)
            {
                if (center - i >= 0)
                    SetLed(center - i, Colors.Red);

                if (center + i < Count)
                    SetLed(center + i, Colors.Red);
            }
        }
    }
}