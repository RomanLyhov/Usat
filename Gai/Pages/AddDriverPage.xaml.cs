using Gai.Models;
using Gai.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Gai.Pages
{
    /// <summary>
    /// Логика взаимодействия для AddDriverPage.xaml
    /// </summary>
    public partial class AddDriverPage : Page
    {
        private DataService _dataService;
        public AddDriverPage()
        {
            InitializeComponent();
            _dataService = new DataService();
            Loaded += AddDriverPage_Loaded;
        }
        private void AddDriverPage_Loaded(object sender, RoutedEventArgs e)
        {
            FioTextBox.Focus();
        }

        private async void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Проверка валидации
                if (!ValidateInput())
                    return;

                // Создаем нового водителя
                var driver = new Driver
                {
                    Фио = FioTextBox.Text.Trim(),
                    НомерВодительскогоУдостоверения = LicenseNumberTextBox.Text.Trim(),
                    ДатаРождения = DateOfBirthPicker.SelectedDate,
                    Адрес = AddressTextBox.Text.Trim(),
                    Телефон = PhoneTextBox.Text.Trim(),
                    ДатаВыдачиПрав = LicenseIssueDatePicker.SelectedDate,
                    ДатаОкончанияПрав = LicenseExpiryDatePicker.SelectedDate,
                    КатегорииПрав = LicenseCategoryTextBox.Text.Trim(),
                    Статус = "Активен"
                };

                // Добавляем в базу данных
                await _dataService.AddDriverAsync(driver);

                // Успех
                MessageBox.Show("Водитель успешно добавлен в базу данных!", "Успех",
                    MessageBoxButton.OK, MessageBoxImage.Information);

                // Возвращаемся на предыдущую страницу
                NavigationService?.GoBack();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении водителя:\n{ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private bool ValidateInput()
        {
            ErrorTextBlock.Text = "";
            ErrorTextBlock.Visibility = Visibility.Collapsed;

            if (string.IsNullOrWhiteSpace(FioTextBox.Text))
            {
                ShowError("Введите ФИО водителя");
                return false;
            }

            if (string.IsNullOrWhiteSpace(LicenseNumberTextBox.Text))
            {
                ShowError("Введите номер водительского удостоверения");
                return false;
            }

            if (DateOfBirthPicker.SelectedDate == null)
            {
                ShowError("Выберите дату рождения");
                return false;
            }

            if ((DateTime.Now - DateOfBirthPicker.SelectedDate.Value).TotalDays / 365 < 18)
            {
                ShowError("Водитель должен быть старше 18 лет");
                return false;
            }

            return true;
        }

        private void ShowError(string message)
        {
            ErrorTextBlock.Text = message;
            ErrorTextBlock.Visibility = Visibility.Visible;
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.GoBack();
        }

        // Обработчики для автозаполнения дат
        private void DateOfBirthPicker_SelectedDateChanged(object sender, SelectionChangedEventArgs e)
        {
            if (DateOfBirthPicker.SelectedDate.HasValue && LicenseIssueDatePicker.SelectedDate == null)
            {
                // Устанавливаем дату выдачи прав (18 лет с даты рождения)
                var minIssueDate = DateOfBirthPicker.SelectedDate.Value.AddYears(18);
                LicenseIssueDatePicker.SelectedDate = minIssueDate;

                if (LicenseExpiryDatePicker.SelectedDate == null)
                {
                    LicenseExpiryDatePicker.SelectedDate = minIssueDate.AddYears(10);
                }
            }
        }

        private void LicenseIssueDatePicker_SelectedDateChanged(object sender, SelectionChangedEventArgs e)
        {
            if (LicenseIssueDatePicker.SelectedDate.HasValue && LicenseExpiryDatePicker.SelectedDate == null)
            {
                LicenseExpiryDatePicker.SelectedDate = LicenseIssueDatePicker.SelectedDate.Value.AddYears(10);
            }
        }

        // Обработка нажатия Enter для быстрого сохранения
        private void TextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                SaveButton_Click(sender, e);
            }
        }
    }
}
