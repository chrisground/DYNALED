using System;
using System.Collections.ObjectModel;

namespace DYNALEDConfigurator.Logging
{
    public class LogService
    {
        public ObservableCollection<string> Messages { get; }
            = new ObservableCollection<string>();

        public void Info(string message)
        {
            Add("INFO", message);
        }

        public void Warning(string message)
        {
            Add("WARN", message);
        }

        public void Error(string message)
        {
            Add("ERROR", message);
        }

        public void Tx(string message)
        {
            Add("TX", message);
        }

        public void Rx(string message)
        {
            Add("RX", message);
        }

        private void Add(string type, string message)
        {
            string time = DateTime.Now.ToString("HH:mm:ss");

            Messages.Add($"[{time}] {type,-5} {message}");

            if (Messages.Count > 500)
                Messages.RemoveAt(0);
        }

        public void Clear()
        {
            Messages.Clear();
        }
    }
}