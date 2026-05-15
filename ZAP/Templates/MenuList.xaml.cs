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
    /// Логика взаимодействия для MenuList.xaml
    /// </summary>
    public partial class MenuList : Window
    {
        private zapDB _context = new zapDB();
        private List<MenuViewModel> _allMenus = new List<MenuViewModel>();

        public MenuList()
        {
            InitializeComponent();
            LoadMenu();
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
                CategoryDisplay = m.menuCategory == "food" ? "Еда" : "Напитки" // ✅ Обычное свойство
            }).ToList();

            menuAdminList.ItemsSource = _allMenus;
        }

        private void Edit_Click(object sender, RoutedEventArgs e)
        {
            // ✅ Безопасное получение DataContext
            if (sender is Button button && button.DataContext is MenuViewModel vm)
            {
                var menuItem = _context.Menu.Find(vm.Id);
                if (menuItem != null)
                {
                    MenuEdit edit = new MenuEdit(menuItem);
                    if (edit.ShowDialog() == true)
                    {
                        LoadMenu();
                    }
                    this.Close();
                }
            }
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            // ✅ Безопасное получение DataContext
            if (sender is Button button && button.DataContext is MenuViewModel vm)
            {
                var menuItem = _context.Menu.FirstOrDefault(m => m.menuItemID == vm.Id);
                if (menuItem != null)
                {
                    var result = MessageBox.Show($"Удалить '{vm.Name}'?", "Подтверждение удаления",
                        MessageBoxButton.YesNo, MessageBoxImage.Question);

                    if (result == MessageBoxResult.Yes)
                    {
                        _context.Menu.Remove(menuItem);
                        _context.SaveChanges();
                        LoadMenu();
                    }
                }
            }
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            MenuEdit edit = new MenuEdit();
            edit.ShowDialog();
            LoadMenu();
        }

        private void Back(object sender, RoutedEventArgs e)
        {
            MenuMain menu = new MenuMain();
            menu.Show();
            this.Close();
        }
    }
}
