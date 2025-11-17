using System.Windows;

namespace pr14a
{
    public partial class ManagerWindow : Window
    {
        private User currentUser;

        public ManagerWindow(User user)
        {
            InitializeComponent();
            currentUser = user;
        }

        private void btnProfile_Click(object sender, RoutedEventArgs e)
        {
            ProfileWindow profileWindow = new ProfileWindow(currentUser, this);
            profileWindow.Show();
            this.Hide();
        }

        private void btnLogout_Click(object sender, RoutedEventArgs e)
        {
            MainWindow mainWindow = new MainWindow();
            mainWindow.Show();
            this.Close();
        }
    }
}