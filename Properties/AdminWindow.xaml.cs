using System.Windows;

namespace pr14a
{
    public partial class AdminWindow : Window
    {
        private User currentUser;

        public AdminWindow(User user)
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