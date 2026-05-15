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
    /// Логика взаимодействия для ClientsMain.xaml
    /// </summary>
    public partial class ClientsMain : Window
    {
        private zapDB _context = new zapDB();
        private List<ClientsViewModel> _allClients = new List<ClientsViewModel>();
        public ClientsMain()
        {
            InitializeComponent();
            LoadClients();
            ApplyRole();
        }

        private void LoadClients()
        {
            _allClients = _context.Clients
                .ToList()
                .Select(cl => new ClientsViewModel
                {
                    Id = cl.clientID,           // 👈 добавили
                    FirstName = cl.firstName,
                    LastName = cl.lastName,
                    Phone = cl.phone
                })
                .ToList();

            clientsList.ItemsSource = _allClients;
        }

        private void ApplyRole()
        {
            bool isAdmin = Session.CurrentUser?.role == "admin";

            UsersManagementButton.Visibility =
                isAdmin ? Visibility.Visible : Visibility.Collapsed;
        }

        private void ChangeClients_Click(object sender, RoutedEventArgs e)
        {
            ClientsList clientsList = new ClientsList();
            clientsList.Show();
            this.Close();
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            ClientsEdit addWindow = new ClientsEdit();
            this.Close();
            addWindow.ShowDialog();
            LoadClients();
        }

        private void Back(object sender, RoutedEventArgs e)
        {
            General general = new General();
            general.Show();
            this.Close();
        }
    }
    public class ClientsViewModel
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Phone { get; set; }
    }
}
