using System.Collections.Generic;
using System.Linq;
using System.Windows;

namespace pr14a
{
    public partial class MainWindow : Window
    {
        private List<User> users = new List<User>
        {
            new User { Username = "admin", Password = "admin123", Role = "Admin", FullName = "Администратор Системы" },
            new User { Username = "manager", Password = "manager123", Role = "Manager", FullName = "Менеджер Отдела" },
            new User { Username = "user", Password = "user123", Role = "User", FullName = "Обычный Пользователь" }
        };

        public MainWindow()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, RoutedEventArgs e)
        {
            string username = txtUsername.Text;
            string password = txtPassword.Password;

            var user = users.FirstOrDefault(u => u.Username == username && u.Password == password);

            if (user != null)
            {
                OpenUserWindow(user);
            }
            else
            {
                txtError.Text = "Неверный логин или пароль!";
            }
        }

        private void OpenUserWindow(User user)
        {
            Window userWindow;

            switch (user.Role)
            {
                case "Admin":
                    userWindow = new AdminWindow(user);
                    break;
                case "Manager":
                    userWindow = new ManagerWindow(user);
                    break;
                default:
                    userWindow = new UserWindow(user);
                    break;
            }

            userWindow.Show();
            this.Hide();
        }
    }
}