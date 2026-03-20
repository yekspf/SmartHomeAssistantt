using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using SmartHomeAssistant.Models;
using SmartHomeAssistant.Repositories;

namespace SmartHomeAssistant.Views
{
    public partial class AddScheduleDialog : Window
    {
        private readonly ScheduleRepository _scheduleRepository;
        public Schedule NewSchedule { get; private set; }
        public string TaskName { get; set; }
        public DateTime SelectedTime { get; set; }

        public bool IsMonday { get; set; }
        public bool IsTuesday { get; set; }
        public bool IsWednesday { get; set; }
        public bool IsThursday { get; set; }
        public bool IsFriday { get; set; }
        public bool IsSaturday { get; set; }
        public bool IsSunday { get; set; }

        public string DeviceAction { get; set; }

        private Schedule _editingSchedule;

        public AddScheduleDialog(Schedule schedule = null)
        {
            InitializeComponent();
            _scheduleRepository = new ScheduleRepository();
            DataContext = this;

            SelectedTime = DateTime.Now;

            if (schedule != null)
            {
                _editingSchedule = schedule;
                TaskName = schedule.TaskName;
                SelectedTime = DateTime.Today.Add(schedule.Time);
                DeviceAction = schedule.DeviceAction;


                var days = schedule.DaysOfWeek.Split(',');
                IsMonday = days.Contains("Monday");
                IsTuesday = days.Contains("Tuesday");
                IsWednesday = days.Contains("Wednesday");
                IsThursday = days.Contains("Thursday");
                IsFriday = days.Contains("Friday");
                IsSaturday = days.Contains("Saturday");
                IsSunday = days.Contains("Sunday");

                Title = "Редактирование задачи";
            }
            else
            {
                Title = "Добавление задачи";
            }
        }

        private async void AddButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TaskName))
            {
                MessageBox.Show("Введите название задачи", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(DeviceAction))
            {
                MessageBox.Show("Введите действие", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var selectedDays = new List<string>();
            if (IsMonday) selectedDays.Add("Monday");
            if (IsTuesday) selectedDays.Add("Tuesday");
            if (IsWednesday) selectedDays.Add("Wednesday");
            if (IsThursday) selectedDays.Add("Thursday");
            if (IsFriday) selectedDays.Add("Friday");
            if (IsSaturday) selectedDays.Add("Saturday");
            if (IsSunday) selectedDays.Add("Sunday");

            if (selectedDays.Count == 0)
            {
                MessageBox.Show("Выберите хотя бы один день недели", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                if (_editingSchedule != null)
                {
                    _editingSchedule.TaskName = TaskName;
                    _editingSchedule.Time = SelectedTime.TimeOfDay;
                    _editingSchedule.DaysOfWeek = string.Join(",", selectedDays);
                    _editingSchedule.DeviceAction = DeviceAction;

                    await _scheduleRepository.UpdateScheduleAsync(_editingSchedule);
                    NewSchedule = _editingSchedule;
                }
                else
                {
                    NewSchedule = new Schedule
                    {
                        TaskName = TaskName,
                        Time = SelectedTime.TimeOfDay,
                        DaysOfWeek = string.Join(",", selectedDays),
                        DeviceAction = DeviceAction
                    };

                    int newId = await _scheduleRepository.AddScheduleAsync(NewSchedule);
                    NewSchedule.Id = newId;
                }

                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении задачи: {ex.Message}",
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