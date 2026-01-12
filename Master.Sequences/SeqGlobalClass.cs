using ExceptionLib;
using HelperClassLib;
using Master.Configuration;
using Master.SharedUtilities;
using Program;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Master.AutoSequences
{
    internal static class SeqGlobalClass
    {
        #region Stepper Object
        internal static StepperWrapper Conv1_Strm1 = StepperObjects.StepperMotorObj[Steppers.Conv1_Strm1];
        internal static StepperWrapper Conv1_Strm2 = StepperObjects.StepperMotorObj[Steppers.Conv1_Strm2];
        internal static StepperWrapper Conv1_Strm3 = StepperObjects.StepperMotorObj[Steppers.Conv1_Strm3];
        internal static StepperWrapper Conv2_Strm1 = StepperObjects.StepperMotorObj[Steppers.Conv2_Strm1];
        internal static StepperWrapper Conv2_Strm2 = StepperObjects.StepperMotorObj[Steppers.Conv2_Strm2];
        internal static StepperWrapper Conv2_Strm3 = StepperObjects.StepperMotorObj[Steppers.Conv2_Strm3];
        internal static StepperWrapper Shuttling_Stepper = StepperObjects.StepperMotorObj[Steppers.Shuttling_Stepper];
        
        internal static StepperWrapper Lifter_Stepper1 = StepperObjects.StepperMotorObj[Steppers.Lifter_Stepper1];
        internal static StepperWrapper Lifter_Stepper2 = StepperObjects.StepperMotorObj[Steppers.Lifter_Stepper2];
        internal static StepperWrapper Lifter_Stepper3 = StepperObjects.StepperMotorObj[Steppers.Lifter_Stepper3];
        internal static StepperWrapper Lifter_Stepper4 = StepperObjects.StepperMotorObj[Steppers.Lifter_Stepper4];
        


        #endregion

        #region Servo Object
        //  Pressing_Z2axis_Servo
        internal static Advantech_PCIE Pressing_Z1axis_Servo = ServoObjects.ServoMotorObj[Servos.Pressing_Z1axis_Servo];
        internal static Advantech_PCIE Pressing_Z2axis_Servo = ServoObjects.ServoMotorObj[Servos.Pressing_Z2axis_Servo];
        internal static Advantech_PCIE XTH_P_P_Xaxis_Servo = ServoObjects.ServoMotorObj[Servos.XTH_P_P_Xaxis_Servo];
        internal static Advantech_PCIE PeelOff_Servo = ServoObjects.ServoMotorObj[Servos.PeelOff_Servo];
        internal static Advantech_PCIE XTH_Inspection_Xaxis_Servo = ServoObjects.ServoMotorObj[Servos.XTH_Inspection_Xaxis_Servo];
        internal static Advantech_PCIE XTH_Inspection_Yaxis_Servo = ServoObjects.ServoMotorObj[Servos.XTH_Inspection_Yaxis_Servo];
        internal static Advantech_PCIE Shuttling_Servo = ServoObjects.ServoMotorObj[Servos.Shuttling_Servo];
        #endregion

        #region Shuttle Conveyor 
        internal static bool Shuttle_Convy_Wrk;
        #endregion

        #region Conveyor 1 Streamline 1
        internal static bool Conv1Strm1retry;
        internal static bool Conv1_Strm1_InspectionDone;
        internal static int conv1Strm1Step;
        internal static bool Conv1_Strm1_Wrk;
        internal static double Conv1Strm1CycleTime;
        #endregion
        #region Conveyor 1 Streamline 2
        internal static bool Conv1Strm2retry;
        internal static int conv1Strm2Step;
        internal static bool Conv1_Strm2_Wrk;
        
        internal static Stopwatch Conv1Strm2Cycle_time;

        internal static int Pressing_DelayTime = 2500;
        #endregion
        # region Conveyor 1 Streamline 3
        internal static bool Conv1Strm3retry;
        internal static int conv1Strm3Step;
        internal static bool Conv1_Strm3_Wrk;
        internal static Stopwatch Conv1Strm3Cycle_time;
        #endregion

        #region Conveyor 2 Streamline 1
        #endregion
        #region Conveyor 2 Streamline 2
        internal static bool Conv2_Strm1_InspectionDone;
        #endregion
        #region Conveyor 2 Streamline 3
        #endregion

        #region Receipe
        public static double[] Receipe_XTH = new double[5];
        public static double[] Receipe_Shuttle = new double[5];
        public static double[] Receipe_Pressing_Z1 = new double[5];
        public static double[] Receipe_Pressing_Z2 = new double[5];
        public static double[] Receipe_XTH_Final_Inspection = new double[11];
        public static double[] Receipe_Peel_Off = new double[2];
        #endregion

        #region XTH Variable
        public static bool IsXTHInspection_Run;
        public static bool IsXTHLoadingFeeder_Run;
        public static bool RHSPBPressed;
        public static bool LHSPBPressed;
        public static bool LastLHSPBPressed;
        public static bool LastRHSPBPressed;
        public static bool IsXTHSFCPassed;
        #endregion

        #region Robo Variables
        internal static bool g_RobotSeqRun;
        internal static int g_RobotretryCount;
        internal static string g_RobotResult;

        internal static string g_RobotSeqCmd;

        internal static string g_RobotErrCmd;
        // internal static string g_RobotResult;
        internal static bool IsRbtProcessDone;
        internal static bool g_RoboSafePos;
        internal static bool IsBTHLoadingFeeder_Run = false;
        internal static bool IsBTHInspection_Run = false;
        #endregion 

        #region Vision

        public static string g_VisionResult;
        public static SocketClient Vision_TCPObj;
        public static SocketClient ManageCameraServer()
        {
            try
            {
                var availableServers = new[] { ObjectList.CCD1, ObjectList.CCD2, ObjectList.CCD3 };
                Vision_TCPObj = availableServers.FirstOrDefault(s => s != null && s.IsConnected);

                if (Vision_TCPObj == null)
                {
                    //GlobalVariable.AlarmTrigger(ECode.CameraServer_Down, true, 1);
                    return null;
                }

                return Vision_TCPObj;
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "GlobalVariable", "", ex.Message, ex.ToString());
                return null;
            }
        }
        #endregion

        #region SFC
        public static bool IsSFCPassed;
        public static string[] Final_Inspection_VisionResult = new string[11];

        public static string AE_Limits_Path_Production = Path.Combine(Environment.CurrentDirectory, "Data", "Settings", "AE_LIMITS_PRODUCTION.xml");
        internal static string AE_Limits_Path_CPK = Path.Combine(Environment.CurrentDirectory, "Data", "Settings", "AE_LIMITS_CPK.xml");
        internal static string AE_Limits_Path_GRR = Path.Combine(Environment.CurrentDirectory, "Data", "Settings", "AE_LIMITS_GRR.xml");
        internal static string Vision_Setting_Path = Path.Combine(Environment.CurrentDirectory, "Data", "Settings", "Vision_Settings.xml");
        internal static string TCP_IP_Setting_Path = Path.Combine(Environment.CurrentDirectory, "Data", "Settings", "TCPIP_Settings.xml");
        internal static string Serial_Comm_Setting_Path = Path.Combine(Environment.CurrentDirectory, "Data", "Settings", "SerialComm_Settings.xml");
        internal static string Axis_Parameter_Setting_Path = Path.Combine(Environment.CurrentDirectory, "Data", "Settings", "Axis_Parameters.xml");


        internal static string AE_Limits_Path_Production_Edit = Path.Combine(Environment.CurrentDirectory, "Data", "SFC_PDCA", "AE_LIMITS_PRODUCTION.csv");
        internal static string AE_Limits_Path_CPK_Edit = Path.Combine(Environment.CurrentDirectory, "Data", "SFC_PDCA", "AE_LIMITS_CPK.csv");
        internal static string AE_Limits_Path_GRR_Edit = Path.Combine(Environment.CurrentDirectory, "Data", "SFC_PDCA", "AE_LIMITS_GRR.csv");
        #endregion

        #region Other
        internal static int Sensor_DelayTime = 3;
        internal static int Conv_DelayTime = 3;
        internal static int TCPIP_DelayTime = 3;
        internal static int icount = 0;
        #endregion

        #region REjection Variables
        public static bool Conv1_Strm1_SC_Rej_Done = false;
        public static bool Conv1_Strm2_SC_Rej_Done = false;
        public static bool Conv1_Strm3_SC_Rej_Done = false;
        public static bool Conv2_Strm1_SC_Rej_Done = false;
        public static bool Conv2_Strm2_SC_Rej_Done = false;
        public static bool Conv2_Strm3_SC_Rej_Done = false;

        public static bool Conv1_Strm1_Inp_Rej_Done = false;
        public static bool Conv1_Strm2_Inp_Rej_Done = false;
        public static bool Conv1_Strm3_Inp_Rej_Done = false;
        public static bool Conv2_Strm1_Inp_Rej_Done = false;
        public static bool Conv2_Strm2_Inp_Rej_Done = false;
        public static bool Conv2_Strm3_Inp_Rej_Done = false;
        #endregion
    }
}
