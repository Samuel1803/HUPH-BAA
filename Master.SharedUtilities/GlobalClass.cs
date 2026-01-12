using ExceptionLib;
using Master.Repository;
using HelperClassLib;
using Master.Repository;
using Program;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Serialization;
using System.IO;
using System.Threading;
using System.Windows.Forms;


namespace Master.SharedUtilities
{
    public static class GlobalClass
    {
        #region SequenceHandler Variables
        public static ManualResetEvent PauseEvent = new ManualResetEvent(true); // start unpaused
        public static ManualResetEvent PauseHomingEvent = new ManualResetEvent(true); // start unpaused
        #endregion

        //MACHINE STATE

        public static bool b_gHomingDone = false;
        public static bool g_HomingStopped = false;

        public static bool g_bAlarm = false;

        public static bool g_CardInitSucc = false;

        public static MachineStatus current_MCStatus = MachineStatus.Idle;
        public static OperationMode g_bMachineMode = OperationMode.DryRun;

        #region BYPASS VARIABLES
        public static bool Safety_door_Bypass = false;
        public static bool Scanner_Bypass = false;
        public static bool Buzzer_Bypass = false;
        public static bool SFC_PDCA_Bypass = false;
        #endregion

        public static List<ErrorManage> g_lstAlarmInfo = new List<ErrorManage>();

        public static string CurrentShift = String.Empty;

        public static string g_sAppPath = Application.StartupPath;

        public static string AckTime = string.Empty;
        public static string Ack_errcode = string.Empty;

        public static Advantech_PCIE.Motor_Properties axisErrorCodes = new Advantech_PCIE.Motor_Properties
        {
            Positive_limit_error = (int)ECode.PosLimit_Error,
            Negative_limit_error = (int)ECode.NegLimit_Error,
            Disable_error = (int)ECode.Disable_Error,
            TimeOut_error = (int)ECode.MoveTimeout_Error,
            Driver_error = (int)ECode.DriveError_Error,
        };

        public static bool IsSFCPassed;
        public static bool FinalInspectionOk;
        public static int g_PassCount;
        public static int g_FailCount;
        public static int g_TotalCycleTime;

        #region Vision
        public static string g_VisionCmd = string.Empty;
        public static string g_VisionStatus = string.Empty;
        public static string g_VisionResult = string.Empty;
        public static int g_VisionretryCount = 3;
        public static List<string> g_VisionObservation = new List<string>();
        #endregion

        #region Robo Variables
        public static bool g_RoboSafePos = false;
        public static bool g_RobotSeqRun = false;
        public static string g_RobotCmd = string.Empty;
        public static string g_RobotErrCmd = string.Empty;
        public static string g_RobotStatus = string.Empty;
        public static string g_RobotResult = string.Empty;
        public static string g_RobotSeqCmd = string.Empty;
        public static double g_RoboXValue;
        public static double g_RoboYValue;
        public static double g_RobotAngle;
        public static double g_RobotHValue;
        public static int g_RobotretryCount = 3;
        #endregion

        #region Barcode Variable
        public static string g_HSGBarcode;
        public static string g_HSGColor;
        public static string g_CarrierBarcode;
        public static string g_XTHBarcode;
        public static string g_ProductID;
        #endregion

        #region Recipe Variable
        
        public static List<ReceipeAxisParam> g_lstAxisConfig = new List<ReceipeAxisParam>();
        public static List<ReceipeAxisParam> g_BTHXAxisConfig = new List<ReceipeAxisParam>();
        public static List<ReceipeAxisParam> g_PeelOffZAxisConfig = new List<ReceipeAxisParam>();
        #endregion

        public struct ReceipeAxisParam
        {
            public double Acc;
            public double DeAcc;
            public double Speed;
        }

        public static decimal MachineRuntime;
        public static decimal MachineDowntime;
        public static decimal MachineIdletime;
        public static decimal MachineTotaltime;
        public static MachineHealth Health = new MachineHealth();

        public static IDataAccess DataAccess;

        public static string Axis_Parameter_Setting_Path = Path.Combine(Environment.CurrentDirectory, "Data", "Settings", "Axis_Parameters.xml");
    }
}
