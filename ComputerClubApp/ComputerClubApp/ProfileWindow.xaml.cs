using System.Windows;

namespace ComputerClubApp
{
    public partial class ProfileWindow : Window
    {
        public ProfileWindow(string fullName, string role, string login)
        {
            InitializeComponent();
            FullNameText.Text = fullName;
            RoleText.Text = role == "Client" ? "Клиент" : "Менеджер";
            LoginText.Text = login;
            DarkThemeCheck.IsChecked = ThemeManager.IsDark;
        }

        private void DarkThemeCheck_Changed(object sender, RoutedEventArgs e)
        {
            ThemeManager.ApplyTheme(DarkThemeCheck.IsChecked == true);
        }
    }
}