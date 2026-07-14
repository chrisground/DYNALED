namespace DYNALEDConfigurator.Protocol
{
    public class DeviceInfo
    {
        public string Device { get; set; } = "";

        public string Firmware { get; set; } = "";

        public string Hardware { get; set; } = "";

        public int LedCount { get; set; }

        public int Protocol { get; set; }
    }
}