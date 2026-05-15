using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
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
    /// Логика взаимодействия для Registration.xaml
    /// </summary>
    public partial class Registration : Window
    {
        public Registration()
        {
            InitializeComponent();
        }

        private void Create_Button(object sender, RoutedEventArgs e)
        {
            string login = LoginBox.Text;
            string password = PasswordBox.Password;
            string role = ((ComboBoxItem)RoleBox.SelectedItem)?.Content.ToString();

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password) || role == null)
            {
                MessageBox.Show("Заполните все поля");
                return;
            }

            // Проверка админа
            if (role == "admin")
            {
                if (AdminCodeBox.Text != "0000")
                {
                    MessageBox.Show("Неверный код администратора");
                    return;
                }
            }

            using (var db = new zapDB())
            {
                if (db.Users.Any(u => u.login == login))
                {
                    MessageBox.Show("Пользователь уже существует");
                    return;
                }

                Users user = new Users()
                {
                    login = login,
                    role = role,
                    passwordHash = password
                };

                db.Users.Add(user);
                db.SaveChanges();
            }

            MessageBox.Show("Регистрация успешна");

            new Login().Show();
            this.Close();
        }

        private void Back_Button(object sender, RoutedEventArgs e)
        {
            Login login = new Login();
            login.Show();
            this.Close();
        }

        private void RoleBox_Changed(object sender, SelectionChangedEventArgs e)
        {
            string role = ((ComboBoxItem)RoleBox.SelectedItem)?.Content.ToString();

            if (role == "admin")
            {
                AdminText.Visibility = Visibility.Visible;
                AdminCodeBox.Visibility = Visibility.Visible;
            }
            else
            {
                AdminText.Visibility = Visibility.Collapsed;
                AdminCodeBox.Visibility = Visibility.Collapsed;
            }
        }
    }
}
