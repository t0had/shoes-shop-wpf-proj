using System;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;

namespace ShoesShop
{
    /// <summary>
    /// Логика взаимодействия для LoginPage.xaml
    /// </summary>
    public partial class LoginPage : Page
    {
        public LoginPage()
        {
            InitializeComponent();
        }

        private void Button_Login_Click(object sender, RoutedEventArgs e)
        {
            string login = TextBox_Login.Text.Trim();
            string password = PasswordBox_Password.Password.Trim();

            StringBuilder errors = new StringBuilder();

            if (string.IsNullOrWhiteSpace(login))
            {
                errors.AppendLine("Логин не может быть пустым!");
            }
            if (string.IsNullOrWhiteSpace(password))
            {
                errors.AppendLine("Пароль не может быть пустым!");
            }

            if (errors.Length > 0)
            {
                MessageBox.Show(errors.ToString(), "Ошибка валидации", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var user = ShoesShopDBEntities.GetInstance().ShopUser
                .FirstOrDefault(entry => entry.UserLogin == login && entry.UserPassword == password);

            if (user != null)
            {
                NavigationService.Navigate(new ProductsPage(user));

                if (Application.Current.MainWindow is MainWindow mainWindow)
                {
                    mainWindow.TextBlock_FIO.Text = user.UserFIO;
                }
            }
            else
            {
                MessageBox.Show("Введен неверный логин или пароль!", "Ошибка доступа", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new ProductsPage());
        }
    }
}
