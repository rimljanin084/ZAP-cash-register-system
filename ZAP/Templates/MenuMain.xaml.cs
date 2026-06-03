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
using System.ComponentModel;

namespace ZAP.Templates
{
    public partial class MenuMain : Window
    {
        private zapDB _context = new zapDB();
        private List<MenuViewModel> _allMenus = new List<MenuViewModel>();
        private List<MenuViewModel> _filteredMenus = new List<MenuViewModel>();

        // Переменные для фильтров
        private string _currentFilter = "all";
        private string _currentSort = "default";
        private string _searchText = "";

        public MenuMain()
        {
            InitializeComponent();
            LoadMenu();
            ApplyRole();

            // Устанавливаем начальные значения
            SortComboBox.SelectedIndex = 0;
            UpdateMenuList();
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

            _filteredMenus = new List<MenuViewModel>(_allMenus);
        }

        private void UpdateMenuList()
        {
            var filtered = _allMenus.AsQueryable();

            // Фильтрация по поиску
            if (!string.IsNullOrWhiteSpace(_searchText))
            {
                filtered = filtered.Where(m => m.Name.ToLower().Contains(_searchText.ToLower()));
            }

            // Фильтрация по категории
            switch (_currentFilter)
            {
                case "food":
                    filtered = filtered.Where(m => m.Category == "food");
                    break;
                case "drink":
                    filtered = filtered.Where(m => m.Category == "drink");
                    break;
            }

            // Сортировка
            switch (_currentSort)
            {
                case "name_asc":
                    filtered = filtered.OrderBy(m => m.Name);
                    break;
                case "name_desc":
                    filtered = filtered.OrderByDescending(m => m.Name);
                    break;
                case "price_asc":
                    filtered = filtered.OrderBy(m => m.Price);
                    break;
                case "price_desc":
                    filtered = filtered.OrderByDescending(m => m.Price);
                    break;
            }

            _filteredMenus = filtered.ToList();
            menuList.ItemsSource = _filteredMenus;
        }

        private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            _searchText = SearchTextBox.Text;
            UpdateMenuList();
        }

        private void SortComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (SortComboBox.SelectedItem is ComboBoxItem selectedItem)
            {
                _currentSort = selectedItem.Tag?.ToString() ?? "default";
                UpdateMenuList();
            }
        }

        private void FoodFilter_Click(object sender, RoutedEventArgs e)
        {
            SetFilterButtons("food");
            _currentFilter = "food";
            UpdateMenuList();
        }

        private void DrinkFilter_Click(object sender, RoutedEventArgs e)
        {
            SetFilterButtons("drink");
            _currentFilter = "drink";
            UpdateMenuList();
        }

        private void AllFilterButton_Click(object sender, RoutedEventArgs e)
        {
            SetFilterButtons("all");
            _currentFilter = "all";
            UpdateMenuList();
        }

        private void SetFilterButtons(string activeFilter)
        {
            FoodFilterButton.Background = activeFilter == "food" ? new SolidColorBrush(Color.FromRgb(144, 80, 255)) : SystemColors.ControlBrush;
            DrinkFilterButton.Background = activeFilter == "drink" ? new SolidColorBrush(Color.FromRgb(144, 80, 255)) : SystemColors.ControlBrush;
            AllFilterButton.Background = activeFilter == "all" ? new SolidColorBrush(Color.FromRgb(144, 80, 255)) : SystemColors.ControlBrush;
        }

        private void ApplyRole()
        {
            bool isAdmin = Session.CurrentUser?.role == "admin";
            UsersManagementButton.Visibility = isAdmin ? Visibility.Visible : Visibility.Collapsed;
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
            MessageBox.Show("Добавлено в корзину!");
        }

        private void Cart_Click(object sender, RoutedEventArgs e)
        {
            Cart cart = new Cart();
            cart.Show();
            this.Close();
        }
    }

    public class MenuViewModel : INotifyPropertyChanged
    {
        private string _name;
        public int Id { get; set; }
        public string Name
        {
            get => _name;
            set
            {
                _name = value;
                OnPropertyChanged(nameof(Name));
            }
        }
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

        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}