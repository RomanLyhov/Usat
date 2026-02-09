using Gai.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;

namespace Gai.Pages
{
    public partial class AddVehiclePage : Page
    {
        private ShtrafContext _context;

        public AddVehiclePage()
        {
            InitializeComponent();
            Loaded += AddVehiclePage_Loaded;
        }

        private void AddVehiclePage_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                _context = new ShtrafContext();
                LoadOwners();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка",
                                MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadOwners()
        {
            try
            {
                var owners = _context.Drivers
                    .OrderBy(d => d.Фио)
                    .ToList();
                OwnerComboBox.ItemsSource = owners;

                if (!owners.Any())
                {
                    MessageBox.Show("В системе нет зарегистрированных водителей. Сначала добавьте водителя.",
                                    "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки списка водителей: {ex.Message}", "Ошибка",
                                MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LicensePlateTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            // Автоматически приводим к верхнему регистру
            if (!string.IsNullOrEmpty(LicensePlateTextBox.Text))
            {
                var cursorPosition = LicensePlateTextBox.SelectionStart;
                LicensePlateTextBox.Text = LicensePlateTextBox.Text.ToUpper();
                LicensePlateTextBox.SelectionStart = cursorPosition;
            }
        }

        private void VinTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            // Автоматически приводим к верхнему регистру
            if (!string.IsNullOrEmpty(VinTextBox.Text))
            {
                var cursorPosition = VinTextBox.SelectionStart;
                VinTextBox.Text = VinTextBox.Text.ToUpper();
                VinTextBox.SelectionStart = cursorPosition;
            }
        }

        private bool ValidateInput()
        {
            // Проверка выбора владельца
            if (OwnerComboBox.SelectedItem == null)
            {
                MessageBox.Show("Выберите владельца транспортного средства", "Ошибка",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                OwnerComboBox.Focus();
                return false;
            }

            // Проверка государственного номера
            if (string.IsNullOrWhiteSpace(LicensePlateTextBox.Text))
            {
                MessageBox.Show("Введите государственный номер", "Ошибка",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                LicensePlateTextBox.Focus();
                return false;
            }

            var licensePlate = LicensePlateTextBox.Text.Trim().ToUpper();

            // Проверка формата (пример: А123БВ777 или X777XX777)
            var licensePlateRegex = new Regex(@"^[А-ЯA-Z]\d{3}[А-ЯA-Z]{2}\d{3}$|^[А-ЯA-Z]\d{3}[А-ЯA-Z]{2,3}\d{2,3}$");
            if (!licensePlateRegex.IsMatch(licensePlate))
            {
                MessageBox.Show("Неверный формат государственного номера.\nПример правильного формата: А123БВ777 или X777XX777",
                                "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                LicensePlateTextBox.Focus();
                return false;
            }

            // Проверка на уникальность госномера
            try
            {
                var existingLicensePlate = _context.Vehicles
                    .Any(v => v.ГосударственныйНомер.ToUpper() == licensePlate);
                if (existingLicensePlate)
                {
                    MessageBox.Show($"Транспортное средство с номером '{licensePlate}' уже существует", "Ошибка",
                                    MessageBoxButton.OK, MessageBoxImage.Warning);
                    LicensePlateTextBox.Focus();
                    return false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка проверки номера: {ex.Message}", "Ошибка",
                                MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }

            // Проверка VIN номера
            if (string.IsNullOrWhiteSpace(VinTextBox.Text))
            {
                MessageBox.Show("Введите VIN номер", "Ошибка",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                VinTextBox.Focus();
                return false;
            }

            var vin = VinTextBox.Text.Trim().ToUpper();

            // VIN должен быть 17 символов (цифры и буквы, кроме I, O, Q)
            var vinRegex = new Regex(@"^[A-HJ-NPR-Z0-9]{17}$");
            if (!vinRegex.IsMatch(vin))
            {
                MessageBox.Show("Неверный формат VIN номера.\nVIN должен содержать 17 символов (цифры и буквы, кроме I, O, Q)",
                                "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                VinTextBox.Focus();
                return false;
            }

            // Проверка на уникальность VIN
            try
            {
                var existingVin = _context.Vehicles
                    .Any(v => v.Vin.ToUpper() == vin);
                if (existingVin)
                {
                    MessageBox.Show($"Транспортное средство с VIN '{vin}' уже существует", "Ошибка",
                                    MessageBoxButton.OK, MessageBoxImage.Warning);
                    VinTextBox.Focus();
                    return false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка проверки VIN: {ex.Message}", "Ошибка",
                                MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }

            return true;
        }

        private void AddVehicleButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!ValidateInput()) return;

                var newVehicle = new Vehicle
                {
                    IdВладельца = (int)OwnerComboBox.SelectedValue,
                    ГосударственныйНомер = LicensePlateTextBox.Text.Trim().ToUpper(),
                    Vin = VinTextBox.Text.Trim().ToUpper()
                };

                _context.Vehicles.Add(newVehicle);
                _context.SaveChanges();

                // Получаем имя владельца для сообщения
                var ownerName = ((Driver)OwnerComboBox.SelectedItem)?.Фио ?? "Неизвестно";

                MessageBox.Show($"✅ Транспортное средство успешно добавлено!\n\n" +
                              $"📋 Госномер: {newVehicle.ГосударственныйНомер}\n" +
                              $"🔑 VIN: {newVehicle.Vin}\n" +
                              $"👤 Владелец: {ownerName}",
                              "Успех",
                              MessageBoxButton.OK, MessageBoxImage.Information);

                ClearForm();
            }
            catch (DbUpdateException dbEx)
            {
                string errorMessage = "Ошибка при добавлении транспортного средства";
                if (dbEx.InnerException != null)
                {
                    errorMessage += $": {dbEx.InnerException.Message}";
                }
                MessageBox.Show(errorMessage, "Ошибка БД",
                                MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при добавлении транспортного средства: {ex.Message}",
                                "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ClearForm()
        {
            // Очищаем форму, но оставляем список владельцев
            OwnerComboBox.SelectedIndex = -1;
            LicensePlateTextBox.Text = "";
            VinTextBox.Text = "";

            // Фокус на первое поле
            OwnerComboBox.Focus();
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.Navigate(new VehiclesPage());
        }

        // Методы навигации
        private void GoToMainPage_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.Navigate(new Glavn());
        }

        private void GoToFinesPage_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.Navigate(new FinesPage());
        }

        private void GoToDriversPage_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.Navigate(new DriversPage());
        }

        private void GoToVehiclesPage_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.Navigate(new VehiclesPage());
        }

        
    }
}