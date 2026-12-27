using System;
using System.Windows;

namespace ComputerClubApp
{
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
            ThemeManager.ApplyTheme(ThemeManager.IsDark);
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            string login = LoginTextBox.Text.Trim();
            string password = PasswordBox.Password;

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                ErrorText.Text = "Введите логин и пароль";
                return;
            }

            try
            {
                using (var conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    var cmd = conn.CreateCommand();
                    cmd.CommandText = @"
                        SELECT u.UserId, u.FullName, r.RoleName
                        FROM Users u
                        JOIN Roles r ON r.RoleId = u.RoleId
                        WHERE u.Login = @login AND u.Password = @password";
                    cmd.Parameters.AddWithValue("@login", login);
                    cmd.Parameters.AddWithValue("@password", password);

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            int userId = reader.GetInt32(0);
                            string fullName = reader.GetString(1);
                            string role = reader.GetString(2);

                            if (role == "Client")
                            {
                                var clientWindow = new ClientWindow(userId, fullName);
                                clientWindow.Show();
                            }
                            else if (role == "Manager")
                            {
                                var managerWindow = new ManagerWindow(fullName);
                                managerWindow.Show();
                            }

                            this.Close();
                        }
                        else
                        {
                            ErrorText.Text = "Неверный логин или пароль";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorText.Text = "Ошибка: " + ex.Message;
            }
        }
    }
}