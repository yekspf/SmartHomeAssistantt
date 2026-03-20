using System;
using System.Collections.Generic;
using System;
using System.Windows;
using SmartHomeAssistant.Models;
using SmartHomeAssistant.Repositories;


namespace SmartHomeAssistant.Views
{
    public partial class AddDeviceDialog : Window
    {
        private readonly DeviceRepository _deviceRepository;
        public Device NewDevice { get; private set; }

        // Свойства для привязки
        public string DeviceName { get; set; }
        public string SelectedDeviceType { get; set; }
        public string IPAddress { get; set; }
        public string Port { get; set; }
        public bool IsActive { get; set; }

        public System.Collections.Generic.List<string> DeviceTypes { get; set; }

        public AddDeviceDialog()
        {
            InitializeComponent();
            _deviceRepository = new DeviceRepository();
            DataContext = this;

            DeviceTypes = new System.Collections.Generic.List<string>
            {
                "Лампа",
                "Розетка",
                "Термостат",
                "Датчик движения",
                "Камера",
                "Задвижка",
                "Другое"
            };

            SelectedDeviceType = DeviceTypes[0];
            IsActive = false;
        }

        private async void AddButton_Click(object sender, RoutedEventArgs e)
        { 
            if (string.IsNullOrWhiteSpace(DeviceName))
            {
                MessageBox.Show("Введите название устройства", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(IPAddress))
            {
                MessageBox.Show("Введите IP адрес устройства", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            int port = 0;
            if (!string.IsNullOrWhiteSpace(Port) && !int.TryParse(Port, out port))
            {
                MessageBox.Show("Порт должен быть числом", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                NewDevice = new Device
                {
                    Name = DeviceName,
                    Type = SelectedDeviceType,
                    IPAddress = IPAddress,
                    Port = string.IsNullOrWhiteSpace(Port) ? (int?)null : port,
                    Status = IsActive
                };

                int newId = await _deviceRepository.AddDeviceAsync(NewDevice);
                NewDevice.Id = newId;

                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при добавлении устройства: {ex.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}