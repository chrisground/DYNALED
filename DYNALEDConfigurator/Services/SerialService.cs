using DYNALEDConfigurator.Protocol;
using System;
using System.Collections.ObjectModel;
using System.IO.Ports;

namespace DYNALEDConfigurator.Services
{
    public class SerialService : IDisposable
    {
        private SerialPort? _port;

        public ObservableCollection<string> Ports { get; } = new();

        public bool Connected =>
            _port != null &&
            _port.IsOpen;

        public void RefreshPorts()
        {
            Ports.Clear();

            foreach (string port in SerialPort.GetPortNames())
                Ports.Add(port);
        }

        public bool Connect(string portName, int baudRate = 115200)
        {
            try
            {
                Disconnect();

                _port = new SerialPort(portName, baudRate)
                {
                    DtrEnable = true,
                    RtsEnable = true,
                    NewLine = "\n"
                };

                _port.Open();

                return true;
            }
            catch
            {
                _port = null;
                return false;
            }
        }

        public void Disconnect()
        {
            if (_port == null)
                return;

            try
            {
                if (_port.IsOpen)
                    _port.Close();
            }
            finally
            {
                _port.Dispose();
                _port = null;
            }
        }

        public bool SendLine(string text)
        {
            if (!Connected)
                return false;

            try
            {
                _port!.WriteLine(text);
                return true;
            }
            catch
            {
                return false;
            }
        }

        public string? ReadLine(int timeout = 500)
        {
            if (!Connected)
                return null;

            try
            {
                _port!.ReadTimeout = timeout;
                return _port.ReadLine();
            }
            catch
            {
                return null;
            }
        }

        // =====================================================
        // LOW LEVEL PROTOCOL
        // =====================================================

        public bool SendHello() =>
            SendLine(JsonProtocol.CreateHello());

        public bool SendGetConfig() =>
            SendLine(JsonProtocol.CreateGetConfig());

        public bool SendSave() =>
            SendLine(JsonProtocol.CreateSave());

        public bool SendStop() =>
            SendLine(JsonProtocol.CreateStop());

        public bool SendTest(string mode) =>
            SendLine(JsonProtocol.CreateTest(mode));

        public bool SendSet(string parameter, object value) =>
            SendLine(JsonProtocol.CreateSet(parameter, value));

        // =====================================================
        // HIGH LEVEL
        // =====================================================

        public DeviceInfo? GetDeviceInfo()
        {
            if (!SendHello())
                return null;

            string? response = ReadLine();

            if (string.IsNullOrWhiteSpace(response))
                return null;

            return JsonProtocol.ParseDeviceInfo(response);
        }

        public FirmwareConfig? GetConfiguration()
        {
            if (!SendGetConfig())
                return null;

            string? response = ReadLine();

            if (string.IsNullOrWhiteSpace(response))
                return null;

            return JsonProtocol.ParseFirmwareConfig(response);
        }

        public bool SaveConfiguration()
        {
            return SendSave();
        }

        public bool SetParameter(string name, object value)
        {
            return SendSet(name, value);
        }

        public void Dispose()
        {
            Disconnect();
        }
    }
}