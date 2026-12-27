using System;
using System.Collections.ObjectModel;
using System.Windows;

namespace ComputerClubApp
{
    public partial class MyBookingsWindow : Window
    {
        private int _userId;
        private ObservableCollection<BookingRow> _bookings = new ObservableCollection<BookingRow>();

        public MyBookingsWindow(int userId)
        {
            InitializeComponent();
            _userId = userId;
            BookingsGrid.ItemsSource = _bookings;
            ThemeManager.ApplyTheme(ThemeManager.IsDark);
            LoadBookings();
        }

        private void LoadBookings()
        {
            _bookings.Clear();
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                var cmd = conn.CreateCommand();
                cmd.CommandText = @"
                    SELECT b.BookingId, p.PcName, b.StartTime, b.EndTime, b.TotalCost
                    FROM Bookings b
                    JOIN Pcs p ON p.PcId = b.PcId
                    WHERE b.UserId = @uid
                    ORDER BY b.StartTime DESC";
                cmd.Parameters.AddWithValue("@uid", _userId);
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        _bookings.Add(new BookingRow
                        {
                            BookingId = reader.GetInt32(0),
                            PcName = reader.GetString(1),
                            StartTime = reader.GetDateTime(2),
                            EndTime = reader.GetDateTime(3),
                            TotalCost = reader.GetDecimal(4)
                        });
                    }
                }
            }
        }

        private void CancelBooking_Click(object sender, RoutedEventArgs e)
        {
            if (!(BookingsGrid.SelectedItem is BookingRow booking))
            {
                MessageBox.Show("Выберите бронь для снятия.");
                return;
            }

            var result = MessageBox.Show(
                $"Снять бронь на ПК {booking.PcName}?\n" +
                $"Время: {booking.StartTime:dd.MM.yyyy HH:mm} — {booking.EndTime:dd.MM.yyyy HH:mm}",
                "Подтверждение",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result != MessageBoxResult.Yes)
                return;

            try
            {
                using (var conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    var cmd = conn.CreateCommand();
                    cmd.CommandText = "DELETE FROM Bookings WHERE BookingId = @id AND UserId = @uid";
                    cmd.Parameters.AddWithValue("@id", booking.BookingId);
                    cmd.Parameters.AddWithValue("@uid", _userId);
                    int affected = cmd.ExecuteNonQuery();

                    if (affected == 0)
                    {
                        MessageBox.Show("Бронь не найдена или не принадлежит вам.");
                        return;
                    }
                }

                LoadBookings();
                MessageBox.Show("Бронь снята.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при снятии брони: " + ex.Message);
            }
        }
    }

    public class BookingRow
    {
        public int BookingId { get; set; }
        public string PcName { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public decimal TotalCost { get; set; }
    }
}