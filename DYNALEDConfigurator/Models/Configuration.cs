namespace DYNALEDConfigurator.Models
{
    public class Configuration
    {
        // ===== General =====

        public int Brightness { get; set; } = 255;

        public int IdleBrightness { get; set; } = 90;

        public int AnimationSpeed { get; set; } = 10;

        public int StartupSpeed { get; set; } = 25;

        // ===== Blinkers =====

        public int BlinkSize { get; set; } = 15;

        // ===== Brake Flash =====

        public int BrakeFlashCount { get; set; } = 5;

        public int FlashOnTime { get; set; } = 100;

        public int FlashOffTime { get; set; } = 60;

        public int FlashCooldown { get; set; } = 5000;

        // ===== Future =====

        public int LedCount { get; set; } = 71;

        public int MaxBrightness => 255;
    }
}