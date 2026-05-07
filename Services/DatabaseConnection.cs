using System;
using System.Data;
using MySql.Data.MySqlClient;

namespace OtelKiralamaOtomasyonu.Services
{
    public class DatabaseConnection
    {
        private readonly string _connectionString = "Server=localhost;Database=otel_db;Uid=root;Pwd=;";

        public MySqlConnection GetConnection()
        {
            return new MySqlConnection(_connectionString);
        }

        public void InitializeDatabase()
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection("Server=localhost;Uid=root;Pwd=;"))
                {
                    conn.Open();
                    using (MySqlCommand cmd = conn.CreateCommand())
                    {
                        cmd.CommandText = "CREATE DATABASE IF NOT EXISTS otel_db;";
                        cmd.ExecuteNonQuery();
                    }
                }

                using (MySqlConnection conn = GetConnection())
                {
                    conn.Open();
                    CreateTables(conn);
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Veritabanı başlatılamadı: {ex.Message}");
            }
        }

        private void CreateTables(MySqlConnection conn)
        {
            // Customers Tablosu
            string customersTable = @"
                CREATE TABLE IF NOT EXISTS Customers (
                    CustomerID INT PRIMARY KEY AUTO_INCREMENT,
                    FirstName VARCHAR(50) NOT NULL,
                    LastName VARCHAR(50) NOT NULL,
                    Email VARCHAR(100),
                    Phone VARCHAR(20),
                    Address VARCHAR(200)
                );";

            // Rooms Tablosu
            string roomsTable = @"
                CREATE TABLE IF NOT EXISTS Rooms (
                    RoomID INT PRIMARY KEY AUTO_INCREMENT,
                    RoomNumber VARCHAR(10) NOT NULL UNIQUE,
                    RoomType INT NOT NULL,
                    Capacity INT NOT NULL,
                    PricePerNight DECIMAL(10, 2) NOT NULL,
                    Status VARCHAR(20) NOT NULL DEFAULT 'Müsait'
                );";

            // Reservations Tablosu
            string reservationsTable = @"
                CREATE TABLE IF NOT EXISTS Reservations (
                    ReservationID INT PRIMARY KEY AUTO_INCREMENT,
                    CustomerID INT NOT NULL,
                    RoomID INT NOT NULL,
                    CheckInDate DATE NOT NULL,
                    CheckOutDate DATE NOT NULL,
                    TotalPrice DECIMAL(10, 2) NOT NULL,
                    Status VARCHAR(20) NOT NULL DEFAULT 'Active',
                    CreatedAt TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
                    FOREIGN KEY (CustomerID) REFERENCES Customers(CustomerID) ON DELETE CASCADE,
                    FOREIGN KEY (RoomID) REFERENCES Rooms(RoomID) ON DELETE CASCADE
                );";

            using (MySqlCommand cmd = conn.CreateCommand())
            {
                cmd.CommandText = customersTable;
                cmd.ExecuteNonQuery();
            }

            using (MySqlCommand cmd = conn.CreateCommand())
            {
                cmd.CommandText = roomsTable;
                cmd.ExecuteNonQuery();
            }

            using (MySqlCommand cmd = conn.CreateCommand())
            {
                cmd.CommandText = reservationsTable;
                cmd.ExecuteNonQuery();
            }
        }
    }
}