using HelperClassLib;
using Master.SharedUtilities;
using Master.UI.Model;
using Program;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.IO;
using System.Windows.Forms;

namespace Master.UI
{
    public partial class UIGlobalVariable
    {
        public static SqlHelper sqlHelperConn;
        public static string SQL_ConnStr;
        public static string Current_Login_User;
        public static string Current_Login_Mode;
        public static List<User> Users = new List<User>();
        public static bool IsCSVSource = bool.Parse(ConfigurationManager.AppSettings["IsCSVSource"]);
        public static string csvFilePath = Application.StartupPath + "\\Data" + ConfigurationManager.AppSettings["csvFilePath"];
        public static string SQLConnectionString = ConfigurationManager.AppSettings["connectionString"];

        public static string Teach_filepath = Environment.CurrentDirectory + @"\Data\";
        public static string currentLoginMode = "";
        public static string currentUserName = "";
        public static string currentPassword = "";
        public static bool IsUserSwitchRequest = false;
        public static bool IsAdminLoginConfirmation = false;
        public static bool IsAdminLoginSuccess = false;

        internal static bool PopubActive = false;
        internal static bool PopubActive1 = true;
        internal static bool PopubActive2 = true;
        internal static int _Error_code = 0;

        internal static string Category = string.Empty;
        internal static bool InvokeRequired = false;
        internal static bool _PopupRequired = false;

        internal static bool[] AxisHomingStatus;

        //internal static string delimiter = ConfigurationManager.AppSettings["Delimiter"];

        internal static float OrginalFormWidth = 1024;
        internal static float OrginalFormHeight = 768;

        internal static string oldAxisData; //compare axis setting data changed or not
        internal static string oldrobotrecipedata;
        public static string Login_mode = string.Empty;

        #region DIDO, AIAO, CONFIG, ALARM 
        /// <summary>
        /// Alarm information list
        /// </summary>


        // for Input status grid
        internal static List<CardDLL.IInput> lst_Input = new List<CardDLL.IInput>();
        #endregion

        #region MACHINE DETAILS LOAD
        internal static string RunningLogPath = ConfigurationManager.AppSettings["LogFilePath"];


        internal static Dictionary<string, List<int>> lightcontrol_recipe = new Dictionary<string, List<int>>();
        internal static string g_MachineName = "";
        internal static string program = "";
        internal static string version = "";
        #endregion


        #region MACHINE HOME SCREEN COUNT VARIABLES

        internal static double dGlobal_Cycle_time = 0;
        internal static double dGlobal_Pass_count = 0;
        internal static double dGlobal_Reject_count = 0;
        internal static double dGlobal_Total_count = 0;
        internal static double dGlobal_Yield_Count = 0;
        #endregion

        internal static string[] Analog_Input_Units = { "kg", "kg", "kg" };


        internal static string AE_Limits_Path_Production = Path.Combine(Environment.CurrentDirectory, "Data", "Settings", "AE_LIMITS_PRODUCTION.xml");
        internal static string AE_Limits_Path_CPK = Path.Combine(Environment.CurrentDirectory, "Data", "Settings", "AE_LIMITS_CPK.xml");
        internal static string AE_Limits_Path_GRR = Path.Combine(Environment.CurrentDirectory, "Data", "Settings", "AE_LIMITS_GRR.xml");
        internal static string Vision_Setting_Path = Path.Combine(Environment.CurrentDirectory, "Data", "Settings", "Vision_Settings.xml");
        internal static string TCP_IP_Setting_Path = Path.Combine(Environment.CurrentDirectory, "Data", "Settings", "TCPIP_Settings.xml");
        internal static string Serial_Comm_Setting_Path = Path.Combine(Environment.CurrentDirectory, "Data", "Settings", "SerialComm_Settings.xml");
        internal static string Axis_Parameter_Setting_Path = Path.Combine(Environment.CurrentDirectory, "Data", "Settings", "Axis_Parameters.xml");


        internal static string AE_Limits_Path_Production_Edit = Path.Combine(Environment.CurrentDirectory, "Data", "SFC_PDCA", "AE_LIMITS_PRODUCTION.csv");
        internal static string AE_Limits_Path_CPK_Edit = Path.Combine(Environment.CurrentDirectory, "Data", "SFC_PDCA", "AE_LIMITS_CPK.csv");
        internal static string AE_Limits_Path_GRR_Edit = Path.Combine(Environment.CurrentDirectory, "Data", "SFC_PDCA", "AE_LIMITS_GRR.csv");

        internal static string[] CCD_Image_Save_path = new string[3];
        internal static string WIP_SN_Loading = "";
        internal static string WIP_SN_Working = "";
        internal static string WIP_SN_Rolling = "";

        internal static string HSG_SN_Loading = "";
        internal static string HSG_SN_Working = "";
        internal static string HSG_SN_Rolling = "";

        internal static string Battery_SN_Working = "";
        internal static string Battery_SN_Rolling = "";


        internal static Dictionary<int, Advantech_PCIE> MotorObj = new Dictionary<int, Advantech_PCIE>();

        public static List<string> UsersInCSV = new List<string>();
        public static List<string> UsersInDB = new List<string>();


        internal static void Update_Settings()
        {
            TCPIP.XML_To_Variables();
            Settings.Axis_Parameter_settings = XML.XML_Data_to_Varaiables_Column_String(UIGlobalVariable.Axis_Parameter_Setting_Path);
            Settings.Vision_settings = XML.XML_Data_to_Varaiables_Row(UIGlobalVariable.Vision_Setting_Path);
            SFC_PDCA.PDCA_Data_Prodution = XML.PDCA_DATA_TO_VARAIBLES(UIGlobalVariable.AE_Limits_Path_Production);
            SFC_PDCA.PDCA_DATA_GRR = XML.PDCA_DATA_TO_VARAIBLES(UIGlobalVariable.AE_Limits_Path_GRR);
            SFC_PDCA.PDCA_Data_CPK = XML.PDCA_DATA_TO_VARAIBLES(UIGlobalVariable.AE_Limits_Path_CPK);

        }
    }
}
