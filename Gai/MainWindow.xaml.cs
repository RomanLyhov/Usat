using System.Windows;
using System.Windows.Controls;
using Gai.Pages;

namespace Gai
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            MainFrame.Navigate(new Login());
        }

        public void NavigateToGlavn()
        {
            // Обновляем заголовок окна используя UserManager
            if (UserManager.IsPoliceOfficer)
            {
                Title = "Система учета штрафов ГИБДД (Администратор)";
            }
            else
            {
                Title = "Система учета штрафов ГИБДД (Просмотр)";
            }

            MainFrame.Navigate(new Glavn());
        }

        // Можно добавить метод для обновления заголовка при переходе между страницами
        public void UpdateTitle()
        {
            if (UserManager.IsPoliceOfficer)
            {
                Title = "Система учета штрафов ГИБДД (Администратор)";
            }
            else
            {
                Title = "Система учета штрафов ГИБДД (Просмотр)";
            }
        }
    }
}