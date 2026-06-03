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
    /// Логика взаимодействия для UsersList.xaml
    /// </summary>
    public partial class UsersList : Window
    {
        private zapDB _context = new zapDB();
        private List<UsersViewModel> _allUsers = new List<UsersViewModel>();
        public UsersList()
        {
            InitializeComponent();
            LoadUsers();
        }

        private void LoadUsers()
        {
            _allUsers = _context.Users.ToList().Select(u => new UsersViewModel
            {
                Id = u.userID,
                Login = u.login,
                Role = u.role
            }).ToList();
            usersList.ItemsSource = _allUsers;
        }

        private void Edit_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var vm = button.Tag as UsersViewModel;

            var user = _context.Users
                .FirstOrDefault(u => u.userID == vm.Id);

            if (user == null)
                return;

            UsersEdit editWindow = new UsersEdit(user);
            editWindow.ShowDialog();
            LoadUsers();
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var vm = button.Tag as UsersViewModel;

            var user = _context.Users
                .FirstOrDefault(u => u.userID == vm.Id);

            if (user.userID == Session.CurrentUser.userID)
            {
                MessageBox.Show("Нельзя удалить самого себя.");
                return;
            }
            if (user != null)
            {
                if (MessageBox.Show("Удалить пользователя?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                {
                    _context.Users.Remove(user);
                    _context.SaveChanges();

                    LoadUsers();
                }
            }
        }

        private void Back(object sender, RoutedEventArgs e)
        {
            General gen = new General();
            gen.Show();
            this.Close();
        }

    }
    public class UsersViewModel
    {
        public int Id { get; set; }

        public string Login { get; set; }

        public string Role { get; set; }
    }
}
