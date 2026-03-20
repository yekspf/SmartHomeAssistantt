using Microsoft.Data.SqlClient;
using SmartHomeAssistant.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartHomeAssistant.Repositories
{
    public class ShoppingItemRepository
    {
        private readonly string _connectionString;

        public ShoppingItemRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        
        public async Task<List<ShoppingItem>> GetAllItemsAsync()
        {
            var items = new List<ShoppingItem>();

            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                var command = new SqlCommand(
                    "SELECT Id, Name, Category, IsBought FROM ShoppingItems ORDER BY IsBought, Name",
                    connection);

                using (var reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        items.Add(new ShoppingItem
                        {
                            Id = reader.GetInt32(0),
                            Name = reader.GetString(1),
                            Category = reader.IsDBNull(2) ? null : reader.GetString(2),
                            IsBought = reader.GetBoolean(3)
                        });
                    }
                }
            }

            return items;
        }
        public async Task<ShoppingItem> GetItemByIdAsync(int id)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                var command = new SqlCommand(
                    "SELECT Id, Name, Category, IsBought FROM ShoppingItems WHERE Id = @Id",
                    connection);
                command.Parameters.AddWithValue("@Id", id);

                using (var reader = await command.ExecuteReaderAsync())
                {
                    if (await reader.ReadAsync())
                    {
                        return new ShoppingItem
                        {
                            Id = reader.GetInt32(0),
                            Name = reader.GetString(1),
                            Category = reader.IsDBNull(2) ? null : reader.GetString(2),
                            IsBought = reader.GetBoolean(3)
                        };
                    }
                }
            }

            return null;
        }
        public async Task<List<ShoppingItem>> GetUnboughtItemsAsync()
        {
            var items = new List<ShoppingItem>();

            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                var command = new SqlCommand(
                    "SELECT Id, Name, Category, IsBought FROM ShoppingItems WHERE IsBought = 0 ORDER BY Name",
                    connection);

                using (var reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        items.Add(new ShoppingItem
                        {
                            Id = reader.GetInt32(0),
                            Name = reader.GetString(1),
                            Category = reader.IsDBNull(2) ? null : reader.GetString(2),
                            IsBought = reader.GetBoolean(3)
                        });
                    }
                }
            }

            return items;
        }
        public async Task<List<ShoppingItem>> GetBoughtItemsAsync()
        {
            var items = new List<ShoppingItem>();

            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                var command = new SqlCommand(
                    "SELECT Id, Name, Category, IsBought FROM ShoppingItems WHERE IsBought = 1 ORDER BY Name",
                    connection);

                using (var reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        items.Add(new ShoppingItem
                        {
                            Id = reader.GetInt32(0),
                            Name = reader.GetString(1),
                            Category = reader.IsDBNull(2) ? null : reader.GetString(2),
                            IsBought = reader.GetBoolean(3)
                        });
                    }
                }
            }

            return items;
        }
        public async Task<List<ShoppingItem>> GetItemsByCategoryAsync(string category)
        {
            var items = new List<ShoppingItem>();

            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                var command = new SqlCommand(
                    "SELECT Id, Name, Category, IsBought FROM ShoppingItems WHERE Category = @Category ORDER BY Name",
                    connection);
                command.Parameters.AddWithValue("@Category", category);

                using (var reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        items.Add(new ShoppingItem
                        {
                            Id = reader.GetInt32(0),
                            Name = reader.GetString(1),
                            Category = reader.IsDBNull(2) ? null : reader.GetString(2),
                            IsBought = reader.GetBoolean(3)
                        });
                    }
                }
            }

            return items;
        }
        public async Task<int> AddItemAsync(ShoppingItem item)
        {
            const string sql = @"
                INSERT INTO ShoppingItems (Name, Category, IsBought)
                VALUES (@Name, @Category, @IsBought);
                SELECT SCOPE_IDENTITY();";

            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                var command = new SqlCommand(sql, connection);
                command.Parameters.AddWithValue("@Name", item.Name);
                command.Parameters.AddWithValue("@Category", (object)item.Category ?? DBNull.Value);
                command.Parameters.AddWithValue("@IsBought", item.IsBought);

                var newId = await command.ExecuteScalarAsync();
                return Convert.ToInt32(newId);
            }
        }
        public async Task UpdateItemAsync(ShoppingItem item)
        {
            const string sql = @"
                UPDATE ShoppingItems 
                SET Name = @Name, 
                    Category = @Category, 
                    IsBought = @IsBought
                WHERE Id = @Id";

            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                var command = new SqlCommand(sql, connection);
                command.Parameters.AddWithValue("@Name", item.Name);
                command.Parameters.AddWithValue("@Category", (object)item.Category ?? DBNull.Value);
                command.Parameters.AddWithValue("@IsBought", item.IsBought);
                command.Parameters.AddWithValue("@Id", item.Id);

                await command.ExecuteNonQueryAsync();
            }
        }
        public async Task UpdateItemStatusAsync(int id, bool isBought)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                var command = new SqlCommand(
                    "UPDATE ShoppingItems SET IsBought = @IsBought WHERE Id = @Id",
                    connection);
                command.Parameters.AddWithValue("@IsBought", isBought);
                command.Parameters.AddWithValue("@Id", id);
                await command.ExecuteNonQueryAsync();
            }
        }
        public async Task DeleteItemAsync(int id)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                var command = new SqlCommand(
                    "DELETE FROM ShoppingItems WHERE Id = @Id",
                    connection);
                command.Parameters.AddWithValue("@Id", id);
                await command.ExecuteNonQueryAsync();
            }
        }
        public async Task<int> GetItemsCountAsync()
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                var command = new SqlCommand("SELECT COUNT(*) FROM ShoppingItems", connection);
                var count = await command.ExecuteScalarAsync();
                return Convert.ToInt32(count);
            }
        }

    }
}
