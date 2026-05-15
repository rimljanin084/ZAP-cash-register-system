using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.IO;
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
    public partial class MenuEdit : Window
    {
        private zapDB _context = new zapDB();
        private Database.Menu _menuItem;
        private string _imagePath;

        public MenuEdit()
        {
            InitializeComponent();
            LoadCategories();
        }

        public MenuEdit(Database.Menu menuItem)
        {
            InitializeComponent();
            _menuItem = menuItem;
            LoadCategories();

            // Заполняем поля
            DishName.Text = menuItem.dishName;
            Price.Text = menuItem.price.ToString();
            _imagePath = menuItem.imagePath;

            // ✅ Правильно выбираем категорию
            SelectCategory(menuItem.menuCategory);
        }

        private void LoadCategories()
        {
            Category.Items.Clear();
            Category.Items.Add(new ComboBoxItem { Content = "Еда", Tag = "food" });
            Category.Items.Add(new ComboBoxItem { Content = "Напитки", Tag = "drink" });
        }

        private void SelectCategory(string category)
        {
            foreach (ComboBoxItem item in Category.Items)
            {
                if (item.Tag?.ToString() == category)
                {
                    Category.SelectedItem = item;
                    break;
                }
            }
        }

        private void SelectImage_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Filter = "Images (*.png;*.jpg;*.jpeg)|*.png;*.jpg;*.jpeg";
            dialog.Title = "Выберите изображение для блюда";

            if (dialog.ShowDialog() == true)
            {
                _imagePath = dialog.FileName;
                ConsoleImage.Content = System.IO.Path.GetFileName(_imagePath); // Показываем имя файла
                MessageBox.Show("Изображение выбрано!");
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(DishName.Text) || string.IsNullOrWhiteSpace(Price.Text))
            {
                MessageBox.Show("Заполните название и цену!");
                return;
            }

            if (!decimal.TryParse(Price.Text, out decimal price) || price <= 0)
            {
                MessageBox.Show("Цена должна быть положительным числом!");
                return;
            }

            // ✅ Правильно получаем категорию из Tag
            string selectedCategory = (Category.SelectedItem as ComboBoxItem)?.Tag?.ToString();
            if (string.IsNullOrEmpty(selectedCategory) || (selectedCategory != "food" && selectedCategory != "drink"))
            {
                MessageBox.Show("Выберите категорию из списка!");
                return;
            }

            if (string.IsNullOrEmpty(_imagePath) || !File.Exists(_imagePath))
            {
                MessageBox.Show("Выберите изображение или оставьте пустым!");
                return;
            }

            try
            {
                if (_menuItem == null) // Добавление нового
                {
                    var newMenu = new Database.Menu
                    {
                        dishName = DishName.Text.Trim(),
                        price = price,
                        menuCategory = selectedCategory,
                        imagePath = _imagePath
                    };
                    _context.Menu.Add(newMenu);
                }
                else // Редактирование существующего
                {
                    var menuInDb = _context.Menu.Find(_menuItem.menuItemID);
                    if (menuInDb != null)
                    {
                        menuInDb.dishName = DishName.Text.Trim();
                        menuInDb.price = price;
                        menuInDb.menuCategory = selectedCategory;
                        menuInDb.imagePath = _imagePath;
                    }
                }

                _context.SaveChanges();
                MessageBox.Show("Сохранено успешно!");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}");
            }

            MenuMain menu = new MenuMain();
            menu.Show();
            this.Close();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            MenuMain menu = new MenuMain();
            menu.Show();
            this.Close();
        }
    }
}