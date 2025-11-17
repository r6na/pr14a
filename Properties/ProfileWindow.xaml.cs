using System.Windows;

namespace pr14a
{
    public partial class ProfileWindow : Window
    {
        private User currentUser;
        private Window parentWindow;

      
        public ProfileWindow(User user, Window parent)
        {
            InitializeComponent(); 
            currentUser = user;
            parentWindow = parent;
            DisplayUserInfo();
        }

        private void DisplayUserInfo()
        {
            txtUserInfo.Text = $"Имя: {currentUser.FullName}\n" +
                              $"Логин: {currentUser.Username}\n" +
                              $"Пароль: {currentUser.Password}\n" +
                              $"Роль: {currentUser.Role}";
        }

        private void btnBack_Click(object sender, RoutedEventArgs e)
        {
            parentWindow.Show();
            this.Close();
        }
    }
}