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
    /// Логика взаимодействия для ClientsEdit.xaml
    /// </summary>
    public partial class ClientsEdit : Window
    {
        private zapDB _context = new zapDB();
        private Clients _client; // текущий клиент

        public ClientsEdit()
        {
            InitializeComponent();
        }

        public ClientsEdit(Clients client)
        {
            InitializeComponent();
            _client = client;

            // заполняем поля
            FirstNameBox.Text = client.firstName;
            LastNameBox.Text = client.lastName;
            PhoneBox.Text = client.phone;
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            // валидация
            if (string.IsNullOrWhiteSpace(FirstNameBox.Text) ||
                string.IsNullOrWhiteSpace(LastNameBox.Text) ||
                string.IsNullOrWhiteSpace(PhoneBox.Text))
            {
                MessageBox.Show("Заполни все поля!");
                return;
            }

            // добавление
            if (_client == null)
            {
                Clients newClient = new Clients
                {
                    firstName = FirstNameBox.Text,
                    lastName = LastNameBox.Text,
                    phone = PhoneBox.Text
                };

                _context.Clients.Add(newClient);
            }
            else // редактирование
            {
                var clientInDb = _context.Clients
                    .FirstOrDefault(c => c.clientID == _client.clientID);

                if (clientInDb != null)
                {
                    clientInDb.firstName = FirstNameBox.Text;
                    clientInDb.lastName = LastNameBox.Text;
                    clientInDb.phone = PhoneBox.Text;
                }
            }

            _context.SaveChanges();
            ClientsMain clients = new ClientsMain();
            clients.Show();
            this.Close();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            ClientsMain clients = new ClientsMain();
            clients.Show();
            this.Close();
        }

    }
}
