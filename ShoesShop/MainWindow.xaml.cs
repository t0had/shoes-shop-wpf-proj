using System.Windows;

namespace ShoesShop
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Button_Back_Click(object sender, RoutedEventArgs e)
        {
            if (MainFrame.NavigationService.CanGoBack)
            {
                MainFrame.NavigationService.GoBack();
            }
        }

        private void Button_GoToLogin_Click(object sender, RoutedEventArgs e)
        {
            TextBlock_FIO.Text = null;
            MainFrame.NavigationService.Navigate(new LoginPage());
        }
    }
}
