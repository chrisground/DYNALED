using DYNALEDConfigurator.Protocol;
using DYNALEDConfigurator.Rendering;
using DYNALEDConfigurator.Services;
using System.Threading.Tasks;
using System.Windows;

namespace DYNALEDConfigurator
{
    public partial class MainWindow : Window
    {
        private readonly SerialService serial = new();

        private readonly LedStrip strip = new(71);

        private readonly AnimationEngine animation;

        public MainWindow()
        {
            InitializeComponent();

            animation = new AnimationEngine(strip);

            serial.RefreshPorts();

            ComPortBox.ItemsSource = serial.Ports;

            if (serial.Ports.Count > 0)
                ComPortBox.SelectedIndex = 0;

            ConnectButton.Click += ConnectButton_Click;

            Loaded += MainWindow_Loaded;
        }

        private async void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            await DemoSequence();
        }

        private async Task DemoSequence()
        {
            animation.Brake();
            Preview.Display(strip);
            await Task.Delay(500);

            animation.Reverse();
            Preview.Display(strip);
            await Task.Delay(500);

            animation.LeftBlinker();
            Preview.Display(strip);
            await Task.Delay(500);

            animation.RightBlinker();
            Preview.Display(strip);
            await Task.Delay(500);

            animation.Off();
            Preview.Display(strip);
        }

        private void ConnectButton_Click(object sender, RoutedEventArgs e)
        {
            if (ComPortBox.SelectedItem == null)
                return;

            string port = ComPortBox.SelectedItem.ToString()!;

            if (!serial.Connected)
            {
                if (!serial.Connect(port))
                {
                    MessageBox.Show("Unable to connect.");
                    return;
                }

                DeviceInfo? device = serial.GetDeviceInfo();

                if (device == null)
                {
                    MessageBox.Show("Connected, but no valid DYNALED response was received.");

                    serial.Disconnect();

                    return;
                }

                ConnectButton.Content = "Disconnect";

                Title =
                    $"DYNALED Configurator - FW {device.Firmware} - HW {device.Hardware}";
            }
            else
            {
                serial.Disconnect();

                ConnectButton.Content = "Connect";

                Title = "DYNALED Configurator";
            }
        }
    }
}