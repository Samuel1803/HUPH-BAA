using Quartz;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Master.Scheduler
{
    public class FilesMaintenance : IJob   //delete before 30 days csv files
    {
        
        public Task Execute(IJobExecutionContext context)
        {
            //string folderPath = ConfigurationManager.AppSettings["LogFilePath"];
            string folderPath = @"C:\\Users\\MuthuSelvamE\\Documents\\oldfiles";
            FilesMaintenance.DeleteOldCsvFiles(folderPath);
            return Task.CompletedTask;
        }
        public static void DeleteOldCsvFiles(string folderPath)
        {
            if (!Directory.Exists(folderPath))
            {
                Console.WriteLine($"CSV folder not found: {folderPath}");
                return;
            }
            foreach (var file in Directory.GetFiles(folderPath, "*.xlsx", SearchOption.AllDirectories))
            {
                try
                {
                    DateTime currenttime = DateTime.Now.Date;
                    var retention_date = currenttime.AddDays(-(int.Parse(ConfigurationManager.AppSettings["RetentionDays"])));
                    DateTime lastModified = File.GetLastWriteTime(file);
                    if (lastModified <= retention_date)
                    {
                        File.Delete(file);
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error deleting {file}: {ex.Message}");
                }
            }

        }
    }
}
