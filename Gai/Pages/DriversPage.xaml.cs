using Gai.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace Gai.Pages
{
    public partial class DriversPage : Page
    {
        private ShtrafContext _context;

        public DriversPage()
        {
            InitializeComponent();
            Loaded += DriversPage_Loaded;
        }

        private void DriversPage_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                _context = new ShtrafContext();
                LoadDrivers();
                UpdateButtonsVisibility();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка",
                                MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void UpdateButtonsVisibility()
        {
            bool isPoliceOfficer = UserManager.IsPoliceOfficer;
            if (IssueFineButton != null)
                IssueFineButton.Visibility = isPoliceOfficer ? Visibility.Visible : Visibility.Collapsed;
            if (AddDriverButton != null)
                AddDriverButton.Visibility = isPoliceOfficer ? Visibility.Visible : Visibility.Collapsed;
            if (EditDriverButton != null)
                EditDriverButton.Visibility = isPoliceOfficer ? Visibility.Visible : Visibility.Collapsed;
            if (DeleteDriverButton != null)
                DeleteDriverButton.Visibility = isPoliceOfficer ? Visibility.Visible : Visibility.Collapsed;
        }

        private void LoadDrivers()
        {
            if (_context == null) return;

            // ⭐ ИСПРАВЛЕНО: Правильно подгружаем связанные данные
            var drivers = _context.Drivers
                .Include(d => d.Vehicles)
                .Include(d => d.Fines)  // Важно: загружаем штрафы
                .ThenInclude(f => f.IdСтатьиNavigation)  // Загружаем статьи для штрафов
                .OrderBy(d => d.Фио)
                .ToList();

            DriversDataGrid.ItemsSource = drivers;
        }

        private void SearchDriverTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (DriversDataGrid.ItemsSource == null) return;

            var collectionView = System.Windows.Data.CollectionViewSource.GetDefaultView(DriversDataGrid.ItemsSource);
            if (collectionView != null)
            {
                collectionView.Filter = item =>
                {
                    if (item is not Driver driver) return false;
                    var searchText = SearchDriverTextBox?.Text?.ToLower() ?? "";
                    if (string.IsNullOrEmpty(searchText)) return true;

                    var matchesName = driver.Фио?.ToLower().Contains(searchText) ?? false;
                    var matchesLicense = driver.НомерВодительскогоУдостоверения?.ToLower().Contains(searchText) ?? false;
                    var matchesPhone = driver.Телефон?.ToLower().Contains(searchText) ?? false;
                    var matchesAddress = driver.Адрес?.ToLower().Contains(searchText) ?? false;

                    return matchesName || matchesLicense || matchesPhone || matchesAddress;
                };
                collectionView.Refresh();
            }
        }

        // Конвертер для правильного подсчета суммы штрафов
        public class FinesSumConverter : System.Windows.Data.IValueConverter
        {
            public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
            {
                if (value is System.Collections.Generic.ICollection<Fine> fines && fines.Any())
                {
                    // ⭐ ИСПРАВЛЕНО: Суммируем СуммаШтрафа, а не минимальную сумму
                    var total = fines.Sum(f => f.СуммаШтрафа);
                    return $"{total:N2} руб.";
                }
                return "0,00 руб.";
            }

            public object ConvertBack(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
            {
                throw new NotImplementedException();
            }
        }

        // Навигационные методы
        private void GoToMainPage_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.Navigate(new Glavn());
        }

        private void GoToFinesPage_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.Navigate(new FinesPage());
        }

        private void GoToVehiclesPage_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.Navigate(new VehiclesPage());
        }

       

        private void GoToIssueFinePage_Click(object sender, RoutedEventArgs e)
        {
            if (!UserManager.IsPoliceOfficer)
            {
                MessageBox.Show("Доступ запрещен. Только сотрудники ГИБДД могут выписывать штрафы.",
                    "Ошибка доступа", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            NavigationService?.Navigate(new IssueFinePage());
        }

        // Обработчики кнопок действий
        private void AddDriverButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.Navigate(new AddDriverPage());
        }
        

        private void EditDriverButton_Click(object sender, RoutedEventArgs e)
        {
            if (DriversDataGrid.SelectedItem is Driver selectedDriver)
            {
                // TODO: Реализовать редактирование водителя
                MessageBox.Show($"Редактирование водителя: {selectedDriver.Фио}", "Информация",
                                MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else
            {
                MessageBox.Show("Выберите водителя для редактирования", "Ошибка",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void DeleteDriverButton_Click(object sender, RoutedEventArgs e)
        {
            if (DriversDataGrid.SelectedItem is Driver selectedDriver)
            {
                var result = MessageBox.Show($"Вы уверены, что хотите удалить водителя:\n{selectedDriver.Фио}\n{selectedDriver.НомерВодительскогоУдостоверения}?",
                                             "Подтверждение удаления",
                                             MessageBoxButton.YesNo,
                                             MessageBoxImage.Warning);

                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        // Проверяем, есть ли связанные штрафы
                        var hasFines = _context.Fines.Any(f => f.IdВодителя == selectedDriver.Id);
                        var hasVehicles = _context.Vehicles.Any(v => v.IdВладельца == selectedDriver.Id);

                        if (hasFines || hasVehicles)
                        {
                            MessageBox.Show("Невозможно удалить водителя, так как есть связанные штрафы или транспортные средства.\nСначала удалите все связанные записи.",
                                            "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                            return;
                        }

                        _context.Drivers.Remove(selectedDriver);
                        _context.SaveChanges();

                        LoadDrivers(); // Обновляем список
                        MessageBox.Show("Водитель успешно удален", "Успех",
                                        MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка при удалении водителя: {ex.Message}", "Ошибка",
                                        MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Выберите водителя для удаления", "Ошибка",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void RefreshButton_Click(object sender, RoutedEventArgs e)
        {
            LoadDrivers();
            SearchDriverTextBox.Text = "";
            MessageBox.Show("Данные обновлены", "Информация",
                            MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void DriversDataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            // Можно добавить логику при выборе строки
        }

        private void DriversDataGrid_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (DriversDataGrid.SelectedItem is Driver selectedDriver)
            {
                // Показываем детальную информацию о водителе
                string details = $"ФИО: {selectedDriver.Фио}\n" +
                               $"Номер удостоверения: {selectedDriver.НомерВодительскогоУдостоверения}\n" +
                               $"Адрес: {selectedDriver.Адрес ?? "Не указан"}\n" +
                               $"Телефон: {selectedDriver.Телефон ?? "Не указан"}\n" +
                               $"Дата рождения: {(selectedDriver.ДатаРождения.HasValue ? selectedDriver.ДатаРождения.Value.ToString("dd.MM.yyyy") : "Не указана")}\n" +
                               $"Количество ТС: {selectedDriver.Vehicles?.Count ?? 0}\n" +
                               $"Количество штрафов: {selectedDriver.Fines?.Count ?? 0}\n" +
                               $"Общая сумма штрафов: {(selectedDriver.Fines?.Sum(f => f.СуммаШтрафа) ?? 0):N2} руб.";

                MessageBox.Show(details, $"Информация о водителе: {selectedDriver.Фио}",
                                MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }
    }
}