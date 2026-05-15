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
using System.IO;

namespace ZAP.Templates
{
    /// <summary>
    /// Логика взаимодействия для MenuMain.xaml
    /// </summary>
    public partial class MenuMain : Window
    {
        private zapDB _context = new zapDB();
        private List<MenuViewModel> _allMenus = new List<MenuViewModel>();

        public MenuMain()
        {
            InitializeComponent();
            LoadMenu();
            ApplyRole();
        }

        private void LoadMenu()
        {
            _allMenus = _context.Menu.ToList().Select(m => new MenuViewModel
            {
                Id = m.menuItemID,
                Name = m.dishName,
                Price = m.price,
                Category = m.menuCategory,
                ImagePath = m.imagePath,
                CategoryDisplay = m.menuCategory == "food" ? "Еда" : "Напитки"
            }).ToList();

            menuList.ItemsSource = _allMenus;
        }

        private void ApplyRole()
        {
            bool isAdmin = Session.CurrentUser?.role == "admin";

            UsersManagementButton.Visibility =
                isAdmin ? Visibility.Visible : Visibility.Collapsed;
        }

        private void ChangeMenu_Click(object sender, RoutedEventArgs e)
        {
            MenuList menuList = new MenuList();
            menuList.Show();
            this.Close();
        }

        private void Back(object sender, RoutedEventArgs e)
        {
            General general = new General();
            general.Show();
            this.Close();
        }

        private void AddToCart_Click(object sender, RoutedEventArgs e)
        {
            var vm = (sender as Button).Tag as MenuViewModel;

            CartService.Add(new CartItem
            {
                MenuItemId = vm.Id,
                Name = vm.Name,
                Price = vm.Price
            });

            MessageBox.Show("Добавлено в корзину");
        }

        private void Cart_Click(object sender, RoutedEventArgs e)
        {
            Cart cart = new Cart();
            cart.Show();
            this.Close();
        }
    }
    public class MenuViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public string Category { get; set; }
        public string ImagePath { get; set; }
        public string CategoryDisplay { get; set; }

        public ImageSource ImageSource
        {
            get
            {
                if (string.IsNullOrEmpty(ImagePath) || !File.Exists(ImagePath))
                    return null;

                try
                {
                    var bitmap = new BitmapImage();
                    bitmap.BeginInit();
                    bitmap.UriSource = new Uri(ImagePath, UriKind.Absolute);
                    bitmap.CacheOption = BitmapCacheOption.OnLoad;
                    bitmap.EndInit();
                    return bitmap;
                }
                catch
                {
                    return null;
                }
            }
        }
    }
}
