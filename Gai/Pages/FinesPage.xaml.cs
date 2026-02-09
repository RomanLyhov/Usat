using Gai.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace Gai.Pages
{
    public partial class FinesPage : Page
    {
        private ShtrafContext _context;

        public FinesPage()
        {
            InitializeComponent();
            Loaded += FinesPage_Loaded;
        }

        private void FinesPage_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                _context = new ShtrafContext();
                LoadFines();
                UpdateStatistics(); // ⭐ Загружаем полную статистику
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
            if (FinesDataGrid == null || FinesDataGrid.ItemsSource == null) return;

            var collectionView = System.Windows.Data.CollectionViewSource.GetDefaultView(FinesDataGrid.ItemsSource);
            if (collectionView != null)
            {
                collectionView.Filter = item =>
                {
                    if (item is not Fine fine) return false;
                    var searchText = SearchTextBox?.Text?.ToLower() ?? "";
                    if (!string.IsNullOrEmpty(searchText))
                    {
                        var matchesUin = fine.Уин?.ToLower().Contains(searchText) ?? false;
                        var matchesDriver = fine.IdВодителяNavigation?.Фио?.ToLower().Contains(searchText) ?? false;
                        var matchesVehicle = fine.IdТранспортногоСредстваNavigation?.ГосударственныйНомер?.ToLower().Contains(searchText) ?? false;
                        if (!matchesUin && !matchesDriver && !matchesVehicle) return false;
                    }

                    if (StatusFilter?.SelectedItem is ComboBoxItem selectedStatus)
                    {
                        var statusText = selectedStatus.Content.ToString();
                        if (statusText != "Все")
                        {
                            var expectedStatus = statusText.ToLower();
                            var actualStatus = fine.СтатусОплаты?.ToLower() ?? "";
                            if (actualStatus != expectedStatus) return false;
                        }
                    }
                    return true;
                };
                collectionView.Refresh();
                // ⭐ НЕ вызываем UpdateStatistics() здесь!
            }
        }

        private void UpdateStatistics()
        {
            if (_context == null) return;

            // ⭐ ВСЕГДА берем ВСЕ штрафы из БД
            var allFines = _context.Fines.ToList();
            var totalFines = allFines.Count;
            var paidFines = allFines.Count(f => f.СтатусОплаты?.ToLower() == "оплачен");
            var unpaidFines = totalFines - paidFines;

            // Используем СуммаШтрафа
            var totalAmount = allFines.Sum(f => f.СуммаШтрафа);

            TotalFinesCount.Text = $"Всего штрафов: {totalFines}";
            PaidFinesCount.Text = $"Оплачено: {paidFines}";
            UnpaidFinesCount.Text = $"Не оплачено: {unpaidFines}";
            TotalAmount.Text = $"Общая сумма: {totalAmount:N2} руб.";
        }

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

        private void FinesDataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (FinesDataGrid.SelectedItem is Fine selectedFine)
            {
                SelectedFineInfo.Text = $"УИН: {selectedFine.Уин}\n" +
                    $"Водитель: {selectedFine.IdВодителяNavigation?.Фио ?? "Неизвестно"}\n" +
                    $"ТС: {selectedFine.IdТранспортногоСредстваNavigation?.ГосударственныйНомер ?? "Неизвестно"}\n" +
                    $"Статья: {selectedFine.IdСтатьиNavigation?.НомерСтатьи ?? "Неизвестно"}\n" +
                    $"Сумма: {selectedFine.СуммаШтрафа:N2} руб.\n" +
                    $"Сотрудник: {selectedFine.IdСотрудникаNavigation?.Фио ?? "Неизвестно"}\n" +
                    $"Дата нарушения: {selectedFine.ДатаНарушения:dd.MM.yyyy}";
                PaymentsListView.ItemsSource = selectedFine.Payments?.ToList();
            }
            else
            {
                SelectedFineInfo.Text = "Выберите штраф для просмотра деталей";
                PaymentsListView.ItemsSource = null;
            }
        }
    }
}