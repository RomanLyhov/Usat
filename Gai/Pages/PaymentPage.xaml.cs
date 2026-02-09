using Gai.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace Gai.Pages
{
    public partial class PaymentPage : Page
    {
        private ShtrafContext _context;
        private List<FinePaymentViewModel> _fines;
        private Driver _currentDriver;
        private bool _isInitialized = false;

        public PaymentPage()
        {
            InitializeComponent();
            Loaded += OnPageLoaded;
        }

        private void OnPageLoaded(object sender, RoutedEventArgs e)
        {
            try
            {
                _context = new ShtrafContext();

                // Устанавливаем SelectedIndex ПОСЛЕ полной загрузки страницы
                SearchTypeComboBox.SelectedIndex = 0;
                _isInitialized = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка",
                                MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void SearchTypeComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (!_isInitialized) return;

            if (SearchTypeComboBox.SelectedIndex == 0)
            {
                SearchByLicensePanel.Visibility = Visibility.Visible;
                SearchByVinPanel.Visibility = Visibility.Collapsed;
            }
            else
            {
                SearchByLicensePanel.Visibility = Visibility.Collapsed;
                SearchByVinPanel.Visibility = Visibility.Visible;
            }
        }

        private void SearchDriverButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (SearchTypeComboBox.SelectedIndex == 0)
                {
                    var licenseNumber = LicenseNumberTextBox.Text.Trim();
                    if (string.IsNullOrWhiteSpace(licenseNumber))
                    {
                        MessageBox.Show("Введите номер водительского удостоверения",
                                        "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }

                    _currentDriver = _context.Drivers
                        .FirstOrDefault(d => d.НомерВодительскогоУдостоверения == licenseNumber);
                }
                else
                {
                    var vin = VinTextBox.Text.Trim();
                    if (string.IsNullOrWhiteSpace(vin))
                    {
                        MessageBox.Show("Введите VIN автомобиля",
                                        "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }

                    var vehicle = _context.Vehicles
                        .Include(v => v.IdВладельцаNavigation)
                        .FirstOrDefault(v => v.Vin == vin);

                    _currentDriver = vehicle?.IdВладельцаNavigation;
                }

                if (_currentDriver == null)
                {
                    MessageBox.Show("Водитель не найден. Проверьте введенные данные.",
                                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                ShowDriverInfo();
                LoadUnpaidFines();
                PaymentPanel.Visibility = Visibility.Visible;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка поиска: {ex.Message}", "Ошибка",
                                MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ShowDriverInfo()
        {
            if (_currentDriver == null) return;

            DriverInfoText.Text = $"Водитель: {_currentDriver.Фио}";
            DriverDetailsText.Text = $"Номер удостоверения: {_currentDriver.НомерВодительскогоУдостоверения}\n" +
                                    $"Телефон: {_currentDriver.Телефон ?? "не указан"}\n" +
                                    $"Адрес: {_currentDriver.Адрес ?? "не указан"}";
        }

        private void LoadUnpaidFines()
        {
            if (_context == null || _currentDriver == null) return;

            try
            {
                var unpaidFines = _context.Fines
                    .Include(f => f.IdВодителяNavigation)
                    .Include(f => f.IdСтатьиNavigation)
                    .Include(f => f.IdТранспортногоСредстваNavigation)
                    .Where(f => f.СтатусОплаты.ToLower() != "оплачен" &&
                                f.IdВодителя == _currentDriver.Id)
                    .ToList();

                if (!unpaidFines.Any())
                {
                    NoFinesText.Visibility = Visibility.Visible;
                    FinesListPanel.Visibility = Visibility.Collapsed;
                    PaymentDataPanel.Visibility = Visibility.Collapsed;
                    PayButton.IsEnabled = false;
                    return;
                }

                // Отписываемся от старых событий
                if (_fines != null)
                {
                    foreach (var fine in _fines)
                    {
                        fine.PropertyChanged -= Fine_PropertyChanged;
                    }
                }

                _fines = unpaidFines.Select(f => new FinePaymentViewModel
                {
                    Id = f.Id,
                    Уин = f.Уин,
                    СуммаШтрафа = f.СуммаШтрафа,
                    ДатаНарушения = f.ДатаНарушения.ToDateTime(TimeOnly.MinValue),
                    IdВодителя = f.IdВодителя,
                    ВодительФИО = f.IdВодителяNavigation?.Фио ?? "Неизвестно",
                    Статья = f.IdСтатьиNavigation?.НомерСтатьи ?? "Неизвестно",
                    VehicleNumber = f.IdТранспортногоСредстваNavigation?.ГосударственныйНомер ?? "Неизвестно",
                    IsSelected = false
                }).ToList();

                // Подписываемся на событие изменения IsSelected
                foreach (var fine in _fines)
                {
                    fine.PropertyChanged += Fine_PropertyChanged;
                }

                UnpaidFinesDataGrid.ItemsSource = _fines;
                UpdateTotalAmount();

                NoFinesText.Visibility = Visibility.Collapsed;
                FinesListPanel.Visibility = Visibility.Visible;
                PaymentDataPanel.Visibility = Visibility.Visible;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки штрафов: {ex.Message}", "Ошибка",
                                MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Обработчик изменения состояния чекбокса
        private void Fine_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(FinePaymentViewModel.IsSelected))
            {
                UpdateTotalAmount();
            }
        }

        private void UpdateTotalAmount()
        {
            if (_fines == null) return;

            var selectedFines = _fines.Where(f => f.IsSelected).ToList();
            var totalAmount = selectedFines.Sum(f => f.СуммаШтрафа);
            var count = selectedFines.Count;

            TotalAmountText.Text = $"{totalAmount:N2} руб.";
            SelectedCountText.Text = $"Выбрано {count} штрафов";

            // Упрощаем: кнопка активна, если есть выбранные штрафы
            // Валидацию платежных данных будем проверять только при нажатии кнопки
            PayButton.IsEnabled = count > 0;

            // Для отладки можно добавить сообщение
            if (!PayButton.IsEnabled)
            {
                // Для отладки
                // System.Diagnostics.Debug.WriteLine($"Кнопка не активна. Выбрано штрафов: {count}");
            }
            else
            {
                // Для отладки
                // System.Diagnostics.Debug.WriteLine($"Кнопка активна. Выбрано штрафов: {count}");
            }
        }

        private bool ValidatePaymentData()
        {
            // Проверяем номер карты
            if (string.IsNullOrWhiteSpace(CardNumberTextBox.Text))
            {
                MessageBox.Show("Введите номер карты", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }

            var cardNumber = CardNumberTextBox.Text.Replace(" ", "");
            if (cardNumber.Length != 16 || !cardNumber.All(char.IsDigit))
            {
                MessageBox.Show("Номер карты должен содержать 16 цифр", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }

            // Проверяем месяц
            if (string.IsNullOrWhiteSpace(ExpiryMonthTextBox.Text))
            {
                MessageBox.Show("Введите месяц", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }

            if (!int.TryParse(ExpiryMonthTextBox.Text, out int month) || month < 1 || month > 12)
            {
                MessageBox.Show("Месяц должен быть от 01 до 12", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }

            // Проверяем год
            if (string.IsNullOrWhiteSpace(ExpiryYearTextBox.Text))
            {
                MessageBox.Show("Введите год", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }

            if (!int.TryParse(ExpiryYearTextBox.Text, out int year) || year < 0 || year > 99)
            {
                MessageBox.Show("Год должен быть от 00 до 99", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }

            // Проверка срока действия
            var currentYear = DateTime.Now.Year % 100;
            var currentMonth = DateTime.Now.Month;

            if (year < currentYear || (year == currentYear && month < currentMonth))
            {
                MessageBox.Show("Срок действия карты истек", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }

            // Проверяем CVV
            if (string.IsNullOrWhiteSpace(CvvTextBox.Text))
            {
                MessageBox.Show("Введите CVV код", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }

            if (CvvTextBox.Text.Length != 3 || !CvvTextBox.Text.All(char.IsDigit))
            {
                MessageBox.Show("CVV код должен содержать 3 цифры", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }

            // Проверяем имя владельца
            if (string.IsNullOrWhiteSpace(CardHolderTextBox.Text))
            {
                MessageBox.Show("Введите имя владельца карты", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }

            return true;
        }

        private void SelectAllCheckBox_Checked(object sender, RoutedEventArgs e)
        {
            if (_fines == null) return;

            foreach (var fine in _fines)
            {
                fine.IsSelected = true;
            }

            // Обновляем DataGrid
            UnpaidFinesDataGrid.Items.Refresh();
            UpdateTotalAmount();
        }

        private void SelectAllCheckBox_Unchecked(object sender, RoutedEventArgs e)
        {
            if (_fines == null) return;

            foreach (var fine in _fines)
            {
                fine.IsSelected = false;
            }

            // Обновляем DataGrid
            UnpaidFinesDataGrid.Items.Refresh();
            UpdateTotalAmount();
        }

        private void CardNumberTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            var text = CardNumberTextBox.Text.Replace(" ", "");
            if (text.Length > 0 && text.All(char.IsDigit))
            {
                var formatted = string.Empty;
                for (int i = 0; i < text.Length; i++)
                {
                    if (i > 0 && i % 4 == 0)
                        formatted += " ";
                    formatted += text[i];
                }

                if (CardNumberTextBox.Text != formatted)
                {
                    CardNumberTextBox.Text = formatted;
                    CardNumberTextBox.CaretIndex = formatted.Length;
                }
            }
        }

        private void ExpiryMonthTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            // Логика изменения месяца
        }

        private void ExpiryYearTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            // Логика изменения года
        }

        private void CvvTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            // Логика изменения CVV
        }

        private void CardHolderTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            // Логика изменения имени владельца
        }

        private void GoToMainPage_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.Navigate(new Glavn());
        }

        private void PayButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var selectedFines = _fines.Where(f => f.IsSelected).ToList();

                if (selectedFines.Count == 0)
                {
                    MessageBox.Show("Выберите хотя бы один штраф для оплаты.",
                                    "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Проверяем платежные данные
                if (!ValidatePaymentData())
                {
                    return; // Сообщение об ошибке уже показано в ValidatePaymentData
                }

                var result = MessageBox.Show(
                    $"Вы уверены, что хотите оплатить {selectedFines.Count} штрафов на сумму {selectedFines.Sum(f => f.СуммаШтрафа):N2} руб.?",
                    "Подтверждение оплаты",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    foreach (var selectedFine in selectedFines)
                    {
                        var fine = _context.Fines.Find(selectedFine.Id);
                        if (fine != null && fine.IdВодителя == _currentDriver.Id)
                        {
                            fine.СтатусОплаты = "Оплачен";

                            var payment = new Payment
                            {
                                IdШтрафа = fine.Id,
                                ДатаПлатежа = DateOnly.FromDateTime(DateTime.Now),
                                СпособОплаты = "Банковская карта",
                                СуммаПлатежа = fine.СуммаШтрафа
                            };

                            _context.Payments.Add(payment);
                        }
                    }

                    _context.SaveChanges();

                    MessageBox.Show(
                        $"Успешно оплачено {selectedFines.Count} штрафов на сумму {selectedFines.Sum(f => f.СуммаШтрафа):N2} руб.",
                        "Оплата успешна",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);

                    LoadUnpaidFines();
                    ClearPaymentForm();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при оплате: {ex.Message}",
                                "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ClearPaymentForm()
        {
            CardNumberTextBox.Text = "";
            ExpiryMonthTextBox.Text = "";
            ExpiryYearTextBox.Text = "";
            CvvTextBox.Text = "";
            CardHolderTextBox.Text = "";
            SelectAllCheckBox.IsChecked = false;
        }

        public class FinePaymentViewModel : INotifyPropertyChanged
        {
            public int Id { get; set; }
            public string Уин { get; set; }
            public decimal СуммаШтрафа { get; set; }
            public DateTime ДатаНарушения { get; set; }
            public int? IdВодителя { get; set; }
            public string ВодительФИО { get; set; }
            public string Статья { get; set; }
            public string VehicleNumber { get; set; }

            private bool _isSelected;
            public bool IsSelected
            {
                get { return _isSelected; }
                set
                {
                    if (_isSelected != value)
                    {
                        _isSelected = value;
                        OnPropertyChanged(nameof(IsSelected));
                    }
                }
            }

            public event PropertyChangedEventHandler PropertyChanged;
            protected virtual void OnPropertyChanged(string propertyName)
            {
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
            }
        }

        private void Page_Unloaded(object sender, RoutedEventArgs e)
        {
            _context?.Dispose();
        }
    }
}