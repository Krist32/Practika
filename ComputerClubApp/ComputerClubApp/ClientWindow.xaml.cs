using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;

namespace ComputerClubApp
{
    public partial class ClientWindow : Window
    {
        private int _userId;
        private string _fullName;
        private ObservableCollection<PcRow> _pcs = new ObservableCollection<PcRow>();

        public static ObservableCollection<PcRow> Cart { get; private set; } = new ObservableCollection<PcRow>();

        public ClientWindow(int userId, string fullName)
        {
            InitializeComponent();
            _userId = userId;
            _fullName = fullName;
            WelcomeText.Text = $"Добро пожаловать, {fullName}";
            PcsGrid.ItemsSource = _pcs;
            ThemeManager.ApplyTheme(ThemeManager.IsDark);
            LoadPcs();
        }

        private void LoadPcs()
        {
            _pcs.Clear();
            string order = "";
            if (SortCombo.SelectedIndex == 1) order = " ORDER BY PricePerHour ASC";
            else if (SortCombo.SelectedIndex == 2) order = " ORDER BY PricePerHour DESC";

            string filter = "";
            if (CpuCombo.SelectedIndex == 1) filter = " WHERE CpuBrand = N'Intel'";
            else if (CpuCombo.SelectedIndex == 2) filter = " WHERE CpuBrand = N'AMD'";

            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                var cmd = conn.CreateCommand();
                cmd.CommandText = $@"
                    SELECT PcId, PcName, CpuBrand, CpuModel, Gpu, RamGb, PricePerHour, IsBroken,
                           CASE
                               WHEN IsBroken = 1 THEN N'Сломан'
                               WHEN EXISTS (
                                   SELECT 1 FROM Bookings b
                                   WHERE b.PcId = p.PcId
                                     AND b.EndTime > SYSDATETIME()
                               ) THEN N'Забронирован'
                               ELSE N'Доступен'
                           END AS DisplayStatus
                    FROM Pcs p
                    {filter}
                    {order}";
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

        private void SortCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (IsLoaded) LoadPcs();
        }

        private void ProfileButton_Click(object sender, RoutedEventArgs e)
        {
            var profile = new ProfileWindow(_fullName, "Client", "klementev") { Owner = this };
            profile.ShowDialog();
        }

        private void CartButton_Click(object sender, RoutedEventArgs e)
        {
            var cartWindow = new CartWindow(_userId) { Owner = this };
            cartWindow.ShowDialog();
            LoadPcs();
        }

        private void MyBookingsButton_Click(object sender, RoutedEventArgs e)
        {
            var bookingsWindow = new MyBookingsWindow(_userId) { Owner = this };
            bookingsWindow.ShowDialog();
            LoadPcs(); // обновить статусы после возможного снятия брони
        }

        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            Cart.Clear();
            var login = new LoginWindow();
            login.Show();
            this.Close();
        }

        private void AddToCart_Click(object sender, RoutedEventArgs e)
        {
            if (!(PcsGrid.SelectedItem is PcRow pc))
            {
                MessageBox.Show("Выберите ПК для добавления в корзину.");
                return;
            }

            if (pc.IsBroken)
            {
                MessageBox.Show("Этот ПК сломан и не может быть забронирован.");
                return;
            }

            if (pc.DisplayStatus == "Забронирован")
            {
                MessageBox.Show("Этот ПК уже забронирован (на текущее или будущее время).");
                return;
            }

            if (Cart.Contains(pc))
            {
                MessageBox.Show("Этот ПК уже в корзине.");
                return;
            }

            Cart.Add(pc);
            MessageBox.Show($"ПК {pc.PcName} добавлен в корзину.");
        }
        private void RefreshButton_Click(object sender, RoutedEventArgs e)
        {
            LoadPcs();
        }
    }

    public class PcRow
    {
        public int PcId { get; set; }
        public string PcName { get; set; }
        public string CpuBrand { get; set; }
        public string CpuModel { get; set; }
        public string Gpu { get; set; }
        public int RamGb { get; set; }
        public decimal PricePerHour { get; set; }
        public bool IsBroken { get; set; }
        public string DisplayStatus { get; set; }
    }
}