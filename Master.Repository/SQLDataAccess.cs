using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Master.Repository
{
    public class SQLDataAccess : IDataAccess
    {
        private string _connectionString;

        private static SQLDataAccess instance = null;
        public static SQLDataAccess GetInstance(string connectionString)
        {
            if (instance == null)
            {
                instance = new SQLDataAccess(connectionString);
            }
            return instance;
        }

        public SQLDataAccess(string connectionString) 
        {
            _connectionString = connectionString;
        }

        public List<HealthRecord> GetMachineHealthData(DateTime startDate, DateTime endDate, string shift)
        {
            List<HealthRecord> healthData = new List<HealthRecord>();

            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                using (SqlCommand cmd = new SqlCommand("GetMachineHealthByDateShift", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@StartDate", startDate.Date);
                    cmd.Parameters.AddWithValue("@EndDate", endDate.Date);
                    cmd.Parameters.AddWithValue("@Shift", (string.IsNullOrWhiteSpace(shift) || shift == "All") ? (object)DBNull.Value : shift.Trim());

                    conn.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            healthData.Add(new HealthRecord
                            {
                                Id = reader.GetInt32(0),
                                LoggedDateTime = reader.GetDateTime(1),
                                Category = reader.GetString(2),
                                StartTime = reader.GetDateTime(3),
                                EndTime = reader.GetDateTime(4),
                                TotalTime = reader.GetString(5),
                                Shift = reader.GetString(6),
                            });
                        }

                    }
                }
            }
            catch (Exception ex)
            {

            }

            return healthData;
        }

        public void InsertOEEData(string category, DateTime startTime, DateTime endTime, double duration)
        {
            try
            {
                string query = @"INSERT INTO OEE 
                         (DateTime, Cat, StartTime, EndTime, TotalTime, Shift) 
                         VALUES (@DateTime, @Cat, @StartTime, @EndTime, @TotalTime, @Shift)";

                using (SqlConnection connection = new SqlConnection(_connectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@DateTime", DateTime.Now.ToString("yyyy-MM-dd"));
                    command.Parameters.AddWithValue("@Cat", category);
                    command.Parameters.AddWithValue("@StartTime", startTime.ToString("yyyy-MM-dd HH:mm:ss"));
                    command.Parameters.AddWithValue("@EndTime", endTime.ToString("yyyy-MM-dd HH:mm:ss"));
                    command.Parameters.AddWithValue("@TotalTime", Math.Round(duration, 2));
                    //command.Parameters.AddWithValue("@Shift", GlobalClass.CurrentShift);

                    connection.Open();
                    command.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                //_logger.Error(ex, $"Error inserting {category} data into OEE table.");
            }
        }
    }
}
