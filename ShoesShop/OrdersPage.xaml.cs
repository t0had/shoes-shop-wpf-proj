using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Navigation;

namespace ShoesShop
{
    public partial class OrdersPage : Page
    {
        private ShopUser user;

        public OrdersPage(ShopUser user)
        {
            InitializeComponent();
            this.user = user;

            if (user.UserRole.Name == "Администратор")
            {
                Grid_Add_Delete.Visibility = Visibility.Visible;
            }
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            ListBox_Data.ItemsSource = ShoesShopDBEntities.GetInstance().ShopOrder.ToList();
        }

        private void ListBoxItem_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (user.UserRole.Name == "Администратор")
            {
                if (sender is ListBoxItem item && item.DataContext is ShopOrder selectedOrder)
                {
                    NavigationService.Navigate(new EditOrderPage(selectedOrder));
                }
            }
        }

        private void Button_Add_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new EditOrderPage());
        }

        private void Button_Delete_Click(object sender, RoutedEventArgs e)
        {
            var selectedOrders = ListBox_Data.SelectedItems.Cast<ShopOrder>().ToList();

            if (selectedOrders.Count == 0)
            {
                MessageBox.Show("Выберите элементы для удаления", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (MessageBox.Show($"Вы уверены, что хотите удалить {selectedOrders.Count} записей?", "Удаление", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                try
                {
                    var db = ShoesShopDBEntities.GetInstance();

                    foreach (var order in selectedOrders)
                    {
                        if (order.ShopOrderDetailList != null && order.ShopOrderDetailList.Any())
                        {
                            db.ShopOrderDetail.RemoveRange(order.ShopOrderDetailList);
                        }
                    }

                    db.ShopOrder.RemoveRange(selectedOrders);
                    db.SaveChanges();

                    ListBox_Data.ItemsSource = db.ShopOrder.ToList();
                    MessageBox.Show("Данные удалены!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception)
                {
                    MessageBox.Show("Произошла ошибка при работе с базой данных.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
    }
}
