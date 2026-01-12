using Advantech.Motion;
using HelperClassLib;
using OfficeOpenXml;
using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Xml;


namespace ExceptionLib
{
    public class Logger
    {
        public static string directoryPath = string.Empty;
        public static int retentionDays = 0;
        public static string fileExtension = string.Empty;
        public static string serverName = string.Empty;
        public static string userId = string.Empty;
        public static string password = string.Empty;
        public static string databaseName = string.Empty;
        public static string tableName = string.Empty;
        public static DateTime logTime = new DateTime();
        public static string[] colHeaders = { "TimeStamp", "LogType", "Module", "Function Name", "Station", "Message", "ErrorMessage", "StackTrace Line", "MachineName" };
        public static ConcurrentQueue<string> logQueue = new ConcurrentQueue<string>();
        public static string config = string.Empty;
        private static object m_OBJLog = new object();

        /// <summary>
        /// LogType to idenfiy the type of errors
        /// </summary>
        public enum LogType
        {
            Info,
            Running,
            Error,
            AlarmError,
            RunningLog
        }
        public static async Task<bool> WriteLogasTask(LogType logType, string moduleName, string stationName, string errMsg, string errorMessage, DateTime errorTime = new DateTime(), [CallerMemberName] string functionName = "", [CallerLineNumber] int lineNo = 0)
        {
            try
            {
                //await Task.Run(() =>
                //{
                string _list;
                ReadConfigurationSettings();
                CheckDirectory(directoryPath);
                DeleteOldLogs(directoryPath, fileExtension, retentionDays);

                //string fileName = logType.ToString() + "_" + DateTime.Now.ToString("ddMMyyyy_HH:mm:ss:ffff");
                string fileName = "Logs" + "_" + DateTime.Now.ToString("ddMMyyyy");
                string filePath = string.Empty;
                filePath = directoryPath + "//" + fileName + fileExtension;

                Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);

                if (errorTime == null || errorTime == new DateTime())
                {
                    logTime = DateTime.Now;
                }
                else
                {
                    logTime = errorTime;
                }

                if (fileExtension.ToLower().ToString() == ".csv")
                {
                    WriteLogToCSV(filePath, moduleName, functionName, stationName, errMsg, errorMessage, lineNo, logType);
                }
                else if (fileExtension.ToLower().ToString() == ".xls" || fileExtension.ToLower().ToString() == ".xlsx")
                {
                    WriteLogToExcel(filePath, moduleName, functionName, stationName, errMsg, errorMessage, lineNo, logType);
                }
                else if (fileExtension.ToLower().ToString() == "sql")
                {
                    WriteToSQL(moduleName, functionName, stationName, errMsg, errorMessage, lineNo, logType);
                }
                else
                {
                    WriteLogToTxt(filePath, moduleName, functionName, stationName, errMsg, errorMessage, lineNo, logType);
                }
                if (logType != LogType.AlarmError)
                {
                    _list = "[" + DateTime.Now.ToString() + "]" + " | " + logType + " | " + moduleName + " | " + stationName + " | " + errMsg;
                    AddTotheArrayList(_list);
                }
                else
                {
                    AlarmErrorType.TimeStamp = DateTime.Now;
                    AlarmErrorType.Alarm = stationName + " - " + errMsg;
                }
                // });
                return true;
            }
            catch (Exception ex)
            {
                return false;
                throw;
            }
        }

        /// <summary>
        /// Log function to determine the file type to be logged based on configuration
        /// </summary>
        /// <param name="logType"></param>
        /// <param name="moduleName"></param>
        /// <param name="stationName"></param>
        /// <param name="errMsg"></param>
        /// <param name="errorMessage"></param>
        /// <param name="errorTime"></param>
        /// <param name="functionName"></param>
        /// <param name="lineNo"></param>

        public static void WriteLog(LogType logType, string moduleName, string stationName, string errMsg, string errorMessage, DateTime errorTime = new DateTime(), [CallerMemberName] string functionName = "", [CallerLineNumber] int lineNo = 0)
        {
            try
            {

                string _list;
                ReadConfigurationSettings();
                CheckDirectory(directoryPath);
                DeleteOldLogs(directoryPath, fileExtension, retentionDays);

                string fileName = logType.ToString() + "_" + DateTime.Now.ToString("ddMMyyyy_HH");
                string filePath = string.Empty;
                filePath = directoryPath + "//" + fileName + fileExtension;

                Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);

                if (errorTime == null || errorTime == new DateTime())
                {
                    logTime = DateTime.Now;
                }
                else
                {
                    logTime = errorTime;
                }

                if (fileExtension.ToLower().ToString() == ".csv")
                {
                    WriteLogToCSV(filePath, moduleName, functionName, stationName, errMsg, errorMessage, lineNo, logType);
                }
                else if (fileExtension.ToLower().ToString() == ".xls" || fileExtension.ToLower().ToString() == ".xlsx")
                {
                    WriteLogToExcel(filePath, moduleName, functionName, stationName, errMsg, errorMessage, lineNo, logType);
                }
                else if (fileExtension.ToLower().ToString() == "sql")
                {
                    WriteToSQL(moduleName, functionName, stationName, errMsg, errorMessage, lineNo, logType);
                }
                else
                {
                    WriteLogToTxt(filePath, moduleName, functionName, stationName, errMsg, errorMessage, lineNo, logType);
                }

                if (logType != LogType.AlarmError)
                {
                    _list = "[" + DateTime.Now.ToString() + "]" + " | " + logType + " | " + moduleName + " | " + stationName + " | " + errMsg;
                    AddTotheArrayList(_list);
                }
                else
                {
                    AlarmErrorType.TimeStamp = DateTime.Now;
                    AlarmErrorType.Alarm = stationName + " - " + errMsg;
                }
            }
            catch (Exception)
            {

                throw;
            }
        }

        /// <summary>
        /// To Read the log files configuration
        /// </summary>
        public static void ReadConfigurationSettings()
        {
            XmlDocument xmlConfigDoc = new XmlDocument();
            string configPath = string.Empty;
            string configContent = string.Empty;

            try
            {
                configPath = ConfigurationManager.AppSettings["ConfigFilePath"].ToString();
                if (!string.IsNullOrEmpty(configPath))
                {
                    if (File.Exists(configPath))
                    {
                        xmlConfigDoc.Load(configPath);
                        if (xmlConfigDoc != null)
                        {
                            //Read the directory value
                            XmlNode xmlDirectoryNode = xmlConfigDoc.SelectSingleNode("//Configuration/DirectoryPath");
                            if (xmlDirectoryNode != null)
                            {
                                directoryPath = xmlDirectoryNode.InnerText;
                            }

                            //Read the retentionDays value
                            XmlNode xmlRetentionDaysNode = xmlConfigDoc.SelectSingleNode("//Configuration/Retention");
                            if (xmlRetentionDaysNode != null)
                            {
                                retentionDays = Convert.ToInt32(xmlRetentionDaysNode.InnerText);
                            }

                            //Read which Extension file to be created
                            XmlNode xmlExtensionNode = xmlConfigDoc.SelectSingleNode("//Configuration/FileExtension");
                            if (xmlExtensionNode != null)
                            {
                                fileExtension = xmlExtensionNode.InnerText;
                            }

                            //Read the SQL Server details
                            XmlNode xmlServerNode = xmlConfigDoc.SelectSingleNode("//Configuration/DatabaseDetails/Server");
                            if (xmlServerNode != null)
                            {
                                serverName = xmlServerNode.InnerText;
                            }

                            //Read the SQL user details
                            XmlNode xmlUserNode = xmlConfigDoc.SelectSingleNode("//Configuration/DatabaseDetails/UserID");
                            if (xmlUserNode != null)
                            {
                                serverName = xmlUserNode.InnerText;
                            }

                            //Read the SQL Server details
                            XmlNode xmlPwdNode = xmlConfigDoc.SelectSingleNode("//Configuration/DatabaseDetails/Password");
                            if (xmlPwdNode != null)
                            {
                                serverName = xmlPwdNode.InnerText;
                            }

                            //Read the SQL Database details
                            XmlNode xmlDatabaseNode = xmlConfigDoc.SelectSingleNode("//Configuration/DatabaseDetails/DatabaseName");
                            if (xmlDatabaseNode != null)
                            {
                                serverName = xmlDatabaseNode.InnerText;
                            }

                            //Read the SQL Table details
                            XmlNode xmlTableNode = xmlConfigDoc.SelectSingleNode("//Configuration/DatabaseDetails/TableName");
                            if (xmlTableNode != null)
                            {
                                serverName = xmlTableNode.InnerText;
                            }
                        }
                    }
                }
            }
            catch { }
        }

        /// <summary>
        /// Checks the Directory existence
        /// </summary>
        /// <param name="directoryPath"></param>
        /// <returns>Boolean value</returns>
        public static bool CheckDirectory(string directoryPath)
        {
            try
            {
                if (!Directory.Exists(directoryPath))
                {
                    Directory.CreateDirectory(directoryPath);
                }
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        /// <summary>
        /// Checks the File existense
        /// </summary>
        /// <param name="filePath"></param>
        /// <returns>Boolean value</returns>
        public static bool CheckFile(string filePath)
        {
            try
            {
                if (File.Exists(filePath))
                {
                    return true;
                }

                return false;
            }
            catch (Exception)
            {
                return false;
            }
        }

        /// <summary>
        /// Write Log in a csv file
        /// </summary>
        /// <param name="filePath"></param>
        /// <param name="moduleName"></param>
        /// <param name="functionName"></param>
        /// <param name="stationName"></param>
        /// <param name="message"></param>
        /// <param name="errorMessage"></param>
        /// <param name="lineNo"></param>
        /// <param name="type"></param>
        /// <returns>Boolean value</returns>
        public static bool WriteLogToCSV(string filePath, string moduleName, string functionName, string stationName, string message, string errorMessage, int lineNo, LogType type)
        {
            string errMsg = string.Empty;
            string header = string.Empty;

            try
            {
                bool chkExists = CheckFile(filePath);
                errMsg = errorMessage.Replace(",", "||").Replace("\r\n", " ").Replace("\r", " ").Replace("\n", " ");
                message = message.Replace(",", "");

                using (StreamWriter writer = new StreamWriter(filePath, true))
                {

                    if (!chkExists)
                    {
                        foreach (string str in colHeaders)
                        {
                            header = String.Join(",", colHeaders.ToArray());
                        }

                        writer.WriteLine(header);
                    }
                    string loggingTime = logTime.ToString("yyyy-MM-dd HH:mm:ss:ffff").ToString();
                    writer.WriteLine($"{loggingTime}, {type.ToString()}, {moduleName}, {functionName}, {stationName}, {message}, {errMsg}, {lineNo}, {Environment.MachineName}");

                }

                return true;
            }

            catch (Exception)
            {
                return false;
            }
        }

        /// <summary>
        /// Write Log in a Excel file
        /// </summary>
        /// <param name="filePath"></param>
        /// <param name="moduleName"></param>
        /// <param name="functionName"></param>
        /// <param name="stationName"></param>
        /// <param name="message"></param>
        /// <param name="errorMessage"></param>
        /// <param name="lineNo"></param>
        /// <param name="type"></param>
        /// <returns>Boolean value</returns>
        public static bool WriteLogToExcel(string filePath, string moduleName, string functionName, string stationName, string message, string errorMessage, int lineNo, LogType type)
        {
            try
            {
                bool chkExists = CheckFile(filePath);
                if (!chkExists)
                {
                    using (var package = new ExcelPackage(new FileInfo(filePath)))
                    {
                        var workSheet = package.Workbook.Worksheets.Add("Log");

                        for (int i = 0; i < colHeaders.Length; i++)
                        {
                            workSheet.Cells[1, i + 1].Value = colHeaders[i];
                        }

                        workSheet.Cells.AutoFitColumns();
                        package.Save();
                    }
                }

                using (var package = new ExcelPackage(new FileInfo(filePath)))
                {
                    var workSheet = package.Workbook.Worksheets["Log"];
                    int row = workSheet.Dimension?.End.Row + 1 ?? 2;
                    workSheet.Cells[row, 1].Value = logTime.ToString("yyyy-MM-dd HH:mm:ss:ffff");
                    workSheet.Cells[row, 2].Value = type.ToString();
                    workSheet.Cells[row, 3].Value = moduleName;
                    workSheet.Cells[row, 4].Value = functionName;
                    workSheet.Cells[row, 5].Value = stationName;
                    workSheet.Cells[row, 6].Value = message;
                    workSheet.Cells[row, 7].Value = errorMessage;
                    workSheet.Cells[row, 8].Value = lineNo;
                    workSheet.Cells[row, 9].Value = Environment.MachineName;

                    workSheet.Cells.AutoFitColumns();
                    package.Save();
                }

                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        /// <summary>
        /// Write Log in a txt file
        /// </summary>
        /// <param name="filePath"></param>
        /// <param name="moduleName"></param>
        /// <param name="functionName"></param>
        /// <param name="stationName"></param>
        /// <param name="message"></param>
        /// <param name="errorMessage"></param>
        /// <param name="lineNo"></param>
        /// <param name="type"></param>
        /// <returns>Boolean Value</returns>
        public static bool WriteLogToTxt(string filePath, string moduleName, string functionName, string stationName, string message, string errorMessage, int lineNo, LogType type)
        {
            string errMsg = string.Empty;

            try
            {

                errMsg = "TimeStamp: " + logTime.ToString("yyyy-MM-dd HH:mm:ss:ffff") + Environment.NewLine + " LogType: " + type.ToString() + Environment.NewLine + "Module: " + moduleName + Environment.NewLine
                    + "Function: " + functionName + Environment.NewLine + "Station: " + stationName + Environment.NewLine + "Message: " + message + Environment.NewLine +
                    "ErrorMessage: " + errorMessage.Replace("\r\n", " ").Replace("\n", " ").Replace(": ", " - ") + Environment.NewLine + "StackTrace Line: " + lineNo + Environment.NewLine + "MachineName: " + Environment.MachineName + Environment.NewLine;

                if (!CheckFile(filePath))
                {
                    File.WriteAllText(filePath, errMsg);
                }
                else
                {
                    File.AppendAllText(filePath, errMsg);
                }

                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        /// <summary>
        /// Write Log in a SQL table
        /// </summary>
        /// <param name="moduleName"></param>
        /// <param name="functionName"></param>
        /// <param name="stationName"></param>
        /// <param name="message"></param>
        /// <param name="errorMessage"></param>
        /// <param name="lineNo"></param>
        /// <param name="type"></param>
        /// <returns>Boolean value</returns>
        public static bool WriteToSQL(string moduleName, string functionName, string stationName, string message, string errorMessage, int lineNo, LogType type)
        {
            string connectionString = string.Empty;
            string sqlQuery = string.Empty;
            SqlParameter[] parameters;

            try
            {
                if (!(string.IsNullOrEmpty(serverName) && string.IsNullOrEmpty(databaseName) && string.IsNullOrEmpty(tableName)))
                {
                    connectionString = "Server=" + serverName + ";Database=" + databaseName + ";User ID=" + userId + ";Password=" + password;
                }
                if (!string.IsNullOrEmpty(connectionString))

                {
                    sqlQuery = "Insert into " + tableName + "(TimeStamp, LogType, ModuleName, FunctionName, StationName, Message, ErrorMessage, StackTraceLine, MachineName) " +
                        "values(@timestamp, @logtype, @module, @functionName, @stationName, @message, @errorMessage, @stacktrace, @machineName)";


                    parameters = new SqlParameter[]
                    {
                        new SqlParameter("@timestamp", logTime.ToString("yyyy-MM-dd HH:mm:ss:ffff")),
                        new SqlParameter("@logtype", type.ToString()),
                        new SqlParameter("@module", moduleName),
                        new SqlParameter("@function", functionName),
                        new SqlParameter("@station", stationName),
                        new SqlParameter("@message", message),
                        new SqlParameter("@errorMessage", errorMessage),
                        new SqlParameter("@stacktrace", lineNo),
                        new SqlParameter("@machineName", Environment.MachineName),
                    };
                    SqlHelper helper = new SqlHelper(connectionString);
                    helper.ExecuteNonQuery(sqlQuery, CommandType.Text, parameters);
                }
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        /// <summary>
        /// Delete the Old log files based on Configured retention days 
        /// </summary>
        /// <param name="directoryPath"></param>
        /// <param name="extension"></param>
        /// <param name="days"></param>
        /// <returns>Boolean value</returns>
        public static bool DeleteOldLogs(string directoryPath, string extension, int days)
        {
            var cutOffDate = DateTime.Now.AddDays(-days);
            try
            {
                if (days > 0)
                {
                    DirectoryInfo files = new DirectoryInfo(directoryPath);
                    if (files != null)
                    {
                        foreach (FileInfo file in files.GetFiles())
                        {
                            if (file.LastWriteTime < cutOffDate)
                            {
                                file.Delete();
                            }
                        }
                    }
                }
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
        /// <summary>
        /// show the message 
        /// </summary>
        /// <param name="DetailMessage"></param>
        /// <param name="errorCode"></param>
        /// <param name="Func"></param>
        public static void ShowMessages(string DetailMessage, uint errorCode, string Func)
        {
            StringBuilder ErrorMsg = new StringBuilder("", 100);
            //Get the error message according to error code returned from API
            Boolean res = Motion.mAcm_GetErrorMessage(errorCode, ErrorMsg, 100);
            string ErrorMessage = "";
            if (res)
                ErrorMessage = ErrorMsg.ToString();
            Task<bool> Log_task = Logger.WriteLogasTask(Logger.LogType.Error, "Advantech_PCIE", Func, "Exception Error", ErrorMessage);
            return;
            // MessageBox.Show(DetailMessage + "\r\nError Message:" + ErrorMessage, "Home", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        /// <summary>
        /// show the message 
        /// </summary>
        /// <param name="_sloginfo"></param>
        public static void AddTotheArrayList(string _sloginfo)
        {
            try
            {
                logQueue.Enqueue(_sloginfo);
            }
            catch (Exception)
            {
            }
        }
        public static void AddRunningLoglist(string list, bool wlog = true)
        {
            string _list;
            _list = "[" + DateTime.Now.ToString() + "]" + " | " + list;
            AddTotheArrayList(_list);

        }


    }
}
