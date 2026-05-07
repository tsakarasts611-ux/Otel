using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using OtelKiralamaOtomasyonu.Models;

namespace OtelKiralamaOtomasyonu.Services
{
    public class CustomerService
    {
        private readonly DatabaseConnection _dbConnection = new DatabaseConnection();

        public List<Customer> GetAllCustomers()
        {
            List<Customer> customers = new List<Customer>();

            try
            {
                using (MySqlConnection conn = _dbConnection.GetConnection())
                {
                    conn.Open();
                    string query = "SELECT * FROM Customers ORDER BY FirstName;";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                customers.Add(new Customer
                                {
                                    CustomerID = (int)reader["CustomerID"],
                                    FirstName = reader["FirstName"].ToString(),
                                    LastName = reader["LastName"].ToString(),
                                    Email = reader["Email"].ToString(),
                                    Phone = reader["Phone"].ToString(),
                                    Address = reader["Address"].ToString()
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Müşteriler alınamadı: {ex.Message}");
            }

            return customers;
        }

        public void AddCustomer(Customer customer)
        {
            try
            {
                using (MySqlConnection conn = _dbConnection.GetConnection())
                {
                    conn.Open();
                    string query = @"INSERT INTO Customers (FirstName, LastName, Email, Phone, Address) 
                                    VALUES (@firstName, @lastName, @email, @phone, @address);";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@firstName", customer.FirstName);
                        cmd.Parameters.AddWithValue("@lastName", customer.LastName);
                        cmd.Parameters.AddWithValue("@email", customer.Email ?? "");
                        cmd.Parameters.AddWithValue("@phone", customer.Phone ?? "");
                        cmd.Parameters.AddWithValue("@address", customer.Address ?? "");
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Müşteri eklenemedi: {ex.Message}");
            }
        }

        public void UpdateCustomer(Customer customer)
        {
            try
            {
                using (MySqlConnection conn = _dbConnection.GetConnection())
                {
                    conn.Open();
                    string query = @"UPDATE Customers SET FirstName=@firstName, LastName=@lastName, Email=@email, Phone=@phone, Address=@address 
                                    WHERE CustomerID=@customerID;";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@firstName", customer.FirstName);
                        cmd.Parameters.AddWithValue("@lastName", customer.LastName);
                        cmd.Parameters.AddWithValue("@email", customer.Email ?? "");
                        cmd.Parameters.AddWithValue("@phone", customer.Phone ?? "");
                        cmd.Parameters.AddWithValue("@address", customer.Address ?? "");
                        cmd.Parameters.AddWithValue("@customerID", customer.CustomerID);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Müşteri güncellenemedi: {ex.Message}");
            }
        }

        public void DeleteCustomer(int customerID)
        {
            try
            {
                using (MySqlConnection conn = _dbConnection.GetConnection())
                {
                    conn.Open();
                    string query = "DELETE FROM Customers WHERE CustomerID=@customerID;";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@customerID", customerID);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Müşteri silinemedi: {ex.Message}");
            }
        }

        public List<Customer> SearchCustomers(string keyword)
        {
            List<Customer> customers = new List<Customer>();

            try
            {
                using (MySqlConnection conn = _dbConnection.GetConnection())
                {
                    conn.Open();
                    string query = @"SELECT * FROM Customers WHERE FirstName LIKE @keyword OR LastName LIKE @keyword OR Email LIKE @keyword;";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@keyword", $"%{keyword}%");
                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                customers.Add(new Customer
                                {
                                    CustomerID = (int)reader["CustomerID"],
                                    FirstName = reader["FirstName"].ToString(),
                                    LastName = reader["LastName"].ToString(),
                                    Email = reader["Email"].ToString(),
                                    Phone = reader["Phone"].ToString(),
                                    Address = reader["Address"].ToString()
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Arama yapılamadı: {ex.Message}");
            }

            return customers;
        }
    }
}