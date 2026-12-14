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
    /// Логика взаимодействия для CatalogPage.xaml
    /// </summary>
    public partial class CatalogPage : Page
    {
        public CatalogPage()
        {
            InitializeComponent();
            LoadProducts();
        }

        private void LoadProducts()
        {
            using (var db = new OnlineShopDatabaseEntities())
            {
                ProductsItemsControl.ItemsSource = db.Product.Where(p => p.IsAvailable).ToList();
            }
        }

        private void AddToCartButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is int productId)
            {
                using (var db = new OnlineShopDatabaseEntities())
                {
                    var existingItem = db.CartItem.FirstOrDefault(c => c.ProductId == productId);
                    if (existingItem != null)
                    {
                        existingItem.Quantity += 1;
                    }
                    else
                    {
                        db.CartItem.Add(new CartItem
                        {
                            ProductId = productId,
                            Quantity = 1,
                            AddedAt = DateTime.Now
                        });
                    }
                    db.SaveChanges();
                }
                MessageBox.Show("Товар добавлен в корзину!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }
    }
}
