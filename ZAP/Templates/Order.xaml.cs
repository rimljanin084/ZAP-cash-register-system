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
using System.Windows.Shapes;
using ZAP.Database;

namespace ZAP.Templates
{
    /// <summary>
    /// Логика взаимодействия для Order.xaml
    /// </summary>
    public partial class Order : Window
    {
        private zapDB _context = new zapDB();

        public Order()
        {
            InitializeComponent();
            LoadClients();
            LoadPaymentMethods();
            UpdateTotal();
        }

        // 👤 Загрузка клиентов
        private void LoadClients()
        {
            ClientComboBox.ItemsSource = _context.Clients
                .ToList()
                .Select(c => new
                {
                    Id = c.clientID,
                    Name = c.firstName + " " + c.lastName
                });

            ClientComboBox.DisplayMemberPath = "Name";
            ClientComboBox.SelectedValuePath = "Id";
        }

        // 💳 Способы оплаты (пока просто список)
        private void LoadPaymentMethods()
        {
            PaymentComboBox.ItemsSource = new List<PaymentMethodItem>
            {
                new PaymentMethodItem { Display = "Наличные", Value = "cash" },
                new PaymentMethodItem { Display = "Карта", Value = "card" }
            };

            PaymentComboBox.DisplayMemberPath = "Display";
            PaymentComboBox.SelectedValuePath = "Value";
        }

        // 💰 Сумма
        private void UpdateTotal()
        {
            TotalText.Text = CartService.GetTotal().ToString("C");
        }

        // 💾 СОХРАНЕНИЕ ЗАКАЗА
        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (ClientComboBox.SelectedValue == null)
            {
                MessageBox.Show("Выбери клиента!");
                return;
            }

            if (PaymentComboBox.SelectedItem == null)
            {
                MessageBox.Show("Выбери способ оплаты!");
                return;
            }

            if (!CartService.Items.Any())
            {
                MessageBox.Show("Корзина пустая!");
                return;
            }

            int clientId = (int)ClientComboBox.SelectedValue;
            string paymentMethod = PaymentComboBox.SelectedValue.ToString();

            // 📦 1. Создаём заказ
            var order = new Orders
            {
                clientID = clientId,
                orderDate = DateTime.Now
            };

            _context.Orders.Add(order);
            _context.SaveChanges(); // чтобы получить orderID

            // 📋 2. Добавляем позиции
            foreach (var item in CartService.Items)
            {
                var orderItem = new OrderItems
                {
                    orderID = order.orderID,
                    consoleID = item.ConsoleId,
                    menuItemID = item.MenuItemId,
                    goodsCount = item.Count,
                    hours = item.Hours
                };

                _context.OrderItems.Add(orderItem);
            }

            _context.SaveChanges();

            // 💳 3. Добавляем оплату
            var payment = new Payments
            {
                orderID = order.orderID,
                paymentDate = DateTime.Now,
                paymentSum = CartService.GetTotal(),
                paymentMethod = paymentMethod
            };

            _context.Payments.Add(payment);
            _context.SaveChanges();

            MessageBox.Show("Заказ успешно оформлен!");

            // 🧹 очистка корзины
            CartService.Items.Clear();
            General gen = new General();
            gen.Show();
            // 🔙 назад
            this.Close();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            Cart cart = new Cart();
            cart.Show();
            this.Close();
        }
    }

    public class PaymentMethodItem
    {
        public string Display { get; set; } // UI
        public string Value { get; set; }   // БД
    }
}
