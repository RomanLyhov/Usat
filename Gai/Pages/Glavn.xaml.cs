using Gai.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace Gai.Pages
{
    public partial class Glavn : Page
    {
        private ShtrafContext _context;
        private System.Windows.Data.CollectionViewSource _finesViewSource;

        public Glavn()
        {
            InitializeComponent();
            Loaded += OnPageLoaded;
        }

        private void OnPageLoaded(object sender, RoutedEventArgs e)
        {
            try
            {
                _context = new ShtrafContext();
                LoadFines();
                UpdateStatistics();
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

            // Кнопка "Выдать штраф" только для сотрудников ГИБДД
            if (IssueFineButton != null)
                IssueFineButton.Visibility = isPoliceOfficer ? Visibility.Visible : Visibility.Collapsed;

            // Кнопка "Оплатить штраф" только для пользователей (не сотрудников ГИБДД)
            if (PayFineButton != null)
                PayFineButton.Visibility = !isPoliceOfficer ? Visibility.Visible : Visibility.Collapsed;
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

            // Создаем CollectionViewSource для фильтрации
            _finesViewSource = new System.Windows.Data.CollectionViewSource();
            _finesViewSource.Source = fines;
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

                    // Фильтр по поиску
                    var searchText = SearchTextBox?.Text?.ToLower() ?? "";
                    if (!string.IsNullOrEmpty(searchText))
                    {
                        var matchesUin = fine.Уин?.ToLower().Contains(searchText) ?? false;
                        var matchesDriver = fine.IdВодителяNavigation?.Фио?.ToLower().Contains(searchText) ?? false;
                        var matchesVehicle = fine.IdТранспортногоСредстваNavigation?.ГосударственныйНомер?.ToLower().Contains(searchText) ?? false;
                        if (!matchesUin && !matchesDriver && !matchesVehicle) return false;
                    }

                    // Фильтр по статусу
                    if (StatusComboBox?.SelectedItem is ComboBoxItem selectedStatus)
                    {
                        var statusText = selectedStatus.Content.ToString();
                        if (statusText != "Все штрафы")
                        {
                            var expectedStatus = statusText.ToLower();
                            var actualStatus = fine.СтатусОплаты?.ToLower() ?? "";
                            if (actualStatus != expectedStatus) return false;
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
            if (_context == null || FinesDataGrid.ItemsSource == null) return;

            // Получаем текущий CollectionView
            var collectionView = System.Windows.Data.CollectionViewSource.GetDefaultView(FinesDataGrid.ItemsSource);

            if (collectionView != null)
            {
                // Получаем отфильтрованные данные
                var filteredFines = collectionView.Cast<Fine>().ToList();

                // Вычисляем статистику
                var totalFines = filteredFines.Count;
                var paidFines = filteredFines.Count(f => f.СтатусОплаты?.ToLower() == "оплачен");
                var unpaidFines = totalFines - paidFines;

                // ИСПРАВЛЕНО: Используем СуммаШтрафа вместо МинимальнаяСуммаШтрафа
                var totalAmount = filteredFines.Sum(f => f.СуммаШтрафа);

                // Обновляем UI
                TotalFinesCount.Text = $"Всего штрафов: {totalFines}";
                PaidFinesCount.Text = $"Оплачено: {paidFines}";
                UnpaidFinesCount.Text = $"Не оплачено: {unpaidFines}";
                TotalAmount.Text = $"Общая сумма: {totalAmount:N2} руб.";
            }
            else
            {
                // Если нет данных, показываем нули
                TotalFinesCount.Text = "Всего штрафов: 0";
                PaidFinesCount.Text = "Оплачено: 0";
                UnpaidFinesCount.Text = "Не оплачено: 0";
                TotalAmount.Text = "Общая сумма: 0 руб.";
            }
        }

        private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void StatusComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void ResetFilters_Click(object sender, RoutedEventArgs e)
        {
            SearchTextBox.Text = "";
            StatusComboBox.SelectedIndex = 0;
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

        private void ShowDrivers_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.Navigate(new DriversPage());
        }

        private void ShowVehicles_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.Navigate(new VehiclesPage());
        }

        private void GoToPaymentPage_Click(object sender, RoutedEventArgs e)
        {
            // Переход на страницу оплаты штрафов
            NavigationService?.Navigate(new PaymentPage());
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

        // Обработчик закрытия страницы для освобождения ресурсов
        private void Page_Unloaded(object sender, RoutedEventArgs e)
        {
            _context?.Dispose();
        }
    }
}