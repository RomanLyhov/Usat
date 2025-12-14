using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Gai.Pages
{
    /// <summary>
    /// Логика взаимодействия для Login.xaml
    /// </summary>
    public partial class Login : Page
    {
        private const string OFFICER_PASSWORD = "123456";
        public Login()
        {
            InitializeComponent();
        }

        private void OfficerPasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(OfficerPasswordBox.Password))
            {
                OfficerLoginButton.IsEnabled = false;
            }
            else
            {
                OfficerLoginButton.IsEnabled = true;
            }
            PasswordError.Visibility = Visibility.Collapsed;
        }

        private void OfficerLoginButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(OfficerPasswordBox.Password))
            {
                ShowPasswordError("Введите пароль");
                return;
            }

            if (OfficerPasswordBox.Password == OFFICER_PASSWORD)
            {
                // Сохраняем режим офицера
                AppState.IsOfficerMode = true;

                // Переходим на главную страницу через MainWindow
                if (Window.GetWindow(this) is MainWindow mainWindow)
                {
                    mainWindow.NavigateToGlavn();
                }
                else
                {
                    // Если не получилось, используем NavigationService
                    NavigationService?.Navigate(new Glavn());
                }
            }
            else
            {
                ShowPasswordError("Неверный пароль");
                OfficerPasswordBox.Password = "";
                OfficerPasswordBox.Focus();
            }
        }

        private void UserLoginButton_Click(object sender, RoutedEventArgs e)
        {
            // Режим пользователя
            AppState.IsOfficerMode = false;

            // Переходим на главную страницу через MainWindow
            if (Window.GetWindow(this) is MainWindow mainWindow)
            {
                mainWindow.NavigateToGlavn();
            }
            else
            {
                // Если не получилось, используем NavigationService
                NavigationService?.Navigate(new Glavn());
            }
        }

        private void ShowPasswordError(string message)
        {
            PasswordError.Text = message;
            PasswordError.Visibility = Visibility.Visible;

            var animation = new ColorAnimation(
                Colors.Red,
                Colors.Transparent,
                new Duration(TimeSpan.FromSeconds(1.5)));
            PasswordError.BeginAnimation(TextBlock.ForegroundProperty, animation);
        }
    }
}
