using Gai.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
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
    /// Логика взаимодействия для FinesPage.xaml
    /// </summary>
    public partial class FinesPage : Page
    {
        private ShtrafContext _context;
        private string _pendingSearchText = "";
        private string _pendingStatusFilter = "Все";

        public FinesPage(string searchText = "", string statusFilter = "Все штрафы")
        {
            InitializeComponent();
            _pendingSearchText = searchText?.ToLower() ?? "";
            _pendingStatusFilter = statusFilter;
            Loaded += FinesPage_Loaded;
        }

        // Методы навигации
        private void GoToMainPage_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.Navigate(new Glavn());
        }

        private void GoToDriversPage_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.Navigate(new DriversPage());
        }

        private void GoToVehiclesPage_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.Navigate(new VehiclesPage());
        }

        private void GoToStatisticsPage_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.Navigate(new StatisticsPage());
        }

        public void SetFilters(string searchText, string statusFilter)
        {
            // Сохраняем фильтры во временные переменные
            _pendingSearchText = searchText;
            _pendingStatusFilter = statusFilter;

            // Если страница уже загружена, сразу применяем фильтры
            if (IsLoaded && FinesDataGrid != null)
            {
                ApplyPendingFilters();
            }
        }

        private void ApplyPendingFilters()
        {
            if (SearchTextBox != null)
                SearchTextBox.Text = _pendingSearchText;

            if (StatusFilter != null)
            {
                // Ищем соответствующий элемент в ComboBox
                foreach (ComboBoxItem item in StatusFilter.Items)
                {
                    if (item.Content.ToString() == _pendingStatusFilter)
                    {
                        StatusFilter.SelectedItem = item;
                        break;
                    }
                }

                // Если не нашли, устанавливаем первый элемент
                if (StatusFilter.SelectedItem == null && StatusFilter.Items.Count > 0)
                    StatusFilter.SelectedIndex = 0;
            }
        }

        private void FinesPage_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                _context = new ShtrafContext();
                LoadFines();
                ApplyPendingFilters(); // Применяем сохраненные фильтры
                ApplyFilters();
                UpdateStatistics();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка",
                                MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadFines()
        {
            if (_context == null) return;

            var fines = _context.Fines
                .Include(f => f.IdВодителяNavigation)
                .Include(f => f.IdТранспортногоСредстваNavigation)
                .Include(f => f.IdСтатьиNavigation)
                .Include(f => f.IdСотрудникаNavigation)
                .Include(f => f.Payments)
                .ToList();

            FinesDataGrid.ItemsSource = fines;
        }

        private void ApplyFilters()
        {
            // Ключевая проверка: убеждаемся, что FinesDataGrid не null
            if (FinesDataGrid == null || FinesDataGrid.ItemsSource == null)
                return;

            var collectionView = System.Windows.Data.CollectionViewSource.GetDefaultView(FinesDataGrid.ItemsSource);
            if (collectionView != null)
            {
                collectionView.Filter = item =>
                {
                    if (item is not Fine fine) return false;

                    // Фильтр по поиску
                    var searchText = SearchTextBox?.Text?.ToLower() ?? "";
                    if (!string.IsNullOrEmpty(searchText))
                    {
                        var matchesUin = fine.Уин?.ToLower().Contains(searchText) ?? false;
                        var matchesDriver = fine.IdВодителяNavigation?.Фио?.ToLower().Contains(searchText) ?? false;
                        var matchesVehicle = fine.IdТранспортногоСредстваNavigation?.ГосударственныйНомер?.ToLower().Contains(searchText) ?? false;

                        if (!matchesUin && !matchesDriver && !matchesVehicle)
                            return false;
                    }

                    // Фильтр по статусу
                    if (StatusFilter?.SelectedItem is ComboBoxItem selectedStatus)
                    {
                        var statusText = selectedStatus.Content.ToString();
                        if (statusText != "Все")
                        {
                            var expectedStatus = statusText.ToLower();
                            var actualStatus = fine.СтатусОплаты?.ToLower() ?? "";

                            if (actualStatus != expectedStatus)
                                return false;
                        }
                    }

                    return true;
                };

                collectionView.Refresh();
                UpdateStatistics();
            }
        }

        private void UpdateStatistics()
        {
            if (_context == null) return;

            var fines = _context.Fines.ToList();
            var totalFines = fines.Count;
            var paidFines = fines.Count(f => f.СтатусОплаты?.ToLower() == "оплачен");
            var unpaidFines = totalFines - paidFines;
            var totalAmount = fines.Sum(f => f.IdСтатьиNavigation?.МинимальнаяСуммаШтрафа ?? 0);

            TotalFinesCount.Text = $"Всего штрафов: {totalFines}";
            PaidFinesCount.Text = $"Оплачено: {paidFines}";
            UnpaidFinesCount.Text = $"Не оплачено: {unpaidFines}";
            TotalAmount.Text = $"Общая сумма: {totalAmount:C}";
        }

        private void FinesDataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (FinesDataGrid.SelectedItem is Fine selectedFine)
            {
                SelectedFineInfo.Text =
                    $"УИН: {selectedFine.Уин}\n" +
                    $"Водитель: {selectedFine.IdВодителяNavigation?.Фио ?? "Неизвестно"}\n" +
                    $"ТС: {selectedFine.IdТранспортногоСредстваNavigation?.ГосударственныйНомер ?? "Неизвестно"}\n" +
                    $"Статья: {selectedFine.IdСтатьиNavigation?.НомерСтатьи ?? "Неизвестно"}\n" +
                    $"Сумма: {selectedFine.IdСтатьиNavigation?.МинимальнаяСуммаШтрафа:C}\n" +
                    $"Сотрудник: {selectedFine.IdСотрудникаNavigation?.Фио ?? "Неизвестно"}\n" +
                    $"Дата нарушения: {selectedFine.ДатаНарушения:dd.MM.yyyy}";

                PaymentsListView.ItemsSource = selectedFine.Payments?.ToList() ?? new System.Collections.Generic.List<Payment>();
            }
            else
            {
                SelectedFineInfo.Text = "Выберите штраф для просмотра деталей";
                PaymentsListView.ItemsSource = null;
            }
        }

        private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void StatusFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void ResetFilters_Click(object sender, RoutedEventArgs e)
        {
            SearchTextBox.Text = "";
            StatusFilter.SelectedIndex = 0;
            ApplyFilters();
        }
    }
}