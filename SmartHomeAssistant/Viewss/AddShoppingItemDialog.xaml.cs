using System;
using System.Collections.Generic;
using System.Windows;
using SmartHomeAssistant.Models;
using SmartHomeAssistant.Repositories;

namespace SmartHomeAssistant.Views
{
    public partial class AddShoppingItemDialog : Window
    {
        private readonly ShoppingItemRepository _shoppingRepository;
        public ShoppingItem NewItem { get; private set; }

        // Свойства для привязки
        public string ItemName { get; set; }
        public string SelectedCategory { get; set; }
        public bool IsBought { get; set; }

        public List<string> Categories { get; set; }

        public AddShoppingItemDialog()
        {
            InitializeComponent();
            _shoppingRepository = new ShoppingItemRepository();
            DataContext = this;

            Categories = new List<string>
            {
                "Продукты",
                "Бытовая химия",
                "Электроника",
                "Одежда",
                "Дом и сад",
                "Здоровье",
                "Другое"
            };

            SelectedCategory = Categories[0];
            IsBought = false;
        }

        private async void AddButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(ItemName))
            {
                MessageBox.Show("Введите название товара", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                NewItem = new ShoppingItem
                {
                    Name = ItemName,
                    Category = SelectedCategory,
                    IsBought = IsBought
                };
                int newId = await _shoppingRepository.AddItemAsync(NewItem);
                NewItem.Id = newId;

                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при добавлении товара: {ex.Message}",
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