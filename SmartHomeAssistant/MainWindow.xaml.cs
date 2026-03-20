using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Windows.Input;
using System.Windows;
using SmartHomeAssistant.Models;
using SmartHomeAssistant.Repositories;
using SmartHomeAssistant.Views;

namespace SmartHomeAssistant.ViewModels
{
    public partial class MainViewModel : ViewModelBase
    {

        private async Task ShowAddDeviceDialogAsync()
        {
            var dialog = new AddDeviceDialog();
            if (dialog.ShowDialog() == true && dialog.NewDevice != null)
            {
                Devices.Add(dialog.NewDevice);
                await _deviceRepository.AddDeviceAsync(dialog.NewDevice);
                MessageBox.Show($"Устройство \"{dialog.NewDevice.Name}\" успешно добавлено!",
                    "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private async Task AddShoppingItemAsync()
        {
            var dialog = new AddShoppingItemDialog();
            if (dialog.ShowDialog() == true && dialog.NewItem != null)
            {
                ShoppingItems.Add(dialog.NewItem);
                await _shoppingRepository.AddItemAsync(dialog.NewItem);

                if (!Categories.Contains(dialog.NewItem.Category))
                {
                    Categories.Add(dialog.NewItem.Category);
                }

                ApplyFilter();
                MessageBox.Show($"Товар \"{dialog.NewItem.Name}\" добавлен в список покупок!",
                    "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private async Task AddScheduleAsync()
        {
            var dialog = new AddScheduleDialog();
            if (dialog.ShowDialog() == true && dialog.NewSchedule != null)
            {
                Schedules.Add(dialog.NewSchedule);
                await _scheduleRepository.AddScheduleAsync(dialog.NewSchedule);
                UpdateNextTaskInfo();
                MessageBox.Show($"Задача \"{dialog.NewSchedule.TaskName}\" добавлена в расписание!",
                    "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private async Task EditScheduleAsync(Schedule schedule)
        {
            if (schedule == null) return;

            var dialog = new AddScheduleDialog(schedule);
            if (dialog.ShowDialog() == true && dialog.NewSchedule != null)
            {
                var index = Schedules.IndexOf(schedule);
                if (index >= 0)
                {
                    Schedules[index] = dialog.NewSchedule;
                }

                await _scheduleRepository.UpdateScheduleAsync(dialog.NewSchedule);
                UpdateNextTaskInfo();
                MessageBox.Show($"Задача \"{dialog.NewSchedule.TaskName}\" успешно обновлена!",
                    "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private async Task DeleteScheduleAsync(Schedule schedule)
        {
            if (schedule == null) return;

            var result = MessageBox.Show($"Вы уверены, что хотите удалить задачу \"{schedule.TaskName}\"?",
                "Подтверждение удаления", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    await _scheduleRepository.DeleteScheduleAsync(schedule.Id);
                    Schedules.Remove(schedule);
                    UpdateNextTaskInfo();
                    MessageBox.Show("Задача успешно удалена!", "Успех",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при удалении задачи: {ex.Message}",
                        "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private async Task DeleteSelectedItemsAsync()
        {
            var selectedItems = new ObservableCollection<ShoppingItem>();
            foreach (var item in FilteredShoppingItems)
            {
                if (item.IsSelected)
                {
                    selectedItems.Add(item);
                }
            }

            if (selectedItems.Count == 0)
            {
                MessageBox.Show("Выберите товары для удаления", "Информация",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var result = MessageBox.Show($"Вы уверены, что хотите удалить {selectedItems.Count} товар(ов)?",
                "Подтверждение удаления", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    foreach (var item in selectedItems)
                    {
                        await _shoppingRepository.DeleteItemAsync(item.Id);
                        ShoppingItems.Remove(item);
                    }
                    ApplyFilter();
                    MessageBox.Show("Выбранные товары успешно удалены!", "Успех",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при удалении товаров: {ex.Message}",
                        "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private async Task ToggleBoughtAsync(ShoppingItem item)
        {
            if (item == null) return;

            try
            {
                item.IsBought = !item.IsBought;
                await _shoppingRepository.UpdateItemStatusAsync(item.Id, item.IsBought);
                OnPropertyChanged(nameof(TotalItemsCount));
                OnPropertyChanged(nameof(BoughtItemsCount));
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при обновлении статуса: {ex.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                item.IsBought = !item.IsBought;
            }
        }

        private void ResetFilter()
        {
            SelectedCategory = null;
            ApplyFilter();
        }

        private void ApplyFilter()
        {
            FilteredShoppingItems.Clear();

            var filtered = string.IsNullOrEmpty(SelectedCategory)
                ? ShoppingItems
                : new ObservableCollection<ShoppingItem>(
                    System.Linq.Enumerable.Where(ShoppingItems, i => i.Category == SelectedCategory));

            foreach (var item in filtered)
            {
                FilteredShoppingItems.Add(item);
            }
        }
        public int TotalItemsCount => ShoppingItems.Count;
        public int BoughtItemsCount => System.Linq.Enumerable.Count(ShoppingItems, i => i.IsBought);

        private void UpdateNextTaskInfo()
        {
            if (Schedules.Count == 0)
            {
                NextTaskInfo = "Нет запланированных задач";
                return;
            }

            var now = DateTime.Now;
            var nextTask = FindNextTask(now);

            if (nextTask != null)
            {
                var nextRun = GetNextRunTime(nextTask, now);
                NextTaskInfo = $"Следующая задача: \"{nextTask.TaskName}\" в {nextRun:HH:mm} {nextRun:dd.MM.yyyy}";
            }
            else
            {
                NextTaskInfo = "Нет ближайших задач";
            }
        }

        private Schedule FindNextTask(DateTime currentTime)
        {
            foreach (var task in Schedules)
            {
                var nextRun = GetNextRunTime(task, currentTime);
                if (nextRun > currentTime)
                {
                    return task;
                }
            }
            return null;
        }

        private DateTime GetNextRunTime(Schedule task, DateTime currentTime)
        {
            var taskTime = currentTime.Date.Add(task.Time);
            if (taskTime <= currentTime)
            {
                taskTime = taskTime.AddDays(1);
            }
            return taskTime;
        }

        public string NextTaskInfo
        {
            get => _nextTaskInfo;
            set { _nextTaskInfo = value; OnPropertyChanged(); }
        }
        private void StartVoiceRecognition()
        {
            try
            {
                _voiceService.Start();
                VoiceStatus = "Слушаю...";
                VoiceStatusColor = "#28A745";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка запуска распознавания: {ex.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void StopVoiceRecognition()
        {
            _voiceService.Stop();
            VoiceStatus = "Распознавание остановлено";
            VoiceStatusColor = "#DC3545";
        }

        private void TestSpeech()
        {
            _voiceService.Speak("Привет! Я ваш персональный ассистент. Чем могу помочь?");
        }

        private void OnVoiceCommandRecognized(string command)
        {
            Application.Current.Dispatcher.Invoke(() =>
            {
                VoiceCommandsHistory.Insert(0, new VoiceCommand
                {
                    Timestamp = DateTime.Now,
                    Command = command
                });

                ProcessVoiceCommand(command);
            });
        }

        private void OnVoiceStatusChanged(string status)
        {
            Application.Current.Dispatcher.Invoke(() =>
            {
                VoiceStatus = status;
            });
        }

        private void ProcessVoiceCommand(string command)
        {
            command = command.ToLower();

            if (command.Contains("включи свет"))
            {
  
                foreach (var device in Devices)
                {
                    if (device.Type == "Лампа")
                    {
                        Task.Run(async () => await ToggleDeviceAsync(device, true));
                    }
                }
                _voiceService.Speak("Включаю свет");
            }
            else if (command.Contains("выключи свет"))
            {

                foreach (var device in Devices)
                {
                    if (device.Type == "Лампа")
                    {
                        Task.Run(async () => await ToggleDeviceAsync(device, false));
                    }
                }
                _voiceService.Speak("Выключаю свет");
            }
            else if (command.Contains("что купить"))
            {
                var notBought = System.Linq.Enumerable.Where(ShoppingItems, i => !i.IsBought);
                if (System.Linq.Enumerable.Any(notBought))
                {
                    var items = string.Join(", ", System.Linq.Enumerable.Take(notBought, 5).Select(i => i.Name));
                    _voiceService.Speak($"Вам нужно купить: {items}");
                }
                else
                {
                    _voiceService.Speak("Список покупок пуст");
                }
            }
            else if (command.Contains("добавить в список покупок"))
            {

                var parts = command.Split(new[] { "добавить в список покупок" }, StringSplitOptions.None);
                if (parts.Length > 1)
                {
                    var itemName = parts[1].Trim();
                    if (!string.IsNullOrEmpty(itemName))
                    {
                        Task.Run(async () =>
                        {
                            var newItem = new ShoppingItem
                            {
                                Name = itemName,
                                Category = "Другое",
                                IsBought = false
                            };
                            await _shoppingRepository.AddItemAsync(newItem);
                            Application.Current.Dispatcher.Invoke(() =>
                            {
                                ShoppingItems.Add(newItem);
                                ApplyFilter();
                            });
                            _voiceService.Speak($"Добавляю {itemName} в список покупок");
                        });
                    }
                }
            }
            else if (command.Contains("какая погода"))
            {
                _voiceService.Speak("Извините, функция погоды находится в разработке");
            }
        }

        private async Task ToggleDeviceAsync(Device device, bool? status = null)
        {
            if (device == null) return;

            bool newStatus = status ?? !device.Status;
            try
            {
                await _deviceRepository.UpdateDeviceStatusAsync(device.Id, newStatus);
                device.Status = newStatus;

                if (!string.IsNullOrEmpty(device.IPAddress))
                {
                    await _networkService.SendCommandToDevice(device.IPAddress, device.Port ?? 80,
                        newStatus ? "ON" : "OFF");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при управлении устройством: {ex.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);

                device.Status = !newStatus;
            }
        }

        public string VoiceStatus
        {
            get => _voiceStatus;
            set { _voiceStatus = value; OnPropertyChanged(); }
        }

        public string VoiceStatusColor
        {
            get => _voiceStatusColor;
            set { _voiceStatusColor = value; OnPropertyChanged(); }
        }

        public ObservableCollection<VoiceCommand> VoiceCommandsHistory
        {
            get => _voiceCommandsHistory;
            set { _voiceCommandsHistory = value; OnPropertyChanged(); }
        }
    }
}

public class VoiceCommand
{
    public DateTime Timestamp { get; set; }
    public string Command { get; set; }
}