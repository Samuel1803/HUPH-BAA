using Quartz;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Master.Scheduler
{
    public class DataMaintenance : IJob  //need to develop
    {
        //private readonly string connectionString;

        ////public DataMaintenance(string connectionString)
        ////{
        ////    this.connectionString = connectionString;
        ////}   

        public Task Execute(IJobExecutionContext context)
        {
            
            return Task.CompletedTask;
        }

        public void DeleteOldData()
        {
            //try
            //{
            //    using (SqlConnection conn = new SqlConnection(connectionString))
            //    {
            //        conn.Open();

            //        // Example: delete alarm data older than 30 days
            //        string query = "DELETE FROM AlarmData WHERE CreatedAt < DATEADD(day, -30, GETDATE())";

            //        using (SqlCommand cmd = new SqlCommand(query, conn))
            //        {
            //            int rows = cmd.ExecuteNonQuery();
            //            Console.WriteLine($"Deleted {rows} rows from AlarmData");
            //        }
            //    }
            //}
            //catch (Exception ex)
            //{
            //    Console.WriteLine("SQL deletion error: " + ex.Message);
            //}
            Console.WriteLine("Run DataMaintenance..");
        }
    }

}

