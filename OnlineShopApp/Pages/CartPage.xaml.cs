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
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace OnlineShopApp.Pages
{
    /// <summary>
    /// Логика взаимодействия для CartPage.xaml
    /// </summary>
    public partial class CartPage : Page
    {
        public CartPage()
        {
            InitializeComponent();
            LoadCart();
        }

        private void LoadCart()
        {
            using (var db = new OnlineShopDatabaseEntities())
            {
                var items = db.CartItem.Include("Product").ToList();
                CartDataGrid.ItemsSource = items;

                decimal total = items.Sum(i => i.Product.Price * i.Quantity);
                TotalTextBlock.Text = $"Итого: {total:N2} ₽";
            }
        }

        private void RemoveItemButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is int cartItemId)
            {
                using (var db = new OnlineShopDatabaseEntities())
                {
                    var item = db.CartItem.FirstOrDefault(c => c.Id == cartItemId);
                    if (item != null)
                    {
                        db.CartItem.Remove(item);
                        db.SaveChanges();
                    }
                }
                LoadCart();
            }
        }

        private void GoToCheckoutButton_Click(object sender, RoutedEventArgs e)
        {
            using (var db = new OnlineShopDatabaseEntities())
            {
                if (!db.CartItem.Any())
                {
                    MessageBox.Show("Корзина пуста! Добавьте товары перед оформлением.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
            }
            NavigationService?.Navigate(new CheckoutPage());
        }
    }
}
