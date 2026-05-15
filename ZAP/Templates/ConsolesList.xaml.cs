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
    /// Логика взаимодействия для ConsolesList.xaml
    /// </summary>
    public partial class ConsolesList : Window
    {
        private zapDB _context = new zapDB();
        private List<ConsolesViewModel> _allConsoles = new List<ConsolesViewModel>();
        public ConsolesList()
        {
            InitializeComponent();
            LoadConsoles();
        }
        private void LoadConsoles()
        {
            _allConsoles = _context.Consoles.ToList().Select(c => new ConsolesViewModel
            {
                Id = c.consoleID,
                Name = c.modelName,
                PriceValue = c.pricePerHour,
                ImagePath = c.imagePath
            }).ToList();
            consolesAdminList.ItemsSource = _allConsoles;
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            ConsolesEdit consolesEdit = new ConsolesEdit();
            consolesEdit.ShowDialog();
            LoadConsoles();
            this.Close();
        }

        private void Edit_Click(object sender, RoutedEventArgs e)
        {
            var vm = (sender as Button).Tag as ConsolesViewModel;

            var console = _context.Consoles
                .FirstOrDefault(c => c.consoleID == vm.Id);

            ConsolesEdit edit = new ConsolesEdit(console);
            edit.ShowDialog();
            LoadConsoles();
            this.Close();
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            var vm = (sender as Button).Tag as ConsolesViewModel;

            var console = _context.Consoles
                .FirstOrDefault(c => c.consoleID == vm.Id);

            if (console != null)
            {
                if (MessageBox.Show("Удалить консоль?", "Подтверждение",
                    MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                {
                    _context.Consoles.Remove(console);
                    _context.SaveChanges();
                    LoadConsoles();
                }
            }
        }

        private void Back(object sender, RoutedEventArgs e)
        {
            ConsolesMain consoles = new ConsolesMain();
            consoles.Show();
            this.Close();
        }
    }
}
