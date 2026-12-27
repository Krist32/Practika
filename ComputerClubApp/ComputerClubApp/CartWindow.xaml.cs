using System;
using System.Data.SqlClient;
using System.Windows;
using System.Windows.Controls;

namespace ComputerClubApp
{
    public partial class CartWindow : Window
    {
        private int _userId;

        public CartWindow(int userId)
        {
            InitializeComponent();
            _userId = userId;
            CartList.ItemsSource = ClientWindow.Cart;
            ThemeManager.ApplyTheme(ThemeManager.IsDark);
            InitTimeCombos();
            BookingDate.SelectedDate = DateTime.Today;
        }

        private void InitTimeCombos()
        {
            StartTimeCombo.Items.Clear();
            EndTimeCombo.Items.Clear();

            for (int hour = 0; hour < 24; hour++)
            {
                for (int minute = 0; minute < 60; minute += 30)
                {
                    string t = $"{hour:00}:{minute:00}";
                    StartTimeCombo.Items.Add(t);
                    EndTimeCombo.Items.Add(t);
                }
            }

            StartTimeCombo.SelectedIndex = 20; // 10:00
            EndTimeCombo.SelectedIndex = 22;   // 11:00
        }

        private void RemoveFromCart_Click(object sender, RoutedEventArgs e)
        {
            if (!(CartList.SelectedItem is PcRow pc))
            {
                MessageBox.Show("Выберите ПК в корзине для удаления.");
                return;
            }

            ClientWindow.Cart.Remove(pc);
        }

        private void BookCart_Click(object sender, RoutedEventArgs e)
        {
            if (ClientWindow.Cart.Count == 0)
            {
                MessageBox.Show("Корзина пуста. Добавьте ПК.");
                return;
            }

            if (!BookingDate.SelectedDate.HasValue)
            {
                MessageBox.Show("Выберите дату бронирования.");
                return;
            }

            if (!TimeSpan.TryParse(StartTimeCombo.SelectedItem?.ToString(), out TimeSpan startTime) ||
                !TimeSpan.TryParse(EndTimeCombo.SelectedItem?.ToString(), out TimeSpan endTime))
            {
                MessageBox.Show("Выберите время начала и окончания.");
                return;
            }

            DateTime start = BookingDate.SelectedDate.Value.Date + startTime;
            DateTime end = BookingDate.SelectedDate.Value.Date + endTime;

            if (end <= start)
            {
                MessageBox.Show("Время окончания должно быть позже времени начала.");
                return;
            }

            decimal hours = (decimal)(end - start).TotalHours;

            try
            {
                using (var conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();

                    // Проверка: ни один ПК из корзины не должен быть уже забронирован
                    foreach (var pc in ClientWindow.Cart)
                    {
                        var check = conn.CreateCommand();
                        check.CommandText = @"
                            SELECT COUNT(*) FROM Bookings
                            WHERE PcId = @pcid AND EndTime > SYSDATETIME()";
                        check.Parameters.AddWithValue("@pcid", pc.PcId);
                        int count = (int)check.ExecuteScalar();
                        if (count > 0)
                        {
                            MessageBox.Show($"ПК {pc.PcName} уже забронирован. Уберите его из корзины.");
                            return;
                        }
                    }

                    // Вставка броней
                    foreach (var pc in ClientWindow.Cart)
                    {
                        decimal totalCost = Math.Round(hours * pc.PricePerHour, 2);

                        var cmd = conn.CreateCommand();
                        cmd.CommandText = @"
                            INSERT INTO Bookings (UserId, PcId, StartTime, EndTime, TotalCost)
                            VALUES (@uid, @pcid, @start, @end, @cost)";
                        cmd.Parameters.AddWithValue("@uid", _userId);
                        cmd.Parameters.AddWithValue("@pcid", pc.PcId);
                        cmd.Parameters.AddWithValue("@start", start);
                        cmd.Parameters.AddWithValue("@end", end);
                        cmd.Parameters.AddWithValue("@cost", totalCost);
                        cmd.ExecuteNonQuery();
                    }
                }

                ClientWindow.Cart.Clear();
                MessageBox.Show("Бронирование оформлено.");
                this.Close();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Ошибка бронирования: " + ex.Message);
            }
        }
    }
}