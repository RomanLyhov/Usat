using Gai.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace Gai.Pages
{
    public partial class VehiclesPage : Page
    {
        private ShtrafContext _context;

        public VehiclesPage()
        {
            InitializeComponent();
            Loaded += VehiclesPage_Loaded;
        }

        private void VehiclesPage_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                _context = new ShtrafContext();
                LoadVehicles();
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

            
            // Кнопка "Добавить ТС"
            if (AddVehicleButton != null)
                AddVehicleButton.Visibility = isPoliceOfficer ? Visibility.Visible : Visibility.Collapsed;
        }

        private void LoadVehicles()
        {
            if (_context == null) return;

            var vehicles = _context.Vehicles
                .Include(v => v.IdВладельцаNavigation)
                .Include(v => v.Fines)
                .OrderBy(v => v.ГосударственныйНомер)
                .ToList();

            VehiclesDataGrid.ItemsSource = vehicles;
        }

        private void SearchVehicleTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (VehiclesDataGrid.ItemsSource == null) return;

            var collectionView = System.Windows.Data.CollectionViewSource.GetDefaultView(VehiclesDataGrid.ItemsSource);
            if (collectionView != null)
            {
                collectionView.Filter = item =>
                {
                    if (item is not Vehicle vehicle) return false;
                    var searchText = SearchVehicleTextBox?.Text?.ToLower() ?? "";
                    if (string.IsNullOrEmpty(searchText)) return true;

                    var matchesNumber = vehicle.ГосударственныйНомер?.ToLower().Contains(searchText) ?? false;
                    var matchesVin = vehicle.Vin?.ToLower().Contains(searchText) ?? false;
                    var matchesOwner = vehicle.IdВладельцаNavigation?.Фио?.ToLower().Contains(searchText) ?? false;
                    return matchesNumber || matchesVin || matchesOwner;
                };
                collectionView.Refresh();
            }
        }

        // Обработчик кнопки добавления ТС
        private void AddVehicleButton_Click(object sender, RoutedEventArgs e)
        {
            if (!UserManager.IsPoliceOfficer)
            {
                MessageBox.Show("Доступ запрещен. Только сотрудники ГИБДД могут добавлять транспортные средства.",
                    "Ошибка доступа", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                // Проверяем, есть ли водители в системе
                var driversCount = _context.Drivers.Count();
                if (driversCount == 0)
                {
                    MessageBox.Show("В системе нет зарегистрированных водителей.\nСначала добавьте водителя.",
                                    "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                NavigationService?.Navigate(new AddVehiclePage());
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при переходе на страницу добавления: {ex.Message}",
                                "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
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
    }
}