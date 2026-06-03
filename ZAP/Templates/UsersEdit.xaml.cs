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
    /// Логика взаимодействия для UsersEdit.xaml
    /// </summary>
    public partial class UsersEdit : Window
    {
        private Users _user;
        private zapDB _context = new zapDB();

        public UsersEdit()
        {
            InitializeComponent();
        }
        public UsersEdit(Users user)
        {
            InitializeComponent();
            _user = user;
            LoginBox.Text = user.login;
            if (user.role == "admin")
                RoleBox.SelectedIndex = 0;
            else
                RoleBox.SelectedIndex = 1;
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            var userInDb = _context.Users
                .FirstOrDefault(u => u.userID == _user.userID);

            if (userInDb == null)
                return;

            userInDb.login = LoginBox.Text;

            userInDb.role =
                ((ComboBoxItem)RoleBox.SelectedItem)
                .Content.ToString();

            _context.SaveChanges();

            DialogResult = true;
            Close();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            General gen = new General();
            gen.Show();
            this.Close();
        }
    }
}
