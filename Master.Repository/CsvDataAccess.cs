using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Master.Repository
{
    public class CsvDataAccess : IDataAccess
    {
        private string _dataAccessPath;

        private static CsvDataAccess instance = null;
        public static CsvDataAccess GetInstance(string dataAccessPath)
        {
            if (instance == null)
            {
                instance = new CsvDataAccess(dataAccessPath);
            }
            return instance;
        }
        public CsvDataAccess(string dataAccessPath)
        {
            _dataAccessPath = dataAccessPath;
        }
        public static void AuditLog(string mode, string username, string action, DateTime actiontime, string logfilepath)
        {
            var sb = new StringBuilder();
            sb.AppendLine(string.Join(",",
                mode,
                username,
                action,
                actiontime));
            if (!File.Exists(logfilepath))
            {
                File.WriteAllText(logfilepath, "Mode,Username,Action,Action Time\n");
            }
            File.AppendAllText(logfilepath, sb.ToString());
        }
        public static void LogCsvChanges(DataTable oldDt, DataTable newDt, string username, string mode, string fileName, string logFilePath)
        {
            var sb = new StringBuilder();

            for (int i = 0; i < newDt.Rows.Count; i++)
            {
                for (int j = 0; j < newDt.Columns.Count; j++)
                {
                    string oldValue = oldDt.Rows[i][j].ToString();
                    string newValue = newDt.Rows[i][j].ToString();

                    if (oldValue != newValue)
                    {
                        sb.AppendLine(string.Join(",",
                            mode,
                            username,
                            DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                            fileName,
                            i,
                            newDt.Columns[j].ColumnName,
                            oldValue.Replace(",", " "),
                            newValue.Replace(",", " ")
                        ));
                    }
                }
            }

            if (!File.Exists(logFilePath))
            {
                File.WriteAllText(logFilePath,
                    "Mode,Username,DateTime,FileName,RowIndex,ColumnName,OldValue,NewValue\n");
            }

            File.AppendAllText(logFilePath, sb.ToString());
        }
        public List<HealthRecord> GetMachineHealthData(DateTime startDate, DateTime endDate, string shift)
        {
            throw new NotImplementedException();
        }
    }
}
