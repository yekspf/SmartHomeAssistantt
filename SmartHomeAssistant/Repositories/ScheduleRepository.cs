using Microsoft.Data.SqlClient;
using SmartHomeAssistant.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartHomeAssistant.Repositories
{
    public class ScheduleRepository
    {
        private readonly string _connectionString;

        public ScheduleRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

       
        public async Task<List<Schedule>> GetAllSchedulesAsync()
        {
            var schedules = new List<Schedule>();

            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                var command = new SqlCommand(
                    "SELECT Id, TaskName, Time, DaysOfWeek, DeviceActionJson FROM Schedules ORDER BY Time",
                    connection);

                using (var reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        schedules.Add(new Schedule
                        {
                            Id = reader.GetInt32(0),
                            TaskName = reader.GetString(1),
                            Time = reader.GetTimeSpan(2),
                            DaysOfWeek = reader.IsDBNull(3) ? null : reader.GetString(3),
                            DeviceAction = reader.IsDBNull(4) ? null : reader.GetString(4)
                        });
                    }
                }
            }

            return schedules;
        }
        public async Task<Schedule> GetScheduleByIdAsync(int id)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                var command = new SqlCommand(
                    "SELECT Id, TaskName, Time, DaysOfWeek, DeviceActionJson FROM Schedules WHERE Id = @Id",
                    connection);
                command.Parameters.AddWithValue("@Id", id);

                using (var reader = await command.ExecuteReaderAsync())
                {
                    if (await reader.ReadAsync())
                    {
                        return new Schedule
                        {
                            Id = reader.GetInt32(0),
                            TaskName = reader.GetString(1),
                            Time = reader.GetTimeSpan(2),
                            DaysOfWeek = reader.IsDBNull(3) ? null : reader.GetString(3),
                            DeviceAction = reader.IsDBNull(4) ? null : reader.GetString(4)
                        };
                    }
                }
            }

            return null;
        }
        public async Task<List<Schedule>> GetSchedulesByTimeAsync(TimeSpan time)
        {
            var schedules = new List<Schedule>();

            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                var command = new SqlCommand(
                    "SELECT Id, TaskName, Time, DaysOfWeek, DeviceActionJson FROM Schedules WHERE Time = @Time",
                    connection);
                command.Parameters.AddWithValue("@Time", time);

                using (var reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        schedules.Add(new Schedule
                        {
                            Id = reader.GetInt32(0),
                            TaskName = reader.GetString(1),
                            Time = reader.GetTimeSpan(2),
                            DaysOfWeek = reader.IsDBNull(3) ? null : reader.GetString(3),
                            DeviceAction = reader.IsDBNull(4) ? null : reader.GetString(4)
                        });
                    }
                }
            }

            return schedules;
        }
        public async Task<List<Schedule>> GetSchedulesByDayOfWeekAsync(string dayOfWeek)
        {
            var schedules = new List<Schedule>();

            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                var command = new SqlCommand(
                    "SELECT Id, TaskName, Time, DaysOfWeek, DeviceActionJson FROM Schedules WHERE DaysOfWeek LIKE @DayPattern",
                    connection);
                command.Parameters.AddWithValue("@DayPattern", $"%{dayOfWeek}%");

                using (var reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        schedules.Add(new Schedule
                        {
                            Id = reader.GetInt32(0),
                            TaskName = reader.GetString(1),
                            Time = reader.GetTimeSpan(2),
                            DaysOfWeek = reader.IsDBNull(3) ? null : reader.GetString(3),
                            DeviceAction = reader.IsDBNull(4) ? null : reader.GetString(4)
                        });
                    }
                }
            }

            return schedules;
        }
        public async Task<int> AddScheduleAsync(Schedule schedule)
        {
            const string sql = @"
                INSERT INTO Schedules (TaskName, Time, DaysOfWeek, DeviceActionJson)
                VALUES (@TaskName, @Time, @DaysOfWeek, @DeviceActionJson);
                SELECT SCOPE_IDENTITY();";

            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                var command = new SqlCommand(sql, connection);
                command.Parameters.AddWithValue("@TaskName", schedule.TaskName);
                command.Parameters.AddWithValue("@Time", schedule.Time);
                command.Parameters.AddWithValue("@DaysOfWeek", (object)schedule.DaysOfWeek ?? DBNull.Value);
                command.Parameters.AddWithValue("@DeviceActionJson", (object)schedule.DeviceAction ?? DBNull.Value);

                var newId = await command.ExecuteScalarAsync();
                return Convert.ToInt32(newId);
            }
        }
        public async Task DeleteScheduleAsync(int id)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                var command = new SqlCommand(
                    "DELETE FROM Schedules WHERE Id = @Id",
                    connection);
                command.Parameters.AddWithValue("@Id", id);
                await command.ExecuteNonQueryAsync();
            }
        }
    }
}
