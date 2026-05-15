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
    /// <summary>
    /// Логика взаимодействия для ConsolesEditWindow1.xaml
    /// </summary>
    public partial class ConsolesEdit : Window
    {
        private zapDB _context = new zapDB();
        private Consoles _console;
        string _imagePath;

        public ConsolesEdit()
        {
            InitializeComponent();
        }

        public ConsolesEdit(Consoles console)
        {
            InitializeComponent();
            _console = console;

            ConsoleModelName.Text = console.modelName;
            PricePerHour.Text = console.pricePerHour.ToString();
            _imagePath = console.imagePath;
        }

        private void SelectImage_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Filter = "Images (*.png;*.jpg;*.jpeg)|*.png;*.jpg;*.jpeg";

            if (dialog.ShowDialog() == true)
            {
                _imagePath = dialog.FileName; // ✅ ПОЛНЫЙ ПУТЬ к оригиналу
                ConsoleImage.Content = System.IO.Path.GetFileName(_imagePath);
                MessageBox.Show("Изображение выбрано!");
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(ConsoleModelName.Text) || string.IsNullOrWhiteSpace(PricePerHour.Text))
            {
                MessageBox.Show("Заполни все поля!");
                return;
            }

            if (!decimal.TryParse(PricePerHour.Text, out decimal price))
            {
                MessageBox.Show("Цена должна быть числом!");
                return;
            }

            // ✅ Проверяем, что файл существует
            if (!string.IsNullOrEmpty(_imagePath) && !File.Exists(_imagePath))
            {
                MessageBox.Show($"Изображение не найдено: {_imagePath}");
                return;
            }

            try
            {
                if (_console == null)
                {
                    var newConsole = new Consoles
                    {
                        modelName = ConsoleModelName.Text,
                        pricePerHour = price,
                        imagePath = _imagePath // ✅ ПОЛНЫЙ ПУТЬ
                    };
                    _context.Consoles.Add(newConsole);
                }
                else
                {
                    var consoleInDb = _context.Consoles.FirstOrDefault(c => c.consoleID == _console.consoleID);
                    if (consoleInDb != null)
                    {
                        consoleInDb.modelName = ConsoleModelName.Text;
                        consoleInDb.pricePerHour = price;
                        consoleInDb.imagePath = _imagePath; // ✅ ПОЛНЫЙ ПУТЬ
                    }
                }

                _context.SaveChanges();
                MessageBox.Show("Сохранено успешно!");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}");
                return;
            }

            ConsolesMain consoles = new ConsolesMain();
            consoles.Show();
            this.Close();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            ConsolesMain consoles = new ConsolesMain();
            consoles.Show();
            this.Close();
        }
    }
}
