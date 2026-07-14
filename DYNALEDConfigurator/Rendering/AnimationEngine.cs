using System.Windows.Media;

namespace DYNALEDConfigurator.Rendering
{
    public class AnimationEngine
    {
        private readonly LedStrip _strip;

        public AnimationEngine(LedStrip strip)
        {
            _strip = strip;
        }

        public void Brake()
        {
            _strip.SetBrake();
        }

        public void Reverse()
        {
            _strip.SetReverse();
        }

        public void LeftBlinker(int size = 15)
        {
            _strip.SetLeftBlinker(size);
        }

        public void RightBlinker(int size = 15)
        {
            _strip.SetRightBlinker(size);
        }

        public void Startup()
        {
            _strip.Startup();
        }

        public void Off()
        {
            _strip.Clear();
        }
    }
}