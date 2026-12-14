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
    /// Логика взаимодействия для CheckoutPage.xaml
    /// </summary>
    public partial class CheckoutPage : Page
    {
        private decimal _totalAmount = 0;

        public CheckoutPage()
        {
            InitializeComponent();
            LoadOrderSummary();
        }

        private void LoadOrderSummary()
        {
            using (var db = new OnlineShopDatabaseEntities())
            {
                var items = db.CartItem.Include("Product").ToList();
                OrderSummaryListBox.ItemsSource = items;

                _totalAmount = items.Sum(i => i.Product.Price * i.Quantity);
                OrderTotalTextBlock.Text = $"Общая цена: {_totalAmount:N2} ₽";
            }
        }

        private void SubmitOrderButton_Click(object sender, RoutedEventArgs e)
        {
            string fullName = FullNameTextBox.Text.Trim();
            string email = EmailTextBox.Text.Trim();
            string address = AddressTextBox.Text.Trim();

            if (string.IsNullOrEmpty(fullName) || string.IsNullOrEmpty(email) || string.IsNullOrEmpty(address))
            {
                MessageBox.Show("Пожалуйста, заполните все поля (ФИО, Почта, Адрес).", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            using (var db = new OnlineShopDatabaseEntities())
            {
                var cartItems = db.CartItem.Include("Product").ToList();
                if (!cartItems.Any())
                {
                    MessageBox.Show("Корзина пуста! Добавьте товары перед оформлением.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var newOrder = new Order
                {
                    FullName = fullName,
                    Email = email,
                    DeliveryAddress = address,
                    TotalAmount = _totalAmount,
                    CreatedAt = DateTime.Now
                };
                db.Order.Add(newOrder);
                db.SaveChanges();

                foreach (var item in cartItems)
                {
                    db.OrderProduct.Add(new OrderProduct
                    {
                        OrderId = newOrder.Id,
                        ProductId = item.ProductId,
                        Quantity = item.Quantity,
                        UnitPrice = item.Product.Price
                    });
                }

                foreach (var item in cartItems)
                {
                    db.CartItem.Remove(item);
                }

                db.SaveChanges();

                MessageBox.Show($"Заказ №{newOrder.Id} успешно оформлен и сохранён в БД!", "Заказ принят", MessageBoxButton.OK, MessageBoxImage.Information);
                NavigationService?.Navigate(new CatalogPage());
            }
        }
    }
}
