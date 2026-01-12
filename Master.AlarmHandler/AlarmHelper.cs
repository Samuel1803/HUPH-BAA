using ExceptionLib;
using HelperClassLib;
using Master.SharedUtilities;
using Master.UI.Library;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;
using Application = System.Windows.Forms.Application;

namespace Master.AlarmHandler
{
    public static class AlarmHelper
    {
        public static event EventHandler<AlarmTriggeredEventArgs> OnAlarmTriggered;

        public static readonly string AlarmFileExtension = "csv";
        public static string xmlAlarmNode = "//Alarm//AlarmDetails";

        public static bool LoadAlarmCode()
        {
            try
            {
                GlobalClass.g_lstAlarmInfo.Clear();
                #region  Import alarm file contents
                List<ErrorManage> AlarmInfoTempList = new List<ErrorManage>();
                XmlDocument xmlConfig = new XmlDocument();
                XmlElement xmlElement;
                XmlNodeList xmlNodes;
                if (AlarmFileExtension == "csv")
                {
                    List<String[]> ls = new List<String[]>();
                    StreamReader fileReader = new StreamReader(Application.StartupPath + @"\Data\AlarmInfo.csv", Encoding.Default);
                    string strLine = "";
                    while (strLine != null)
                    {
                        strLine = fileReader.ReadLine();
                        if (strLine != null && strLine.Length > 0)
                        {
                            ls.Add(strLine.Split(','));
                        }
                    }

                    fileReader.Close();
                    for (int i = 1; i < ls.Count; i++)
                    {
                        //if (ls[i].Length >= 5)
                        //{
                        //    ErrorManage TempInfo = new ErrorManage();
                        //    TempInfo.AlarmCode = ls[i][1];
                        //    TempInfo.AlarmGroup = ls[i][2];
                        //    TempInfo.AlarmMessage = ls[i][3];
                        //    TempInfo.AlarmContent = ls[i][4];
                        //    AlarmInfoTempList.Add(TempInfo);
                        //}
                        ErrorManage TempInfo = new ErrorManage();
                        TempInfo.AlarmCode = ls[i][0];
                        //TempInfo.AlarmGroup = ls[i][2];
                        TempInfo.AlarmMessage = ls[i][2];
                        TempInfo.AlarmContent = ls[i][1];
                        AlarmInfoTempList.Add(TempInfo);

                    }
                }
                else
                {
                    if (File.Exists(Environment.CurrentDirectory + @"\Data\Config.xml"))
                    {
                        xmlConfig.Load(Environment.CurrentDirectory + @"\Data\Config.xml");

                        if (xmlConfig != null)
                        {
                            xmlElement = xmlConfig.DocumentElement;
                            xmlNodes = xmlElement.SelectNodes(xmlAlarmNode);
                            if (xmlNodes != null)
                            {
                                foreach (XmlNode node in xmlNodes)
                                {
                                    if (node.Attributes != null)
                                    {
                                        ErrorManage tempInfo = new ErrorManage();
                                        tempInfo.AlarmCode = node.Attributes["AlarmCode"].Value;
                                        tempInfo.AlarmGroup = node.Attributes["AlarmGroup"].Value;
                                        tempInfo.AlarmMessage = node.Attributes["AlarmMessage"].Value;
                                        tempInfo.AlarmContent = node.Attributes["AlarmComment"].Value;
                                        AlarmInfoTempList.Add(tempInfo);
                                    }
                                }
                            }
                        }
                    }
                }
                #endregion

                #region Reorder by project enumeration definition

                if (AlarmInfoTempList.Count < ((int)ECode.TotalAlarm))
                {
                    MessageBox.Show("AlarmInfo The number of file alarm message definitions is insufficient.", "hint", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1, MessageBoxOptions.ServiceNotification);
                    return false;
                }
                else
                {
                    bool bFind = false;
                    string sLackMsg = "";

                    for (int i = 0; i < ((int)ECode.TotalAlarm); i++)
                    {
                        bFind = false;
                        for (int j = 0; j < AlarmInfoTempList.Count; j++)
                        {
                            if (AlarmInfoTempList[j].AlarmMessage.Trim() == (ECode.Start + i + 1).ToString())
                            {
                                GlobalClass.g_lstAlarmInfo.Add(AlarmInfoTempList[j]);
                                bFind = true;
                                break;
                            }
                        }

                        if (!bFind)
                        {
                            sLackMsg += (ECode.Start + i + 1).ToString() + "\n";
                        }

                    }
                    //foreach (var alarm in g_lstAlarmInfo)
                    //{
                    //    // initialize the Alarm show popup funcion    
                    //    alarm.AlarmShowPopUp += ErrorManage_AlarmShowPopUp;

                    //}
                    if (GlobalClass.g_lstAlarmInfo.Count < ((int)ECode.TotalAlarm))
                    {
                        MessageBox.Show("AlarmInfoThe number of valid definitions of file alarm information is insufficient and missing：\n" + sLackMsg, "hint", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1, MessageBoxOptions.ServiceNotification);
                        return false;
                    }
                }
                #endregion

            }
            catch (Exception e)
            {
                MessageBox.Show("LoadAlarmCode()\r\nReport an error:" + e.Message + "\n\r\nPlease reopen the software", "hint", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1, MessageBoxOptions.ServiceNotification);
                return false;
            }
            finally
            {

            }
            return true;
        }

        public static void HandleGlobalError(CommonAlarmInfo info)
        {
            int errorcode = Convert.ToInt16(info.ErrorCode);
            TriggerAlarmAsync((ECode)errorcode, true, info.PopupRequired, info.IOName);
        }

        public static async Task TriggerAlarmAsync(ECode eCode, bool _bMotion, int type, string name = "")
        {
            try
            {
                GlobalClass.g_bAlarm = true;

                OnAlarmTriggered(null, new AlarmTriggeredEventArgs { Ecode = eCode });
                
                // Prevent duplicate popup
                if (GlobalClass.g_lstAlarmInfo[(int)eCode].AlarmHappen)
                    return;  // Already triggered, skip re-popup

                GlobalClass.g_lstAlarmInfo[(int)eCode].AlarmHappen = _bMotion;
                GlobalClass.g_lstAlarmInfo[(int)eCode].AlarmName = name;

                string ErrorDes = "";
                if (name != "")
                {
                    ErrorDes = name + " - ";
                }
                ErrorDes = GlobalClass.g_lstAlarmInfo[(int)eCode].AlarmCode + " - " + ErrorDes + GlobalClass.g_lstAlarmInfo[(int)eCode].AlarmMessage;

                #region Running Log
                await Task.Run(() => Logger.WriteLogasTask(Logger.LogType.Running, "TriggerAlarmAsync", "Alarm Occured", ErrorDes, ""));
                #endregion

                Task.Run(() => InsertAlarmInfo(GlobalClass.CurrentShift, ErrorDes, GlobalClass.g_lstAlarmInfo[(int)eCode].AlarmCode, true));

                if (type == 1)
                {
                    var popup = new AlarmPopup((int)(ECode)eCode, ErrorDes);
                    popup.ShowDialog();
                    popup.Focus(); //commented for user cannot to access other screen

                    //Form parent = Application.OpenForms["MainForm"];
                    //parent.BeginInvoke(new Action(() =>
                    //{
                    //    var popup = new AlarmPopup((int)(ECode)eCode, ErrorDes);
                    //    popup.ShowDialog(parent);
                    //}));
                }
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "GlobalVariable", "AlarmTrigger", ex.Message, ex.ToString());
            }
        }

        private static async Task<bool> InsertAlarmInfo(string _shift, string _smsg, string _command, bool _bhappen = true)
        {
            try
            {
                SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@shift", _shift),
                    new SqlParameter("@AlarmType", "Critical"),
                    new SqlParameter("@ErrorCode", _command),
                    new SqlParameter("@ErrorDescription", _smsg)
            };

                await SqlUtility.ExecuteNonQueryAsyncNew("sp_InsertAlarmLogs", parameters);
                return true;
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "InsertAlarmInfo", "", ex.Message, ex.ToString());
                return false;
            }

        }

        public static void ResetAllAlarms()
        {
            try
            {
                foreach (var alarm in GlobalClass.g_lstAlarmInfo)
                {
                    alarm.ResetAlarm();
                }
            }
            catch (Exception ex)
            {

            }
        }
    }
}