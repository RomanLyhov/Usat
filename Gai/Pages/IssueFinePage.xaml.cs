using Gai.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace Gai.Pages
{
    public partial class IssueFinePage : Page
    {
        private ShtrafContext _context;
        private Driver _selectedDriver;
        private Vehicle _selectedVehicle;

        public IssueFinePage()
        {
            InitializeComponent();
            Loaded += IssueFinePage_Loaded;
        }

        private void IssueFinePage_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                _context = new ShtrafContext();
                LoadData();
                ViolationDatePicker.SelectedDate = DateTime.Now;

                // Проверяем доступ
                if (!UserManager.IsPoliceOfficer)
                {
                    MessageBox.Show("Доступ запрещен. Только сотрудники ГИБДД могут выписывать штрафы.",
                        "Ошибка доступа", MessageBoxButton.OK, MessageBoxImage.Warning);
                    NavigationService?.GoBack();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка",
                                MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadData()
        {
            var drivers = _context.Drivers
                .Include(d => d.Vehicles)
                .ToList();
            DriverComboBox.ItemsSource = drivers;

            var vehicles = _context.Vehicles
                .Include(v => v.IdВладельцаNavigation)
                .ToList();
            VehicleComboBox.ItemsSource = vehicles;

            var articles = _context.Articles.ToList();
            ArticleComboBox.ItemsSource = articles;

            var officers = _context.PoliceOfficers.ToList();
            OfficerComboBox.ItemsSource = officers;

            // Добавляем обработчики выбора
            DriverComboBox.SelectionChanged += DriverComboBox_SelectionChanged;
            VehicleComboBox.SelectionChanged += VehicleComboBox_SelectionChanged;
        }

        private void DriverComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (DriverComboBox.SelectedItem is Driver selectedDriver)
            {
                _selectedDriver = selectedDriver;

                // Получаем автомобили водителя
                var driverVehicles = _context.Vehicles
                    .Where(v => v.IdВладельца == selectedDriver.Id)
                    .ToList();

                if (driverVehicles.Any())
                {
                    VehicleComboBox.ItemsSource = driverVehicles;
                    VehicleComboBox.SelectedItem = driverVehicles.FirstOrDefault();
                }
                else
                {
                    VehicleComboBox.ItemsSource = _context.Vehicles
                        .Include(v => v.IdВладельцаNavigation)
                        .ToList();
                    VehicleComboBox.SelectedIndex = -1;
                    MessageBox.Show($"У водителя {selectedDriver.Фио} нет зарегистрированных транспортных средств",
                        "Внимание", MessageBoxButton.OK, MessageBoxImage.Information);
                }

                GenerateUin();
            }
        }

        private void VehicleComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (VehicleComboBox.SelectedItem is Vehicle selectedVehicle)
            {
                _selectedVehicle = selectedVehicle;
                GenerateUin();
            }
        }

        private void GenerateUin()
        {
            try
            {
                if (_selectedDriver == null)
                    return;

                // КОРОТКИЙ УИН (до 25 символов)
                string datePart = DateTime.Now.ToString("yyMMddHHmm");
                string driverPart = _selectedDriver.Id.ToString("D3");

                string vehiclePart = "000";
                if (_selectedVehicle != null)
                {
                    string vehicleNumber = _selectedVehicle.ГосударственныйНомер ?? "";
                    if (!string.IsNullOrEmpty(vehicleNumber) && vehicleNumber.Length >= 3)
                    {
                        vehiclePart = vehicleNumber.Substring(vehicleNumber.Length - 3);
                    }
                    else
                    {
                        vehiclePart = _selectedVehicle.Id.ToString("D3");
                    }
                }

                string randomPart = new Random().Next(100, 999).ToString();
                string uin = $"{datePart}-{driverPart}-{vehiclePart}-{randomPart}";
                UinTextBox.Text = uin;
            }
            catch (Exception ex)
            {
                string fallbackUin = $"SH-{DateTime.Now:yyMMdd}-{new Random().Next(1000, 9999)}";
                UinTextBox.Text = fallbackUin;
            }
        }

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

       

        private void ArticleComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ArticleComboBox.SelectedItem is Article selectedArticle)
            {
                MinFineAmountText.Text = $"{selectedArticle.МинимальнаяСуммаШтрафа:N2} руб.";

                // НЕ заполняем автоматически - только показываем подсказку
                if (string.IsNullOrWhiteSpace(ActualFineAmountTextBox.Text))
                {
                    ActualFineAmountTextBox.Text = "";
                    ActualFineAmountTextBox.ToolTip = $"Введите сумму (не менее {selectedArticle.МинимальнаяСуммаШтрафа:N2} руб.)";
                }
            }
        }

        private void ActualFineAmountTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (ArticleComboBox.SelectedItem is Article selectedArticle)
            {
                if (TryParseAmount(ActualFineAmountTextBox.Text, out decimal amount))
                {
                    if (amount < selectedArticle.МинимальнаяСуммаШтрафа)
                    {
                        ActualFineAmountTextBox.Foreground = System.Windows.Media.Brushes.Red;
                        ActualFineAmountTextBox.ToolTip = $"Сумма не может быть меньше {selectedArticle.МинимальнаяСуммаШтрафа:N2} руб.";
                    }
                    else
                    {
                        ActualFineAmountTextBox.Foreground = System.Windows.Media.Brushes.Black;
                        ActualFineAmountTextBox.ToolTip = null;
                    }
                }
            }
        }

        private void IssueFineButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!ValidateInput()) return;

                DateTime? selectedDateTime = ViolationDatePicker.SelectedDate;
                DateOnly violationDate = selectedDateTime.HasValue ?
                    DateOnly.FromDateTime(selectedDateTime.Value) :
                    DateOnly.FromDateTime(DateTime.Now);

                // Парсим сумму - ФИКСИРОВАНО!
                if (!TryParseAmount(ActualFineAmountTextBox.Text, out decimal суммаШтрафа))
                {
                    MessageBox.Show("Введите корректную сумму штрафа", "Ошибка",
                                  MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // ОТЛАДОЧНАЯ ИНФОРМАЦИЯ
                Console.WriteLine($"Создаем штраф: сумма={суммаШтрафа}, УИН={UinTextBox.Text.Trim()}");

                var newFine = new Fine
                {
                    Уин = UinTextBox.Text.Trim(),
                    IdВодителя = (int)DriverComboBox.SelectedValue,
                    IdТранспортногоСредства = (int)VehicleComboBox.SelectedValue,
                    IdСотрудника = (int)OfficerComboBox.SelectedValue,
                    IdСтатьи = (int)ArticleComboBox.SelectedValue,
                    СуммаШтрафа = суммаШтрафа,
                    ДатаНарушения = violationDate,
                    СтатусОплаты = "Не оплачен"
                };

                _context.Fines.Add(newFine);
                _context.SaveChanges();

                // ПРОВЕРЯЕМ, ЧТО СОХРАНИЛОСЬ
                var savedFine = _context.Fines
                    .Include(f => f.IdСтатьиNavigation)
                    .FirstOrDefault(f => f.Уин == newFine.Уин);

                if (savedFine != null)
                {
                    Console.WriteLine($"Сохранено в БД: сумма={savedFine.СуммаШтрафа}, статья={savedFine.IdСтатьиNavigation?.НомерСтатьи}");
                }

                MessageBox.Show($"Штраф успешно выписан!\nУИН: {UinTextBox.Text}\nСумма: {суммаШтрафа:N2} руб.", "Успех",
                                MessageBoxButton.OK, MessageBoxImage.Information);
                ClearForm();
            }
            catch (DbUpdateException dbEx)
            {
                string errorDetails = dbEx.InnerException?.Message ?? dbEx.Message;
                MessageBox.Show($"Ошибка БД: {errorDetails}", "Ошибка",
                                MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при выдаче штрафа: {ex.Message}", "Ошибка",
                                MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private bool ValidateInput()
        {
            if (!UserManager.IsPoliceOfficer)
            {
                MessageBox.Show("Доступ запрещен. Только сотрудники ГИБДД могут выписывать штрафы.",
                    "Ошибка доступа", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (DriverComboBox.SelectedItem == null)
            {
                MessageBox.Show("Выберите водителя", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (VehicleComboBox.SelectedItem == null)
            {
                MessageBox.Show("Выберите транспортное средство", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (ArticleComboBox.SelectedItem == null)
            {
                MessageBox.Show("Выберите статью КоАП", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (OfficerComboBox.SelectedItem == null)
            {
                MessageBox.Show("Выберите сотрудника ГИБДД", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(UinTextBox.Text))
            {
                MessageBox.Show("Введите УИН", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            var existingUin = _context.Fines.Any(f => f.Уин == UinTextBox.Text.Trim());
            if (existingUin)
            {
                MessageBox.Show("УИН уже существует в системе", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            // ⭐ ФИКСИРОВАННЫЙ ПАРСИНГ
            if (!TryParseAmount(ActualFineAmountTextBox.Text, out decimal amount))
            {
                MessageBox.Show("Введите корректную сумму штрафа (например: 20000,00 или 20000.00)", "Ошибка",
                               MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (amount <= 0)
            {
                MessageBox.Show("Сумма штрафа должна быть больше 0", "Ошибка",
                               MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (ArticleComboBox.SelectedItem is Article selectedArticle)
            {
                if (amount < selectedArticle.МинимальнаяСуммаШтрафа)
                {
                    MessageBox.Show($"Сумма штрафа не может быть меньше минимальной ({selectedArticle.МинимальнаяСуммаШтрафа:N2} руб.)",
                                  "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return false;
                }
            }

            if (ViolationDatePicker.SelectedDate == null)
            {
                MessageBox.Show("Выберите дату нарушения", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (ViolationDatePicker.SelectedDate > DateTime.Now)
            {
                MessageBox.Show("Дата нарушения не может быть в будущем", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (_selectedDriver != null && _selectedVehicle != null)
            {
                if (_selectedVehicle.IdВладельца != _selectedDriver.Id)
                {
                    var result = MessageBox.Show(
                        $"Выбранное транспортное средство ({_selectedVehicle.ГосударственныйНомер}) " +
                        $"не принадлежит водителю {_selectedDriver.Фио}.\n" +
                        $"Владелец ТС: {_selectedVehicle.IdВладельцаNavigation?.Фио ?? "Неизвестно"}\n\n" +
                        "Все равно выписать штраф?",
                        "Внимание",
                        MessageBoxButton.YesNo,
                        MessageBoxImage.Warning);

                    return result == MessageBoxResult.Yes;
                }
            }

            return true;
        }

        private bool TryParseAmount(string text, out decimal amount)
        {
            amount = 0;

            if (string.IsNullOrWhiteSpace(text))
                return false;

            // Убираем ВСЕ пробелы
            text = text.Replace(" ", "");

            // Убираем валюту
            text = text.Replace("руб.", "")
                       .Replace("руб", "")
                       .Replace("р.", "")
                       .Replace("р", "")
                       .Replace("RUB", "")
                       .Replace("RUR", "")
                       .Trim();

            // ⭐ ФИКС: Сначала пробуем с русской культурой (запятая - десятичный разделитель)
            var russianCulture = new CultureInfo("ru-RU");
            russianCulture.NumberFormat.NumberDecimalSeparator = ",";
            russianCulture.NumberFormat.NumberGroupSeparator = " ";

            if (decimal.TryParse(text, NumberStyles.Any, russianCulture, out amount))
            {
                return true;
            }

            // Пробуем с инвариантной культурой (точка - десятичный разделитель)
            var invariantCulture = CultureInfo.InvariantCulture;

            if (decimal.TryParse(text, NumberStyles.Any, invariantCulture, out amount))
            {
                return true;
            }

            // Пробуем заменить запятую на точку
            text = text.Replace(",", ".");
            if (decimal.TryParse(text, NumberStyles.Any, invariantCulture, out amount))
            {
                return true;
            }

            return false;
        }

        private void ClearForm()
        {
            _selectedDriver = null;
            _selectedVehicle = null;

            DriverComboBox.SelectedIndex = -1;
            VehicleComboBox.SelectedIndex = -1;
            ArticleComboBox.SelectedIndex = -1;
            OfficerComboBox.SelectedIndex = -1;
            UinTextBox.Text = "";
            MinFineAmountText.Text = "";
            ActualFineAmountTextBox.Text = "";
            ViolationDatePicker.SelectedDate = DateTime.Now;

            // Восстанавливаем полный список автомобилей
            var vehicles = _context.Vehicles
                .Include(v => v.IdВладельцаNavigation)
                .ToList();
            VehicleComboBox.ItemsSource = vehicles;
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.Navigate(new VehiclesPage());
        }
    }
}