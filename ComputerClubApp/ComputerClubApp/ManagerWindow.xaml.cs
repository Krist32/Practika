using System;
using System.Collections.ObjectModel;
using System.Windows;

namespace ComputerClubApp
{
    public partial class ManagerWindow : Window
    {
        private string _fullName;
        private ObservableCollection<PcRow> _pcs = new ObservableCollection<PcRow>();

        public ManagerWindow(string fullName)
        {
            InitializeComponent();
            _fullName = fullName;
            WelcomeText.Text = $"Менеджер: {fullName}";
            PcsGrid.ItemsSource = _pcs;
            ThemeManager.ApplyTheme(ThemeManager.IsDark);
            LoadPcs();
        }

        private void LoadPcs()
        {
            _pcs.Clear();
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                var cmd = conn.CreateCommand();
                cmd.CommandText = @"
                    SELECT p.PcId, p.PcName, p.CpuBrand, p.CpuModel, p.Gpu, p.RamGb, p.PricePerHour, p.IsBroken,
                           CASE
                               WHEN p.IsBroken = 1 THEN N'Сломан'
                               WHEN EXISTS (
                                   SELECT 1 FROM Bookings b
                                   WHERE b.PcId = p.PcId
                                     AND b.EndTime > SYSDATETIME()
                               ) THEN N'Забронирован'
                               ELSE N'Доступен'
                           END AS DisplayStatus
                    FROM Pcs p";
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        _pcs.Add(new PcRow
                        {
                            PcId = reader.GetInt32(0),
                            PcName = reader.GetString(1),
                            CpuBrand = reader.GetString(2),
                            CpuModel = reader.GetString(3),
                            Gpu = reader.GetString(4),
                            RamGb = reader.GetInt32(5),
                            PricePerHour = reader.GetDecimal(6),
                            IsBroken = reader.GetBoolean(7),
                            DisplayStatus = reader.GetString(8)
                        });
                    }
                }
            }
        }

        private void ProfileButton_Click(object sender, RoutedEventArgs e)
        {
            var profile = new ProfileWindow(_fullName, "Manager", "manager") { Owner = this };
            profile.ShowDialog();
        }

        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            var login = new LoginWindow();
            login.Show();
            this.Close();
        }

        private void MarkBroken_Click(object sender, RoutedEventArgs e)
        {
            if (!(PcsGrid.SelectedItem is PcRow pc))
            {
                MessageBox.Show("Выберите ПК.");
                return;
            }

            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                var cmd = conn.CreateCommand();
                cmd.CommandText = "UPDATE Pcs SET IsBroken = 1 WHERE PcId = @id";
                cmd.Parameters.AddWithValue("@id", pc.PcId);
                cmd.ExecuteNonQuery();
            }

            LoadPcs();
        }

        private void MarkFixed_Click(object sender, RoutedEventArgs e)
        {
            if (!(PcsGrid.SelectedItem is PcRow pc))
            {
                MessageBox.Show("Выберите ПК.");
                return;
            }

            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                var cmd = conn.CreateCommand();
                cmd.CommandText = "UPDATE Pcs SET IsBroken = 0 WHERE PcId = @id";
                cmd.Parameters.AddWithValue("@id", pc.PcId);
                cmd.ExecuteNonQuery();
            }

            LoadPcs();
        }
        private void RefreshButton_Click(object sender, RoutedEventArgs e)
        {
            LoadPcs();
        }
    }
}