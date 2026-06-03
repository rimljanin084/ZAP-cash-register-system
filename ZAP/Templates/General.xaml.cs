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
    /// Логика взаимодействия для General.xaml
    /// </summary>
    public partial class General : Window
    {
        public zapDB _context = new zapDB();

        public General()
        {
            InitializeComponent();
            LoadOrders();
            ApplyRole();
        }

        private void LoadOrders()
        {
            var orders = _context.Orders
                .ToList()
                .Select(o => new OrdersViewModel
                {
                    Id = o.orderID,
                    ClientName = o.Clients.firstName + " " + o.Clients.lastName,
                    Date = o.orderDate.ToString("g"),
                    Total = o.Payments.Any()
                        ? o.Payments.Sum(p => p.paymentSum)
                        : 0
                })
                .ToList();

            ordersList.ItemsSource = orders;
        }

        private void ApplyRole()
        {
            bool isAdmin = Session.CurrentUser?.role == "admin";

            UsersManagementButton.Visibility =
                isAdmin ? Visibility.Visible : Visibility.Collapsed;
        }

        private void Users_Click(object sender, RoutedEventArgs e)
        {
            UsersList users = new UsersList();
            users.Show();
            this.Close();
        }

        private void FinishOrder_Click(object sender, RoutedEventArgs e)
        {
            int orderId = (int)(sender as Button).Tag;

            var order = _context.Orders
                .FirstOrDefault(o => o.orderID == orderId);

            if (order != null)
            {
                if (MessageBox.Show("Завершить заказ?",
                    "Подтверждение",
                    MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                {
                    // удаляем связанные данные
                    var items = _context.OrderItems.Where(i => i.orderID == orderId);
                    _context.OrderItems.RemoveRange(items);

                    var payments = _context.Payments.Where(p => p.orderID == orderId);
                    _context.Payments.RemoveRange(payments);

                    _context.Orders.Remove(order);

                    _context.SaveChanges();

                    LoadOrders();
                }
            }
        }

        private void Menu(object sender, RoutedEventArgs e)
        {
            MenuMain menu = new MenuMain();
            menu.Show();
            this.Close();
        }

        private void Consoles(object sender, RoutedEventArgs e)
        {
            ConsolesMain consoles = new ConsolesMain();
            consoles.Show();
            this.Close();
        }

        private void Clients(object sender, RoutedEventArgs e)
        {
            ClientsMain clients = new ClientsMain();
            clients.Show();
            this.Close();
        }
    }

    public class OrdersViewModel
    {
        public int Id { get; set; }
        public string ClientName { get; set; }
        public string Date { get; set; }
        public decimal Total { get; set; }
    }
}
