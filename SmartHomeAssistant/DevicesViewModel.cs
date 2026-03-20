using SmartHomeAssistant.Models;
using SmartHomeAssistant.Repositories;
using SmartHomeAssistant.ViewModels;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Windows.Input;

namespace SmartHomeAssistant
{
    public class DevicesViewModel : ViewModelBase
    {
        private readonly DeviceRepository _repository;
        private ObservableCollection<Device> _devices;
        private bool _isLoading;
        public ObservableCollection<Device> Devices
        {
            get => _devices;
            set { _devices = value; OnPropertyChanged(); }
        }
        public bool IsLoading
        {
            get => _isLoading;
            set { _isLoading = value; OnPropertyChanged(); }
        }
        public ICommand LoadDevicesCommand { get; }

        public DevicesViewModel(string connectionString)
        {
            _repository = new DeviceRepository(connectionString);
            Devices = new ObservableCollection<Device>();
            LoadDevicesCommand = new RelayCommand(async () => await LoadDevicesAsync()); 
        }

        private async Task LoadDevicesAsync()
        {
            IsLoading = true;
            try
            {
                var list = await _repository.GetAllDevicesAsync();
                Devices.Clear();
                foreach (var item in list)
                    Devices.Add(item);
            }
            finally
            {
                IsLoading = false;
            }
        }   
        public async Task ToggleDeviceStatusAsync(Device device)
        {
            bool newStatus = !device.Status;
            await _repository.UpdateDeviceStatusAsync(device.Id, newStatus);
            device.Status = newStatus;
        }
    }
}
