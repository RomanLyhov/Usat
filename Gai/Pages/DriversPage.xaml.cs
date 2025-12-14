using Gai.Models;
using Gai.Service;
using Gai.ViewModels;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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
    /// Логика взаимодействия для DriversPage.xaml
    /// </summary>
    public partial class DriversPage : Page
    {
        private DataService _dataService;
        private ObservableCollection<DriverViewModel> _drivers;

        public DriversPage()
        {
            InitializeComponent();
            Loaded += DriversPage_Loaded;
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

        private void GoToVehiclesPage_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.Navigate(new VehiclesPage());
        }

        private void GoToStatisticsPage_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.Navigate(new StatisticsPage());
        }

        private async void DriversPage_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                _dataService = new DataService();
                await LoadDriversAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async Task LoadDriversAsync()
        {
            var drivers = await _dataService.GetDriversAsync();
            _drivers = new ObservableCollection<DriverViewModel>(
                drivers.Select(d => new DriverViewModel(d)));

            DriversDataGrid.ItemsSource = _drivers;
        }

        private async void SearchDriverTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (string.IsNullOrEmpty(SearchDriverTextBox.Text))
            {
                await LoadDriversAsync();
                return;
            }

            try
            {
                var searchText = SearchDriverTextBox.Text;
                var drivers = await _dataService.SearchDriversAsync(searchText);
                _drivers = new ObservableCollection<DriverViewModel>(
                    drivers.Select(d => new DriverViewModel(d)));

                DriversDataGrid.ItemsSource = _drivers;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при поиске: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void AddDriverButton_Click(object sender, RoutedEventArgs e)
        {
            // Открываем страницу добавления водителя
            NavigationService?.Navigate(new AddDriverPage());
        }

        private async void DeleteDriverButton_Click(object sender, RoutedEventArgs e)
        {
            if (DriversDataGrid.SelectedItem is DriverViewModel selectedDriver)
            {
                var result = MessageBox.Show(
                    $"Удалить водителя {selectedDriver.Фио}?\nЭто действие нельзя отменить!",
                    "Подтверждение удаления",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Warning);

                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        await _dataService.DeleteDriverAsync(selectedDriver.Id);
                        await LoadDriversAsync();
                        MessageBox.Show("Водитель успешно удален!", "Успех",
                            MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка при удалении: {ex.Message}", "Ошибка",
                            MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Выберите водителя для удаления!", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void EditDriverButton_Click(object sender, RoutedEventArgs e)
        {
            if (DriversDataGrid.SelectedItem is DriverViewModel selectedDriver)
            {
                // Открываем страницу редактирования водителя
                // Сначала создайте EditDriverPage
                // var editPage = new EditDriverPage(selectedDriver.GetDriver());
                // NavigationService?.Navigate(editPage);

                MessageBox.Show("Функция редактирования будет реализована позже", "Информация",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else
            {
                MessageBox.Show("Выберите водителя для редактирования!", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void DriversDataGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (DriversDataGrid.SelectedItem is DriverViewModel selectedDriver)
            {
                // Открываем детальную информацию о водителе
                // Сначала создайте DriverDetailPage
                // var detailPage = new DriverDetailPage(selectedDriver.GetDriver());
                // NavigationService?.Navigate(detailPage);

                MessageBox.Show("Детальная информация будет реализована позже", "Информация",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void DriversDataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            // Обновляем состояние кнопок в зависимости от выбора
            bool isSelected = DriversDataGrid.SelectedItem != null;
            EditDriverButton.IsEnabled = isSelected;
            DeleteDriverButton.IsEnabled = isSelected;
        }

        private async void RefreshButton_Click(object sender, RoutedEventArgs e)
        {
            await LoadDriversAsync();
        }

        // Конвертер для суммы штрафов
        public class FinesSumConverter : System.Windows.Data.IValueConverter
        {
            public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
            {
                if (value is System.Collections.Generic.List<Fine> fines)
                {
                    decimal sum = 0;
                    foreach (var fine in fines)
                    {
                        if (fine.IdСтатьиNavigation?.МинимальнаяСуммаШтрафа != null)
                            sum += fine.IdСтатьиNavigation.МинимальнаяСуммаШтрафа;
                    }
                    return sum.ToString("C", culture); // Формат валюты
                }
                return "0 ₽";
            }

            public object ConvertBack(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
            {
                throw new NotImplementedException();
            }
        }
    }
}