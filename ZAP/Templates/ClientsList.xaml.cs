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
    /// Логика взаимодействия для ClientsList.xaml
    /// </summary>
    public partial class ClientsList : Window
    {
        private zapDB _context = new zapDB();
        private List<ClientsViewModel> _allClients = new List<ClientsViewModel>();
        public ClientsList()
        {
            InitializeComponent();
            LoadClients();
        }

        private void LoadClients()
        {
            _allClients = _context.Clients
                .ToList()
                .Select(cl => new ClientsViewModel
                {
                    Id = cl.clientID,
                    FirstName = cl.firstName,
                    LastName = cl.lastName,
                    Phone = cl.phone
                })
                .ToList();

            clientsAdminList.ItemsSource = _allClients;
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            ClientsEdit addWindow = new ClientsEdit();
            addWindow.ShowDialog();
            LoadClients();
            this.Close();
        }

        private void Edit_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var vm = button.Tag as ClientsViewModel;

            var client = _context.Clients
                .FirstOrDefault(c => c.clientID == vm.Id);

            ClientsEdit editWindow = new ClientsEdit(client);
            editWindow.ShowDialog();
            LoadClients();
            this.Close();
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var vm = button.Tag as ClientsViewModel;

            var client = _context.Clients
                .FirstOrDefault(c => c.clientID == vm.Id);

            var result = MessageBox.Show("Удалить клиента?",
                "Подтверждение",
                MessageBoxButton.YesNo);

            if (result == MessageBoxResult.Yes)
            {
                _context.Clients.Remove(client);
                _context.SaveChanges();
                LoadClients();
            }
        }

        private void Back(object sender, RoutedEventArgs e)
        {
            ClientsMain clients = new ClientsMain();
            clients.Show();
            this.Close();
        }
    }
}
