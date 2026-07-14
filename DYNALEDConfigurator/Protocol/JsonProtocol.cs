using System.Text.Json;

namespace DYNALEDConfigurator.Protocol
{
    public static class JsonProtocol
    {
        private static readonly JsonSerializerOptions Options = new()
        {
            WriteIndented = false,
            PropertyNameCaseInsensitive = true
        };

        // =====================================================
        // COMMANDS
        // =====================================================

        public static string CreateHello()
        {
            return Serialize(new
            {
                cmd = "hello"
            });
        }

        public static string CreateGetConfig()
        {
            return Serialize(new
            {
                cmd = "getConfig"
            });
        }

        public static string CreateSave()
        {
            return Serialize(new
            {
                cmd = "save"
            });
        }

        public static string CreateStop()
        {
            return Serialize(new
            {
                cmd = "stop"
            });
        }

        public static string CreateTest(string mode)
        {
            return Serialize(new
            {
                cmd = "test",
                mode
            });
        }

        public static string CreateSet(string name, object value)
        {
            return Serialize(new
            {
                cmd = "set",
                name,
                value
            });
        }

        // =====================================================
        // PARSING
        // =====================================================

        public static DeviceInfo? ParseDeviceInfo(string json)
        {
            return JsonSerializer.Deserialize<DeviceInfo>(json, Options);
        }

        public static FirmwareConfig? ParseFirmwareConfig(string json)
        {
            return JsonSerializer.Deserialize<FirmwareConfig>(json, Options);
        }

        public static T? Deserialize<T>(string json)
        {
            return JsonSerializer.Deserialize<T>(json, Options);
        }

        // =====================================================
        // INTERNAL
        // =====================================================

        private static string Serialize(object obj)
        {
            return JsonSerializer.Serialize(obj, Options);
        }
    }
}