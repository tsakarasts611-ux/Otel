using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using OtelKiralamaOtomasyonu.Models;

namespace OtelKiralamaOtomasyonu.Services
{
    public class ReservationService
    {
        private readonly DatabaseConnection _dbConnection = new DatabaseConnection();

        public List<Reservation> GetAllReservations()
        {
            List<Reservation> reservations = new List<Reservation>();

            try
            {
                using (MySqlConnection conn = _dbConnection.GetConnection())
                {
                    conn.Open();
                    string query = "SELECT * FROM Reservations ORDER BY CheckInDate DESC;";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                reservations.Add(new Reservation
                                {
                                    ReservationID = (int)reader["ReservationID"],
                                    CustomerID = (int)reader["CustomerID"],
                                    RoomID = (int)reader["RoomID"],
                                    CheckInDate = (DateTime)reader["CheckInDate"],
                                    CheckOutDate = (DateTime)reader["CheckOutDate"],
                                    TotalPrice = (decimal)reader["TotalPrice"],
                                    CreatedAt = (DateTime)reader["CreatedAt"],
                                    Status = Enum.Parse<ReservationStatus>(reader["Status"].ToString())
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Rezervasyonlar alınamadı: {ex.Message}");
            }

            return reservations;
        }

        public void AddReservation(Reservation reservation)
        {
            try
            {
                using (MySqlConnection conn = _dbConnection.GetConnection())
                {
                    conn.Open();
                    string query = @"INSERT INTO Reservations (CustomerID, RoomID, CheckInDate, CheckOutDate, TotalPrice, Status) 
                                    VALUES (@customerID, @roomID, @checkIn, @checkOut, @totalPrice, @status);";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@customerID", reservation.CustomerID);
                        cmd.Parameters.AddWithValue("@roomID", reservation.RoomID);
                        cmd.Parameters.AddWithValue("@checkIn", reservation.CheckInDate);
                        cmd.Parameters.AddWithValue("@checkOut", reservation.CheckOutDate);
                        cmd.Parameters.AddWithValue("@totalPrice", reservation.TotalPrice);
                        cmd.Parameters.AddWithValue("@status", reservation.Status.ToString());
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Rezervasyon eklenemedi: {ex.Message}");
            }
        }

        public void UpdateReservation(Reservation reservation)
        {
            try
            {
                using (MySqlConnection conn = _dbConnection.GetConnection())
                {
                    conn.Open();
                    string query = @"UPDATE Reservations SET CustomerID=@customerID, RoomID=@roomID, CheckInDate=@checkIn, CheckOutDate=@checkOut, TotalPrice=@totalPrice, Status=@status 
                                    WHERE ReservationID=@reservationID;";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@customerID", reservation.CustomerID);
                        cmd.Parameters.AddWithValue("@roomID", reservation.RoomID);
                        cmd.Parameters.AddWithValue("@checkIn", reservation.CheckInDate);
                        cmd.Parameters.AddWithValue("@checkOut", reservation.CheckOutDate);
                        cmd.Parameters.AddWithValue("@totalPrice", reservation.TotalPrice);
                        cmd.Parameters.AddWithValue("@status", reservation.Status.ToString());
                        cmd.Parameters.AddWithValue("@reservationID", reservation.ReservationID);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Rezervasyon güncellenemedi: {ex.Message}");
            }
        }

        public void CancelReservation(int reservationID)
        {
            try
            {
                using (MySqlConnection conn = _dbConnection.GetConnection())
                {
                    conn.Open();
                    string query = "UPDATE Reservations SET Status='Cancelled' WHERE ReservationID=@reservationID;";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@reservationID", reservationID);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Rezervasyon iptal edilemedi: {ex.Message}");
            }
        }

        public bool IsRoomAvailable(int roomID, DateTime checkIn, DateTime checkOut, int excludeReservationID = 0)
        {
            try
            {
                using (MySqlConnection conn = _dbConnection.GetConnection())
                {
                    conn.Open();
                    string query = @"SELECT COUNT(*) FROM Reservations 
                                    WHERE RoomID=@roomID 
                                    AND Status != 'Cancelled' 
                                    AND CheckInDate < @checkOut 
                                    AND CheckOutDate > @checkIn 
                                    AND ReservationID != @excludeID;";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@roomID", roomID);
                        cmd.Parameters.AddWithValue("@checkIn", checkIn);
                        cmd.Parameters.AddWithValue("@checkOut", checkOut);
                        cmd.Parameters.AddWithValue("@excludeID", excludeReservationID);
                        int count = (int)cmd.ExecuteScalar();
                        return count == 0;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Oda mevcudiyeti kontrol edilemedi: {ex.Message}");
            }
        }
    }
}