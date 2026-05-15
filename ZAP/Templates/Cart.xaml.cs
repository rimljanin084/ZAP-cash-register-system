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

namespace ZAP.Templates
{
    /// <summary>
    /// Логика взаимодействия для Orders.xaml
    /// </summary>
    public partial class Cart : Window
    {
        public Cart()
        {
            InitializeComponent();
            LoadCart();
        }
        private void Plus_Click(object sender, RoutedEventArgs e)
        {
            var item = (sender as Button)?.Tag as CartItem;
            if (item == null) return;

            if (item.ConsoleId > 0)
                item.Hours++;
            else
                item.Count++;

            LoadCart();
        }

        private void Minus_Click(object sender, RoutedEventArgs e)
        {
            var item = (sender as Button)?.Tag as CartItem;
            if (item == null) return;

            if (item.ConsoleId > 0)
            {
                if (item.Hours > 1)
                    item.Hours--;
            }
            else
            {
                if (item.Count > 1)
                    item.Count--;
            }

            LoadCart();
        }

        private void LoadCart()
        {
            cartList.ItemsSource = null;
            cartList.ItemsSource = CartService.Items;

            TotalText.Text = CartService.GetTotal().ToString("C");
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            var item = (sender as Button)?.Tag as CartItem;
            if (item == null) return;

            CartService.Remove(item);
            LoadCart();
        }

        private void Order_Click(object sender, RoutedEventArgs e)
        {
            Order order = new Order();
            order.Show();
            this.Close();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            General general = new General();
            general.Show();
            this.Close();
        }
    }
}
