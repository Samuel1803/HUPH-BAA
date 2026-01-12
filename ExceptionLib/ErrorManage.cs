using HelperClassLib;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExceptionLib
{
    public class AlarmErrorType
    {
        public static DateTime TimeStamp { get; set; }
        public static string Alarm { get; set; }

        /// <summary>
        /// Alarm code (used by software), the real code and alarm information are in the AlarmInfo.csv file.
        /// Note the Alarm code is used which was given from the .csv file
        /// </summary>
        /// <param name="lstAlarmInfo">Pass the List<ErrorManage> parameter to obtain the alarm details from calling function</param>
        /// <returns></returns>
        public bool LoadAlarmCode(List<ErrorManage> lstAlarmInfo)
        {
            string strLine = "";
            try
            {
                lstAlarmInfo.Clear();

                List<string[]> ls = new List<string[]>();

                StreamReader sr = new StreamReader(AppDomain.CurrentDomain.BaseDirectory + @"\AlarmInfo.csv", System.Text.Encoding.Default);

                if (sr != null)
                {
                    while (strLine != null)
                    {
                        strLine = sr.ReadLine();
                        if (strLine != null && strLine.Length > 0)
                        {
                            ls.Add(strLine.Split(','));
                        }
                    }
                }
                sr.Close();

                for (int i = 1; i < ls.Count; i++)
                {
                    if (ls[i].Length >= 5)
                    {
                        ErrorManage tempInfo = new ErrorManage();
                        tempInfo.AlarmCode = ls[i][1];
                        tempInfo.AlarmGroup = ls[i][2];
                        tempInfo.AlarmMessage = ls[i][3];
                        tempInfo.AlarmContent = ls[i][4];
                        lstAlarmInfo.Add(tempInfo);
                    }
                }

            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "ErrorManage", "", ex.Message, ex.ToString());
                return false;
            }
            return true;
        }
    }

    public class ErrorManage
    {

        Logger log = new Logger();

        public string connString = "";

        /// <summary>
        /// Alarm (error) code
        /// </summary>
        public string AlarmCode;

        public static string configPath = ConfigurationManager.AppSettings["ConfigFilePath"].ToString();

        /// <summary>
        /// Alarm (error) Grouping
        /// </summary>
        public string AlarmGroup;

        /// <summary>
        /// Alarm (error) Description
        /// </summary>
        public string AlarmMessage;

        /// <summary>
        /// Alarm (error) message (IO Remarks)
        /// </summary>
        public string AlarmContent;

        /// <summary>
        /// Record Alarm Occurences
        /// </summary>
        public bool preAlarmHappen = false;
        public bool alarmHappen = false;

        public string alarmname;

        /// <summary>
        /// 
        /// </summary>
        public string SN = "NA";

        /// <summary>
        /// Flag of current alarm occurrence
        /// </summary>
        public bool AlarmHappen
        {
            get
            {
                return alarmHappen;
            }
            set
            {
                alarmHappen = value;
                AlarmManage();
            }
        }

        public string AlarmName
        {
            get
            {
                return alarmname;
            }
            set
            {

                alarmname = value;
            }
        }

        /// <summary>
        /// Mainly used to count the corresponding input after the cylinder output is turned On. When reaching a certain number, an alarm will be generated.
        /// </summary>
        public int timeCount_Open = 0;

        /// <summary>
        /// Mainly used to count the corresponding input after the cylinder output is turned Off. When reaching a certain number, an alarm will be generated.
        /// </summary>
        public int timeCount_Close = 0;

        /// <summary>
        /// Alarm Timer
        /// </summary>
        public System.Diagnostics.Stopwatch AlarmTimer = new System.Diagnostics.Stopwatch();

        /// <summary>
        /// Record Alarm Occurrence Time
        /// </summary>
        public DateTime AlarmStartTime;


        #region Alarm PopUp functions

        /// <summary>
        /// Class variables created for the parameters to be passed in the event
        /// </summary>
        public class AlarmEventArgs : EventArgs
        {
            public string ErrCode { get; set; }     //Alarm Error Code
            public string ErrDesc { get; set; }     //Alarm Error Description
            public string ErrEnum { get; set; }     //Alarm Error Description
            public string ErrName { get; set; }     //Alarm Error Description
            public DateTime ErrOccrdTime { get; set; }      //Alarm Error Occurred Time
            public bool ErrHappen { get; set; }    //Alarm Acknowledgement
        }

        /// <summary>
        /// Create an Event to Handle the Alarm PopUp ShowUp
        /// </summary>
        public event EventHandler<AlarmEventArgs> AlarmShowPopUp;

        public bool IsHandlerAttached { get; set; } = false;

        #endregion

        /// <summary>
        /// Message processing and duration statistics after alarm and elimination
        /// </summary>
        private void AlarmManage()
        {

            try
            {
                if (alarmHappen)
                {
                    if (!preAlarmHappen)
                    {
                        preAlarmHappen = true;
                        AlarmTimer.Restart();
                        AlarmStartTime = DateTime.Now;

                        Logger.WriteLog(Logger.LogType.AlarmError, "Alarm Error", AlarmCode, AlarmMessage, AlarmContent);
                    }
                    //PauseWork(true);          //Machine Specific to be handled in the machine source
                }
                else
                {
                    if (preAlarmHappen)
                    {
                        preAlarmHappen = false;
                        AlarmTimer.Stop();
                        TimeSpan tempTime = AlarmTimer.Elapsed;
                        //Alarm date
                        string TempAlarmDate = string.Format("{0:d}/{1:d}/{2:d}", AlarmStartTime.Year, AlarmStartTime.Month, AlarmStartTime.Day);
                        //Alarm start time
                        string TempStartTime = string.Format("{0:d2}:{1:d2}:{2:d2}", AlarmStartTime.Hour, AlarmStartTime.Minute, AlarmStartTime.Second);
                        //Duration
                        string TempDurationTime = string.Format("{0:d2}:{1:d2}:{2:d2}", tempTime.Hours, tempTime.Minutes, tempTime.Seconds);
                        // "Date", "Time", "Error code", "Error group", "Information", "Translation information", "Duration", "Remarks", "Product SN"
                        string WriteTempInfo = TempAlarmDate + "," +
                                                TempStartTime + "," +
                                                AlarmCode + "," +
                                                AlarmGroup + "," +
                                                AlarmMessage + "," +
                                                TempDurationTime + "," +
                                                AlarmContent + "," + SN;

                        Logger.WriteLog(Logger.LogType.AlarmError, "ErrorManage", AlarmCode, AlarmMessage, WriteTempInfo);
                        SN = "NA";
                    }
                }
                //Parallelly show the popup screen and continue below tasks
                Task.Run(() => AlarmShowPopUp?.Invoke(this, new AlarmEventArgs
                {
                    ErrCode = AlarmCode,
                    ErrDesc = AlarmMessage,
                    ErrEnum = AlarmContent,
                    ErrName = alarmname,
                    ErrOccrdTime = Convert.ToDateTime(DateTime.Now.ToString("yyyy-MM-dd hh:mm:ss.ffff")),
                    ErrHappen = alarmHappen
                }));

            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "ErrorManage", "", ex.Message, ex.ToString());
            }
        }

        public bool Alarm_AddInfo(string _shift, string _smsg, string _command, bool _bhappen = true)
        {
            try
            {
                string alrmQuery = string.Empty;
                if (connString == "")
                {
                    connString = HelperClassLib.SqlHelper.GetConnectionString(configPath);
                }
                SqlParameter[] param = null;

                SqlHelper helper = new SqlHelper(connString);

                param = new SqlParameter[]
                   {
                    new SqlParameter("@shift", _shift),
                    new SqlParameter("@AlarmType", "Critical"),
                    new SqlParameter("@ErrorCode", _command),
                    new SqlParameter("@ErrorDescription", _smsg)
                   };


                int result = helper.ExecuteNonQuery("sp_InsertAlarmLogs", System.Data.CommandType.StoredProcedure, param);

                if (result > 0)
                {
                    Logger.WriteLog(Logger.LogType.Info, "ErrorManage", "", "Alarm Transaction Info", "Successfully updated the alarm info in database");
                }
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "ErrorManage", "", ex.Message, ex.ToString());
                return false;
            }
            return true;
        }

        public void ResetAlarm()
        {
            try
            {
                preAlarmHappen = false;
                alarmHappen = false;
                timeCount_Open = 0;
                timeCount_Close = 0;
                AlarmTimer.Reset();
                AlarmStartTime = default(DateTime);
                SN = "NA";
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "ErrorManage", "", ex.Message, ex.ToString());
            }
        }

    }

    public class CommonAlarmInfo
    {
        public string FunctionName { get; set; } = string.Empty;
        public string IOName { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public int ErrorCode { get; set; }
        public int PopupRequired { get; set; } = 0;
        public Exception Exception { get; set; }

    }

    public static class CommonAlarmHandler
    {
        public static event Action<CommonAlarmInfo> OnErrorRaised;
        public static CommonAlarmInfo HandleError(int _errorCode, string _IO_Name = "", int _PopupRequired = 0)
        {
            var errorInfo = new CommonAlarmInfo
            {
                ErrorCode = _errorCode,
                IOName = _IO_Name,
                PopupRequired = _PopupRequired,
            };
            OnErrorRaised?.Invoke(errorInfo);
            return errorInfo;
        }
    }
}
