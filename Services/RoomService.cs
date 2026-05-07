using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using OtelKiralamaOtomasyonu.Models;

namespace OtelKiralamaOtomasyonu.Services
{
    public class RoomService
    {
        private readonly DatabaseConnection _dbConnection = new DatabaseConnection();

        public List<Room> GetAllRooms()
        {
            List<Room> rooms = new List<Room>();

            try
            {
                using (MySqlConnection conn = _dbConnection.GetConnection())
                {
                    conn.Open();
                    string query = "SELECT * FROM Rooms ORDER BY RoomNumber;";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                rooms.Add(new Room
                                {
                                    RoomID = (int)reader["RoomID"],
                                    RoomNumber = reader["RoomNumber"].ToString(),
                                    RoomType = (RoomType)reader.GetInt32("RoomType"),
                                    Capacity = (int)reader["Capacity"],
                                    PricePerNight = (decimal)reader["PricePerNight"],
                                    Status = Enum.Parse<RoomStatus>(reader["Status"].ToString())
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Odalar alınamadı: {ex.Message}");
            }

            return rooms;
        }

        public List<Room> GetAvailableRooms(DateTime checkIn, DateTime checkOut)
        {
            List<Room> availableRooms = new List<Room>();

            try
            {
                using (MySqlConnection conn = _dbConnection.GetConnection())
                {
                    conn.Open();
                    string query = @"SELECT DISTINCT r.* FROM Rooms r 
                                    WHERE r.Status = 'Müsait' 
                                    AND r.RoomID NOT IN (
                                        SELECT RoomID FROM Reservations 
                                        WHERE Status != 'Cancelled' 
                                        AND CheckInDate < @checkOut 
                                        AND CheckOutDate > @checkIn
                                    ) ORDER BY r.RoomNumber;";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@checkIn", checkIn);
                        cmd.Parameters.AddWithValue("@checkOut", checkOut);
                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                availableRooms.Add(new Room
                                {
                                    RoomID = (int)reader["RoomID"],
                                    RoomNumber = reader["RoomNumber"].ToString(),
                                    RoomType = (RoomType)reader.GetInt32("RoomType"),
                                    Capacity = (int)reader["Capacity"],
                                    PricePerNight = (decimal)reader["PricePerNight"],
                                    Status = Enum.Parse<RoomStatus>(reader["Status"].ToString())
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Müsait odalar alınamadı: {ex.Message}");
            }

            return availableRooms;
        }

        public void AddRoom(Room room)
        {
            try
            {
                using (MySqlConnection conn = _dbConnection.GetConnection())
                {
                    conn.Open();
                    string query = @"INSERT INTO Rooms (RoomNumber, RoomType, Capacity, PricePerNight, Status) 
                                    VALUES (@roomNumber, @roomType, @capacity, @price, @status);";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@roomNumber", room.RoomNumber);
                        cmd.Parameters.AddWithValue("@roomType", (int)room.RoomType);
                        cmd.Parameters.AddWithValue("@capacity", room.Capacity);
                        cmd.Parameters.AddWithValue("@price", room.PricePerNight);
                        cmd.Parameters.AddWithValue("@status", room.Status.ToString());
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Oda eklenemedi: {ex.Message}");
            }
        }

        public void UpdateRoom(Room room)
        {
            try
            {
                using (MySqlConnection conn = _dbConnection.GetConnection())
                {
                    conn.Open();
                    string query = @"UPDATE Rooms SET RoomNumber=@roomNumber, RoomType=@roomType, Capacity=@capacity, PricePerNight=@price, Status=@status 
                                    WHERE RoomID=@roomID;";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@roomNumber", room.RoomNumber);
                        cmd.Parameters.AddWithValue("@roomType", (int)room.RoomType);
                        cmd.Parameters.AddWithValue("@capacity", room.Capacity);
                        cmd.Parameters.AddWithValue("@price", room.PricePerNight);
                        cmd.Parameters.AddWithValue("@status", room.Status.ToString());
                        cmd.Parameters.AddWithValue("@roomID", room.RoomID);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Oda güncellenemedi: {ex.Message}");
            }
        }

        public void DeleteRoom(int roomID)
        {
            try
            {
                using (MySqlConnection conn = _dbConnection.GetConnection())
                {
                    conn.Open();
                    string query = "DELETE FROM Rooms WHERE RoomID=@roomID;";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@roomID", roomID);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Oda silinemedi: {ex.Message}");
            }
        }
    }
}