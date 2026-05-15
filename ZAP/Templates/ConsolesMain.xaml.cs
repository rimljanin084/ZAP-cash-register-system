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
    /// Логика взаимодействия для ConsolesMain.xaml
    /// </summary>
    public partial class ConsolesMain : Window
    {
        private zapDB _context = new zapDB();
        private List<ConsolesViewModel> _allConsoles = new List<ConsolesViewModel>();
        public ConsolesMain()
        {
            InitializeComponent();
            LoadConsoles();
            ApplyRole();
        }

        private void LoadConsoles()
        {
            _allConsoles = _context.Consoles.ToList().Select(c => new ConsolesViewModel
            {
                Id = c.consoleID,
                Name = c.modelName,
                PriceValue = c.pricePerHour,
                ImagePath = c.imagePath // полный путь для БД
            }).ToList();
            consolesList.ItemsSource = _allConsoles;
        }

        private void ApplyRole()
        {
            bool isAdmin = Session.CurrentUser?.role == "admin";

            UsersManagementButton.Visibility =
                isAdmin ? Visibility.Visible : Visibility.Collapsed;
        }

        private void ChangeConsoles_Click(object sender, RoutedEventArgs e)
        {
            ConsolesList consolesList = new ConsolesList();
            consolesList.Show();
            this.Close();
        }

        private void Back(object sender, RoutedEventArgs e)
        {
            General general = new General();
            general.Show();
            this.Close();
        }

        private void Image_ImageFailed(object sender, RoutedEventArgs e)
        {
            var image = sender as Image;
            if (image != null)
            {
                image.Source = new BitmapImage(new Uri("pack://application:,,,/Images/no-image.png"));
                // или используйте локальный файл:
                // image.Source = new BitmapImage(new Uri("Images/no-image.png", UriKind.Relative));
            }
        }

        private void AddConsoleToCart_Click(object sender, RoutedEventArgs e)
        {
            var vm = (sender as Button).Tag as ConsolesViewModel;

            CartService.Add(new CartItem
            {
                ConsoleId = vm.Id,
                Name = vm.Name,
                Price = vm.PriceValue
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
    public class ConsolesViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal PriceValue { get; set; } // 👈 НАСТОЯЩАЯ цена

        public string Price => PriceValue.ToString("C"); // 👈 только для UI
        public string ImagePath { get; set; } // полный путь

        // ✅ Конвертер для Image.Source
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
