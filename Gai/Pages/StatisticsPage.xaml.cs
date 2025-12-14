using Gai.Models;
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
    /// Логика взаимодействия для StatisticsPage.xaml
    /// </summary>
    public partial class StatisticsPage : Page
    {
        private ShtrafContext _context;

        public StatisticsPage()
        {
            InitializeComponent();
            Loaded += StatisticsPage_Loaded;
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

        private void StatisticsPage_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                _context = new ShtrafContext();
                LoadStatistics();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка",
                                MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadStatistics()
        {
            var fines = _context.Fines.ToList();

            // Общая статистика
            var totalFines = fines.Count;
            var totalAmount = fines.Sum(f => f.IdСтатьиNavigation?.МинимальнаяСуммаШтрафа ?? 0);

            TotalStatistics.Text =
                $"Всего штрафов: {totalFines}\n" +
                $"Общая сумма: {totalAmount:C}\n" +
                $"Средний штраф: {(totalFines > 0 ? totalAmount / totalFines : 0):C}";

            // Статистика по статусам
            var paidFines = fines.Count(f => f.СтатусОплаты?.ToLower() == "оплачен");
            var unpaidFines = totalFines - paidFines;
            var paidAmount = fines.Where(f => f.СтатусОплаты?.ToLower() == "оплачен")
                                 .Sum(f => f.IdСтатьиNavigation?.МинимальнаяСуммаШтрафа ?? 0);
            var unpaidAmount = totalAmount - paidAmount;

            StatusStatistics.Text =
                $"Оплачено: {paidFines} ({paidAmount:C})\n" +
                $"Не оплачено: {unpaidFines} ({unpaidAmount:C})\n" +
                $"Процент оплаты: {(totalAmount > 0 ? (paidAmount / totalAmount * 100) : 0):F1}%";

            // Топ водителей
            var topDrivers = fines
                .GroupBy(f => f.IdВодителяNavigation)
                .Select(g => new
                {
                    Водитель = g.Key,
                    Фио = g.Key?.Фио ?? "Неизвестно",
                    Count = g.Count(),
                    TotalAmount = g.Sum(f => f.IdСтатьиNavigation?.МинимальнаяСуммаШтрафа ?? 0)
                })
                .OrderByDescending(x => x.Count)
                .Take(5)
                .ToList();

            TopDriversList.ItemsSource = topDrivers;

            // Топ статей
            var topArticles = fines
                .GroupBy(f => f.IdСтатьиNavigation)
                .Select(g => new
                {
                    Статья = g.Key,
                    НомерСтатьи = g.Key?.НомерСтатьи ?? "Неизвестно",
                    Count = g.Count(),
                    TotalAmount = g.Sum(f => f.IdСтатьиNavigation?.МинимальнаяСуммаШтрафа ?? 0)
                })
                .OrderByDescending(x => x.Count)
                .Take(5)
                .ToList();

            TopArticlesList.ItemsSource = topArticles;
        }
    }
}