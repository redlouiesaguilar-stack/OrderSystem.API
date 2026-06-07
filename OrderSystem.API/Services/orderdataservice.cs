using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using OrderSystem.API.Models;
namespace OrderSystem.API.Services
{
    public class orderdataservice
    {
        private readonly string _connectionString;

        public orderdataservice(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
        }

       
        public void Add(Order order)
        {
            const string query = "INSERT INTO Orders (ItemName, OrderStatus) VALUES (@name, @status);";

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@name", order.Name);
                    cmd.Parameters.AddWithValue("@status", order.Status);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }

        
        public List<Order> GetAll()
        {
            var orders = new List<Order>();
            const string query = "SELECT OrderId, ItemName, OrderStatus FROM Orders;";

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    conn.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            orders.Add(new Order
                            {
                                OrderId = Convert.ToInt32(reader["OrderId"]),
                                Name = reader["ItemName"].ToString() ?? string.Empty,
                                Status = reader["OrderStatus"].ToString() ?? string.Empty
                            });
                        }
                    }
                }
            }
            return orders;
        }

        public bool UpdateStatus(int id, string newStatus)
        {
            const string query = "UPDATE Orders SET OrderStatus = @status WHERE OrderId = @id;";

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.Parameters.AddWithValue("@status", newStatus);

                    conn.Open();
                    int rowsAffected = cmd.ExecuteNonQuery();
                    return rowsAffected > 0;
                }
            }
        }

        
        public bool Delete(int id)
        {
            const string query = "DELETE FROM Orders WHERE OrderId = @id;";

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);

                    conn.Open();
                    int rowsAffected = cmd.ExecuteNonQuery();
                    return rowsAffected > 0;
                }
            }
        }
    }
}