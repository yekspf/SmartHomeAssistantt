using Microsoft.Data.SqlClient;
using SmartHomeAssistant.Models;
using System;
using System;
using System.Collections.Generic;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;



namespace SmartHomeAssistant.Repositories
{
    public class DeviceRepository
    {
        private readonly string _connectionString;

        public DeviceRepository(string connectionString)
        {
            _connectionString = connectionString;
        }
        public async Task<List<Device>> GetAllDevicesAsync()
        {
            var devices = new List<Device>();

            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                var command = new SqlCommand("SELECT Id, Name, Type, Status, IPAddress, Port FROM Devices", connection);

                using (var reader = await command.ExecuteReaderAsync()) 
                {
                    while (await reader.ReadAsync())
                    {
                        devices.Add(new Device
                        {
                            Id = reader.GetInt32(0),
                            Name = reader.GetString(1),
                            Type = reader.IsDBNull(2) ? null : reader.GetString(2),
                            Status = reader.GetBoolean(3),
                            IPAddress = reader.IsDBNull(4) ? null : reader.GetString(4),
                            Port = reader.IsDBNull(5) ? null : reader.GetInt32(5)
                        });
                    }
                }
            }

            return devices;
        }
        public async Task<int> AddDeviceAsync(Device device)
        {
            const string sql = @"
            INSERT INTO Devices (Name, Type, Status, IPAddress, Port)
            VALUES (@Name, @Type, @Status, @IPAddress, @Port);
            SELECT SCOPE_IDENTITY();";

            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                var command = new SqlCommand(sql, connection);
                command.Parameters.AddWithValue("@Name", device.Name);
                command.Parameters.AddWithValue("@Type", (object)device.Type ?? DBNull.Value);
                command.Parameters.AddWithValue("@Status", device.Status);
                command.Parameters.AddWithValue("@IPAddress", (object)device.IPAddress ?? DBNull.Value);
                command.Parameters.AddWithValue("@Port", (object)device.Port ?? DBNull.Value);

                var newId = await command.ExecuteScalarAsync(); 
                return Convert.ToInt32(newId);
            }
        }
        public async Task UpdateDeviceStatusAsync(int deviceId, bool status)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                var command = new SqlCommand("UPDATE Devices SET Status = @Status WHERE Id = @Id", connection);
                command.Parameters.AddWithValue("@Status", status);
                command.Parameters.AddWithValue("@Id", deviceId);
                await command.ExecuteNonQueryAsync();
            }
        }
        public async Task UpdateDeviceAsync(Device device)
        {
            const string sql = @"
                UPDATE Devices 
                SET Name = @Name, 
                    Type = @Type, 
                    Status = @Status, 
                    IPAddress = @IPAddress, 
                    Port = @Port
                WHERE Id = @Id";

            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                var command = new SqlCommand(sql, connection);
                command.Parameters.AddWithValue("@Name", device.Name);
                command.Parameters.AddWithValue("@Type", device.Type);
                command.Parameters.AddWithValue("@Status", device.Status);
                command.Parameters.AddWithValue("@IPAddress", (object)device.IPAddress ?? DBNull.Value);
                command.Parameters.AddWithValue("@Port", (object)device.Port ?? DBNull.Value);
                command.Parameters.AddWithValue("@Id", device.Id);

                await command.ExecuteNonQueryAsync();
            }
        }
        public async Task DeleteDeviceAsync(int deviceId)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                var command = new SqlCommand(
                    "DELETE FROM Devices WHERE Id = @Id",
                    connection);
                command.Parameters.AddWithValue("@Id", deviceId);
                await command.ExecuteNonQueryAsync();
            }
        }
        public async Task<int> GetDevicesCountAsync()
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                var command = new SqlCommand("SELECT COUNT(*) FROM Devices", connection);
                var count = await command.ExecuteScalarAsync();
                return Convert.ToInt32(count);
            }
        }
        public async Task<List<Device>> GetDevicesByTypeAsync(string deviceType)
        {
            var devices = new List<Device>();

            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                var command = new SqlCommand(
                    "SELECT Id, Name, Type, Status, IPAddress, Port FROM Devices WHERE Type = @Type",
                    connection);
                command.Parameters.AddWithValue("@Type", deviceType);

                using (var reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        devices.Add(new Device
                        {
                            Id = reader.GetInt32(0),
                            Name = reader.GetString(1),
                            Type = reader.GetString(2),
                            Status = reader.GetBoolean(3),
                            IPAddress = reader.IsDBNull(4) ? null : reader.GetString(4),
                            Port = reader.IsDBNull(5) ? (int?)null : reader.GetInt32(5)
                        });
                    }
                }
            }

            return devices;
        }

    }
}
