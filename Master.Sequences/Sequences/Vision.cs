using ExceptionLib;
using Master.AutoSequences;
using Master.Configuration;
using Master.Sequences.Sequences.Class;
using Master.SharedUtilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Master.Sequences.Sequences
{
    public class Vision
    {

        internal static string _TriggerCmd = string.Empty;
        internal static string _TriggerResult = string.Empty;
        internal static string _ReceiveCmd = string.Empty;
        internal static string _ReceiveResult = string.Empty;
        internal static double C_ADH_X;   //X Axis
        internal static double C_ADH_Y;   //Y Axis
        internal static double C_ADH_C;   //Angle
        internal static double C_ADH_H;   //Height
        internal static double C_Move_X;
        internal static string Cam_Status;
        internal static bool IsClosedLoopOkay = false;
        static Vision()
        {
            if (SeqGlobalClass.Vision_TCPObj != null)
            {
                SeqGlobalClass.Vision_TCPObj = SeqGlobalClass.ManageCameraServer();
            }
        }
        /// <summary>
        /// Function for Vision Sequence
        /// </summary>
        public static async Task VisionSequence(string _VisionStep)
        {
            try
            {
                
                if (GlobalClass.b_gHomingDone)
                {
                    if (GlobalClass.current_MCStatus == MachineStatus.Running)
                    {
                        if (!string.IsNullOrEmpty(_VisionStep))
                        {
                            switch (_VisionStep)
                            {
                                case "T21":
                                    #region CCD 1 & 2 - XTH Barcode
                                    #region Interlock
                                    #endregion
                                    #region Action
                                    #region Trigger
                                    _TriggerCmd = $"A2,1,{DateTime.Now.ToString("yyyy/MM/dd_HH:mm:ss:ff")}";

                                    _TriggerResult = await SeqGlobalClass.Vision_TCPObj.TCPTrigger(_TriggerCmd, GlobalClass.g_VisionretryCount);

                                    if (TCPCommon.ChkTCPError(_TriggerResult) && _TriggerResult.Split(',')[0] == "A2" &&
                                        _TriggerResult.Split(',')[1] == "1" && _TriggerResult.Split(',')[2] == "1")
                                    {
                                        GlobalClass.g_VisionResult = "1";
                                        GlobalClass.g_VisionObservation = _TriggerResult.Split(',').ToList();
                                        //await Logger.WriteLogasTask(Logger.LogType.RunningLog, OperationMode.DryRun.ToString(), "Vision Sequence", " T21 - Triggger Completed ", " T21 - Triggger Completed ");
                                        #region Receive
                                        //_ReceiveCmd = $"R2,1,{DateTime.Now.ToString("yyyy/MM/dd_HH:mm:ss:ff")}";

                                        //_ReceiveResult = GlobalVariable.SendAndReceiveAsync(ObjectList.Vision1, _ReceiveCmd, 5000).GetAwaiter().GetResult();
                                        //_ReceiveResult = await SeqGlobalClass.Vision_TCPObj.TCPTrigger(_ReceiveCmd, GlobalClass.g_VisionretryCount);

                                        if (TCPCommon.ChkTCPError(_ReceiveResult) && _ReceiveResult.Split(',')[0] == "R2" &&
                                            _ReceiveResult.Split(',')[1] == "1" && _ReceiveResult.Split(',')[2] == "1")
                                        {
                                            //await Logger.WriteLogasTask(Logger.LogType.RunningLog, OperationMode.DryRun.ToString(), "Vision Sequence", " T21 - Receive Completed ", " T21 - Receive Completed ");
                                            GlobalClass.g_VisionResult = "1";
                                            GlobalClass.g_VisionObservation = _ReceiveResult.Split(',').ToList();
                                        }
                                        else
                                        {
                                            GlobalClass.g_VisionResult = "0";
                                            //await Logger.WriteLogasTask(Logger.LogType.RunningLog, GlobalVariable.OperationMode.DryRun.ToString(), "Vision Sequence", " T21 - Receive failed ", " T21 - Receive failed ");
                                            //Throw Alarm Error***
                                        }
                                        #endregion
                                    }
                                    else
                                    {
                                        GlobalClass.g_VisionResult = "0";
                                        //await Logger.WriteLogasTask(Logger.LogType.RunningLog, GlobalVariable.OperationMode.DryRun.ToString(), "Vision Sequence", " T21 - Triggger Failed ", " T21 - Triggger Failed ");
                                        //Throw Alarm Error***
                                    }
                                    ClearVisionResults();
                                    #endregion
                                    #endregion
                                    #endregion
                                    break;
                                case "T22":
                                    #region XTH Inspection Fixture CCD 1 & 2 provide Robot Picking Positions

                                    #region Interlock
                                    #endregion
                                    #region Action

                                    #region Trigger Command

                                    _TriggerCmd = $"A2,2,{DateTime.Now.ToString("yyyy/MM/dd_HH:mm:ss:ff")},{RobotSequence.RoboX_Pos}," +
                                        $"{RobotSequence.RoboY_Pos},{RobotSequence.Robo_Angle}";

                                    //_TriggerResult = GlobalVariable.SendAndReceiveAsync(ObjectList.Vision1, _TriggerCmd, 5000).GetAwaiter().GetResult();
                                    _TriggerResult = await SeqGlobalClass.Vision_TCPObj.TCPTrigger(_TriggerCmd, GlobalClass.g_VisionretryCount);

                                    if (TCPCommon.ChkTCPError(_TriggerResult) && _TriggerResult.Split(',')[0] == "A2" &&
                                        _TriggerResult.Split(',')[1] == "2" && _TriggerResult.Split(',')[2] == "1")
                                    {

                                        //await Logger.WriteLogasTask(Logger.LogType.RunningLog, GlobalVariable.OperationMode.DryRun.ToString(), "Vision Sequence", " T22 - Triggger Completed ", " T22 - Triggger Completed ");
                                        GlobalClass.g_VisionResult = "1";
                                        GlobalClass.g_VisionObservation = _TriggerResult.Split(',').ToList();

                                        C_ADH_X = Convert.ToDouble(GlobalClass.g_VisionObservation[3]);//Robot Destined X
                                        C_ADH_Y = Convert.ToDouble(GlobalClass.g_VisionObservation[4]);//Robot Destined Y
                                        C_ADH_C = Convert.ToDouble(GlobalClass.g_VisionObservation[5]);//Robot Destined Angle

                                        #region Receive
                                        _ReceiveCmd = $"R2,1,{DateTime.Now.ToString("yyyy/MM/dd_HH:mm:ss:ff")},{RobotSequence.RoboX_Pos}," +
                                            $"{RobotSequence.RoboY_Pos},{RobotSequence.Robo_Angle}";

                                        //_ReceiveResult = GlobalVariable.SendAndReceiveAsync(ObjectList.Vision1, _ReceiveCmd, 5000).GetAwaiter().GetResult();
                                        _ReceiveResult = await SeqGlobalClass.Vision_TCPObj.TCPTrigger(_ReceiveCmd, GlobalClass.g_VisionretryCount);

                                        if (TCPCommon.ChkTCPError(_ReceiveResult) && _ReceiveResult.Split(',')[0] == "R2" &&
                                            _ReceiveResult.Split(',')[1] == "2" && _ReceiveResult.Split(',')[2] == "1")
                                        {
                                           // await Logger.WriteLogasTask(Logger.LogType.RunningLog, GlobalVariable.OperationMode.DryRun.ToString(), "Vision Sequence", " T22 - Receive Completed ", " T22 - Receive Completed");
                                            GlobalClass.g_VisionResult = "1";
                                            GlobalClass.g_VisionObservation = _ReceiveResult.Split(',').ToList();

                                            C_ADH_X = Convert.ToDouble(GlobalClass.g_VisionObservation[3]);//Robot Destined X
                                            C_ADH_Y = Convert.ToDouble(GlobalClass.g_VisionObservation[4]);//Robot Destined Y
                                            C_ADH_C = Convert.ToDouble(GlobalClass.g_VisionObservation[5]);//Robot Destined Angle
                                        }
                                        else
                                        {
                                            GlobalClass.g_VisionResult = "0";
                                           // await Logger.WriteLogasTask(Logger.LogType.RunningLog, GlobalVariable.OperationMode.DryRun.ToString(), "Vision Sequence", " T22 - Receive failed ", " T22 - Receive failed ");
                                            //Throw Alarm Error***
                                        }
                                        #endregion
                                    }
                                    else
                                    {
                                        GlobalClass.g_VisionResult = "0";
                                        //await Logger.WriteLogasTask(Logger.LogType.RunningLog, GlobalVariable.OperationMode.DryRun.ToString(), "Vision Sequence", " T22 - Triggger Failed ", " T22 - Triggger Failed ");
                                        //Throw Alarm Error***
                                    }
                                    ClearVisionResults();
                                    #endregion
                                    #endregion
                                    #endregion
                                    break;
                                case "T24":
                                    #region CCD 1 & 2 Inspection After Peel Off for Robot Picking Orientation

                                    #region Interlock
                                    #endregion
                                    #region Action

                                    #region Trigger Command

                                    _TriggerCmd = $"A2,4,{DateTime.Now.ToString("yyyy/MM/dd_HH:mm:ss:ff")},{RobotSequence.RoboX_Pos}," +
                                        $"{RobotSequence.RoboY_Pos},{RobotSequence.Robo_Angle}";

                                    //_TriggerResult = GlobalVariable.SendAndReceiveAsync(ObjectList.Vision1, _TriggerCmd, 5000).GetAwaiter().GetResult();
                                    _TriggerResult = await SeqGlobalClass.Vision_TCPObj.TCPTrigger(_TriggerCmd, GlobalClass.g_VisionretryCount);

                                    #endregion
                                    if (TCPCommon.ChkTCPError(_TriggerResult) && _TriggerResult.Split(',')[0] == "A2" &&
                                        _TriggerResult.Split(',')[1] == "4" && _TriggerResult.Split(',')[2] == "1")
                                    {

                                        // await Logger.WriteLogasTask(Logger.LogType.RunningLog, GlobalVariable.OperationMode.DryRun.ToString(), "Vision Sequence", " T24 - Triggger Completed ", " T24 - Triggger Completed ");
                                        GlobalClass.g_VisionResult = "1";
                                        GlobalClass.g_VisionObservation = _ReceiveResult.Split(',').ToList();
                                        #region Receive
                                        _ReceiveCmd = $"R2,4,{DateTime.Now.ToString("yyyy/MM/dd_HH:mm:ss:ff")},{RobotSequence.RoboX_Pos}," +
                                            $"{RobotSequence.RoboY_Pos},{RobotSequence.Robo_Angle}";

                                        //_ReceiveResult = GlobalVariable.SendAndReceiveAsync(ObjectList.Vision1, _ReceiveCmd, 5000).GetAwaiter().GetResult();
                                        _ReceiveResult = await SeqGlobalClass.Vision_TCPObj.TCPTrigger(_ReceiveCmd, GlobalClass.g_VisionretryCount);

                                        if (TCPCommon.ChkTCPError(_ReceiveResult) && _ReceiveResult.Split(',')[0] == "R2" &&
                                            _ReceiveResult.Split(',')[1] == "4" && _ReceiveResult.Split(',')[2] == "1")
                                        {
                                            //await Logger.WriteLogasTask(Logger.LogType.RunningLog, GlobalVariable.OperationMode.DryRun.ToString(), "Vision Sequence", " T24 - Receive Completed ", " T24 - Receive Completed ");
                                            GlobalClass.g_VisionResult = "1";
                                            GlobalClass.g_VisionObservation = _ReceiveResult.Split(',').ToList();
                                        }
                                        else
                                        {
                                            GlobalClass.g_VisionResult = "0";
                                            // await Logger.WriteLogasTask(Logger.LogType.RunningLog, GlobalVariable.OperationMode.DryRun.ToString(), "Vision Sequence", " T24 - Receive failed ", " T24 - Receive failed ");
                                            //Throw Alarm Error***
                                        }
                                        #endregion
                                    }
                                    else
                                    {
                                        GlobalClass.g_VisionResult = "0";
                                        // await Logger.WriteLogasTask(Logger.LogType.RunningLog, GlobalVariable.OperationMode.DryRun.ToString(), "Vision Sequence", " T24 - Triggger Failed ", " T24 - Triggger Failed ");
                                        //Throw Alarm Error***
                                    }
                                    ClearVisionResults();
                                    #endregion
                                    #endregion
                                    break;
                                case "T51":
                                    #region CCD 5 Inspection at Vaccum Fixture Bottom Area

                                    #region Interlock
                                    #endregion
                                    #region Action

                                    #region Trigger Command

                                    _TriggerCmd = $"A5,1,{DateTime.Now.ToString("yyyy/MM/dd_HH:mm:ss:ff")}";

                                    //_TriggerResult = GlobalVariable.SendAndReceiveAsync(ObjectList.Vision5, _TriggerCmd, 5000).GetAwaiter().GetResult();
                                    _TriggerResult = await SeqGlobalClass.Vision_TCPObj.TCPTrigger(_TriggerCmd, GlobalClass.g_VisionretryCount);

                                    #endregion
                                    if (TCPCommon.ChkTCPError(_TriggerResult) && _TriggerResult.Split(',')[0] == "A5" &&
                                        _TriggerResult.Split(',')[1] == "1" && _TriggerResult.Split(',')[2] == "1")
                                    {
                                        GlobalClass.g_VisionResult = "1";
                                        GlobalClass.g_VisionObservation = _ReceiveResult.Split(',').ToList();
                                        // await Logger.WriteLogasTask(Logger.LogType.RunningLog, GlobalVariable.OperationMode.DryRun.ToString(), "Vision Sequence", " T51 - Triggger Completed ", " T51 - Triggger Completed ");
                                        #region Receive
                                        _ReceiveCmd = $"R5,1,{DateTime.Now.ToString("yyyy/MM/dd_HH:mm:ss:ff")}";

                                        //_ReceiveResult = GlobalVariable.SendAndReceiveAsync(ObjectList.Vision5, _ReceiveCmd, 5000).GetAwaiter().GetResult();
                                        _ReceiveResult = await SeqGlobalClass.Vision_TCPObj.TCPTrigger(_ReceiveCmd, GlobalClass.g_VisionretryCount);

                                        if (TCPCommon.ChkTCPError(_ReceiveResult) && _ReceiveResult.Split(',')[0] == "R5" &&
                                            _ReceiveResult.Split(',')[1] == "1" && _ReceiveResult.Split(',')[2] == "1")
                                        {
                                            //await Logger.WriteLogasTask(Logger.LogType.RunningLog, GlobalVariable.OperationMode.DryRun.ToString(), "Vision Sequence", " T51 - Receive Completed ", " T51 - Receive Completed ");
                                            GlobalClass.g_VisionResult = "1";
                                            GlobalClass.g_VisionObservation = _ReceiveResult.Split(',').ToList();
                                        }
                                        else
                                        {
                                            GlobalClass.g_VisionResult = "0";
                                            //await Logger.WriteLogasTask(Logger.LogType.RunningLog, GlobalVariable.OperationMode.DryRun.ToString(), "Vision Sequence", " T51 - Receive failed ", " T51 - Receive failed ");
                                            //Throw Alarm Error***
                                        }
                                        #endregion
                                    }
                                    else
                                    {
                                        GlobalClass.g_VisionResult = "0";
                                        //await Logger.WriteLogasTask(Logger.LogType.RunningLog, GlobalVariable.OperationMode.DryRun.ToString(), "Vision Sequence", " T51 - Triggger Failed ", " T51 - Triggger Failed ");
                                        //Throw Alarm Error***
                                    }
                                    ClearVisionResults();
                                    #endregion
                                    #endregion
                                    break;
                                case "T41":
                                    #region CCD 3 & 4 Inpsection with Light Mask

                                    #region Interlock
                                    #endregion
                                    #region Action

                                    #region Trigger Command

                                    _TriggerCmd = $"A4,1,{DateTime.Now.ToString("yyyy/MM/dd_HH:mm:ss:ff")},{GlobalClass.g_HSGBarcode},{GlobalClass.g_HSGColor}";

                                    //_TriggerResult = GlobalVariable.SendAndReceiveAsync(ObjectList.Vision3, _TriggerCmd, 5000).GetAwaiter().GetResult();
                                    _TriggerResult = await SeqGlobalClass.Vision_TCPObj.TCPTrigger(_TriggerCmd, GlobalClass.g_VisionretryCount);

                                    #endregion
                                    if (TCPCommon.ChkTCPError(_TriggerResult) && _TriggerResult.Split(',')[0] == "A4" &&
                                        _TriggerResult.Split(',')[1] == "1" && _TriggerResult.Split(',')[2] == "1")
                                    {
                                        GlobalClass.g_VisionResult = "1";
                                        GlobalClass.g_VisionObservation = _ReceiveResult.Split(',').ToList();
                                        //await Logger.WriteLogasTask(Logger.LogType.RunningLog, GlobalVariable.OperationMode.DryRun.ToString(), "Vision Sequence", " T41 - Triggger Completed ", " T41 - Triggger Completed ");
                                        #region Receive
                                        _ReceiveCmd = $"R4,1,{DateTime.Now.ToString("yyyy/MM/dd_HH:mm:ss:ff")},{GlobalClass.g_HSGBarcode}";

                                        //_ReceiveResult = GlobalVariable.SendAndReceiveAsync(ObjectList.Vision3, _ReceiveCmd, 5000).GetAwaiter().GetResult();
                                        _ReceiveResult = await SeqGlobalClass.Vision_TCPObj.TCPTrigger(_ReceiveCmd, GlobalClass.g_VisionretryCount);

                                        if (TCPCommon.ChkTCPError(_ReceiveResult) && _ReceiveResult.Split(',')[0] == "R4" &&
                                            _ReceiveResult.Split(',')[1] == "1" && _ReceiveResult.Split(',')[2] == "1")
                                        {
                                            //await Logger.WriteLogasTask(Logger.LogType.RunningLog, GlobalVariable.OperationMode.DryRun.ToString(), "Vision Sequence", " T41 - Receive Completed ", " T41 - Receive Completed ");
                                            GlobalClass.g_VisionResult = "1";
                                            GlobalClass.g_VisionObservation = _ReceiveResult.Split(',').ToList();
                                        }
                                        else
                                        {
                                            GlobalClass.g_VisionResult = "0";
                                            //await Logger.WriteLogasTask(Logger.LogType.RunningLog, GlobalVariable.OperationMode.DryRun.ToString(), "Vision Sequence", " T41 - Receive failed ", " T41 - Receive failed ");
                                            //Throw Alarm Error***
                                        }
                                        #endregion
                                    }
                                    else
                                    {
                                        GlobalClass.g_VisionResult = "0";
                                       // await Logger.WriteLogasTask(Logger.LogType.RunningLog, GlobalVariable.OperationMode.DryRun.ToString(), "Vision Sequence", " T41 - Triggger Failed ", " T41 - Triggger Failed ");
                                        //Throw Alarm Error***
                                    }
                                    ClearVisionResults();
                                    #endregion
                                    #endregion
                                    break;
                                case "T43":
                                    #region CCD 3 & 4 Inpsection without Light Mask

                                    #region Interlock
                                    #endregion
                                    #region Action

                                    #region Trigger Command

                                    _TriggerCmd = $"A4,3,{GlobalClass.g_HSGBarcode}";

                                    //_TriggerResult = GlobalVariable.SendAndReceiveAsync(ObjectList.Vision3, _TriggerCmd, 5000).GetAwaiter().GetResult();
                                    _TriggerResult = await SeqGlobalClass.Vision_TCPObj.TCPTrigger(_TriggerCmd, GlobalClass.g_VisionretryCount);

                                    #endregion
                                    if (TCPCommon.ChkTCPError(_TriggerResult) && _TriggerResult.Split(',')[0] == "A4" &&
                                        _TriggerResult.Split(',')[1] == "3" && _TriggerResult.Split(',')[2] == "1")
                                    {
                                        GlobalClass.g_VisionResult = "1";
                                        GlobalClass.g_VisionObservation = _TriggerResult.Split(',').ToList();
                                        //await Logger.WriteLogasTask(Logger.LogType.RunningLog, GlobalVariable.OperationMode.DryRun.ToString(), "Vision Sequence", " T43 - Triggger Completed ", " T43 - Triggger Completed ");
                                        #region Receive
                                        _ReceiveCmd = $"R4,3,{GlobalClass.g_HSGBarcode}";

                                        //_ReceiveResult = GlobalVariable.SendAndReceiveAsync(ObjectList.Vision3, _ReceiveCmd, 5000).GetAwaiter().GetResult();
                                        _ReceiveResult = await SeqGlobalClass.Vision_TCPObj.TCPTrigger(_ReceiveCmd, GlobalClass.g_VisionretryCount);

                                        if (TCPCommon.ChkTCPError(_ReceiveResult) && _ReceiveResult.Split(',')[0] == "R4" &&
                                            _ReceiveResult.Split(',')[1] == "3" && _ReceiveResult.Split(',')[2] == "1")
                                        {
                                            // await Logger.WriteLogasTask(Logger.LogType.RunningLog, GlobalVariable.OperationMode.DryRun.ToString(), "Vision Sequence", " T43 - Receive Completed ", " T43 - Receive Completed ");
                                            GlobalClass.g_VisionResult = "1";
                                            GlobalClass.g_VisionObservation = _ReceiveResult.Split(',').ToList();
                                        }
                                        else
                                        {
                                            GlobalClass.g_VisionResult = "0";
                                            // await Logger.WriteLogasTask(Logger.LogType.RunningLog, GlobalVariable.OperationMode.DryRun.ToString(), "Vision Sequence", " T43 - Receive failed ", " T43 - Receive failed ");
                                            //Throw Alarm Error***
                                        }
                                        #endregion
                                    }
                                    else
                                    {
                                        GlobalClass.g_VisionResult = "0";
                                        // await Logger.WriteLogasTask(Logger.LogType.RunningLog, GlobalVariable.OperationMode.DryRun.ToString(), "Vision Sequence", " T43 - Triggger Failed ", " T43 - Triggger Failed ");
                                        //Throw Alarm Error***
                                    }
                                    ClearVisionResults();
                                    #endregion
                                    #endregion
                                    break;
                                case "T44":
                                    #region CCD 3 & 4 Inspection for Robot Position Adjusts for Pressing
                                    #region Interlock
                                    #endregion
                                    #region Action

                                    #region Trigger Command

                                    _TriggerCmd = $"A4,4,{GlobalClass.g_HSGBarcode},{RobotSequence.RoboX_Pos}," +
                                        $"{RobotSequence.RoboY_Pos},{RobotSequence.Robo_Angle}";

                                    //_TriggerResult = GlobalVariable.SendAndReceiveAsync(ObjectList.Vision3, _TriggerCmd, 5000).GetAwaiter().GetResult();
                                    _TriggerResult = await SeqGlobalClass.Vision_TCPObj.TCPTrigger(_TriggerCmd, GlobalClass.g_VisionretryCount);

                                    #endregion
                                    if (TCPCommon.ChkTCPError(_TriggerResult) && _TriggerResult.Split(',')[0] == "A4" &&
                                        _TriggerResult.Split(',')[1] == "4" && _TriggerResult.Split(',')[2] == "1")
                                    {
                                        GlobalClass.g_VisionResult = "1";
                                        GlobalClass.g_VisionObservation = _TriggerResult.Split(',').ToList();

                                        C_ADH_X = Convert.ToDouble(GlobalClass.g_VisionObservation[3]);//Robot X Value
                                        C_ADH_Y = Convert.ToDouble(GlobalClass.g_VisionObservation[4]);//Robot Y Value
                                        C_ADH_C = Convert.ToDouble(GlobalClass.g_VisionObservation[5]);//Robot Angle
                                        IsClosedLoopOkay = Convert.ToBoolean(GlobalClass.g_VisionObservation[6]);
                                        // await Logger.WriteLogasTask(Logger.LogType.RunningLog, GlobalVariable.OperationMode.DryRun.ToString(), "Vision Sequence", " T44 - Triggger Completed ", " TT4421 - Triggger Completed ");
                                        #region Receive
                                        _ReceiveCmd = $"R4,4,{GlobalClass.g_HSGBarcode},{RobotSequence.RoboX_Pos}," +
                                            $"{RobotSequence.RoboY_Pos},{RobotSequence.Robo_Angle}";

                                        //_ReceiveResult = GlobalVariable.SendAndReceiveAsync(ObjectList.Vision3, _ReceiveCmd, 5000).GetAwaiter().GetResult();
                                        _ReceiveResult = await SeqGlobalClass.Vision_TCPObj.TCPTrigger(_ReceiveCmd, GlobalClass.g_VisionretryCount);

                                        if (TCPCommon.ChkTCPError(_ReceiveResult) && _ReceiveResult.Split(',')[0] == "R4" &&
                                            _ReceiveResult.Split(',')[1] == "4" && _ReceiveResult.Split(',')[2] == "1")
                                        {
                                            //await Logger.WriteLogasTask(Logger.LogType.RunningLog, GlobalVariable.OperationMode.DryRun.ToString(), "Vision Sequence", " T44 - Receive Completed ", " T44 - Receive Completed ");
                                            GlobalClass.g_VisionResult = "1";
                                            GlobalClass.g_VisionObservation = _ReceiveResult.Split(',').ToList();

                                            C_ADH_X = Convert.ToDouble(GlobalClass.g_VisionObservation[3]);//Robot X Value
                                            C_ADH_Y = Convert.ToDouble(GlobalClass.g_VisionObservation[4]);//Robot Y Value
                                            C_ADH_C = Convert.ToDouble(GlobalClass.g_VisionObservation[5]);//Robot Angle
                                            IsClosedLoopOkay = Convert.ToBoolean(GlobalClass.g_VisionObservation[6]);
                                        }
                                        else
                                        {
                                            GlobalClass.g_VisionResult = "0";
                                            //await Logger.WriteLogasTask(Logger.LogType.RunningLog, GlobalVariable.OperationMode.DryRun.ToString(), "Vision Sequence", " T44 - Receive failed ", " T44 - Receive failed ");
                                            //Throw Alarm Error***
                                        }
                                        #endregion
                                    }
                                    else
                                    {
                                        GlobalClass.g_VisionResult = "0";
                                        // await Logger.WriteLogasTask(Logger.LogType.RunningLog, GlobalVariable.OperationMode.DryRun.ToString(), "Vision Sequence", " T44 - Triggger Failed ", " T44 - Triggger Failed ");
                                        //Throw Alarm Error***
                                    }
                                    ClearVisionResults();
                                    #endregion
                                    #endregion
                                    break;
                                case "T71":
                                    #region CCD 6 & 7 Inpsection with Light Mask

                                    #region Interlock
                                    #endregion
                                    #region Action

                                    #region Trigger Command

                                    _TriggerCmd = $"A7,1,{DateTime.Now.ToString("yyyy/MM/dd_HH:mm:ss:ff")},{GlobalClass.g_HSGBarcode},{GlobalClass.g_HSGColor}";

                                    //_TriggerResult = GlobalVariable.SendAndReceiveAsync(ObjectList.Vision3, _TriggerCmd, 5000).GetAwaiter().GetResult();
                                    _TriggerResult = await SeqGlobalClass.Vision_TCPObj.TCPTrigger(_TriggerCmd, GlobalClass.g_VisionretryCount);

                                    #endregion
                                    if (TCPCommon.ChkTCPError(_TriggerResult) && _TriggerResult.Split(',')[0] == "A7" &&
                                        _TriggerResult.Split(',')[1] == "1" && _TriggerResult.Split(',')[2] == "1")
                                    {
                                        GlobalClass.g_VisionResult = "1";
                                        GlobalClass.g_VisionObservation = _ReceiveResult.Split(',').ToList();
                                        //await Logger.WriteLogasTask(Logger.LogType.RunningLog, GlobalVariable.OperationMode.DryRun.ToString(), "Vision Sequence", " T41 - Triggger Completed ", " T41 - Triggger Completed ");
                                        #region Receive
                                        _ReceiveCmd = $"R4,1,{DateTime.Now.ToString("yyyy/MM/dd_HH:mm:ss:ff")},{GlobalClass.g_HSGBarcode}";

                                        //_ReceiveResult = GlobalVariable.SendAndReceiveAsync(ObjectList.Vision3, _ReceiveCmd, 5000).GetAwaiter().GetResult();
                                        _ReceiveResult = await SeqGlobalClass.Vision_TCPObj.TCPTrigger(_ReceiveCmd, GlobalClass.g_VisionretryCount);

                                        if (TCPCommon.ChkTCPError(_ReceiveResult) && _ReceiveResult.Split(',')[0] == "R4" &&
                                            _ReceiveResult.Split(',')[1] == "1" && _ReceiveResult.Split(',')[2] == "1")
                                        {
                                            //await Logger.WriteLogasTask(Logger.LogType.RunningLog, GlobalVariable.OperationMode.DryRun.ToString(), "Vision Sequence", " T41 - Receive Completed ", " T41 - Receive Completed ");
                                            GlobalClass.g_VisionResult = "1";
                                            GlobalClass.g_VisionObservation = _ReceiveResult.Split(',').ToList();
                                        }
                                        else
                                        {
                                            GlobalClass.g_VisionResult = "0";
                                            //await Logger.WriteLogasTask(Logger.LogType.RunningLog, GlobalVariable.OperationMode.DryRun.ToString(), "Vision Sequence", " T41 - Receive failed ", " T41 - Receive failed ");
                                            //Throw Alarm Error***
                                        }
                                        #endregion
                                    }
                                    else
                                    {
                                        GlobalClass.g_VisionResult = "0";
                                        // await Logger.WriteLogasTask(Logger.LogType.RunningLog, GlobalVariable.OperationMode.DryRun.ToString(), "Vision Sequence", " T41 - Triggger Failed ", " T41 - Triggger Failed ");
                                        //Throw Alarm Error***
                                    }
                                    ClearVisionResults();
                                    #endregion
                                    #endregion
                                    break;
                                case "T73":
                                    #region CCD 6 & 7 Inpsection without Light Mask

                                    #region Interlock
                                    #endregion
                                    #region Action

                                    #region Trigger Command

                                    _TriggerCmd = $"A7,3,{GlobalClass.g_HSGBarcode}";

                                    //_TriggerResult = GlobalVariable.SendAndReceiveAsync(ObjectList.Vision3, _TriggerCmd, 5000).GetAwaiter().GetResult();
                                    _TriggerResult = await SeqGlobalClass.Vision_TCPObj.TCPTrigger(_TriggerCmd, GlobalClass.g_VisionretryCount);

                                    #endregion
                                    if (TCPCommon.ChkTCPError(_TriggerResult) && _TriggerResult.Split(',')[0] == "A7" &&
                                        _TriggerResult.Split(',')[1] == "3" && _TriggerResult.Split(',')[2] == "1")
                                    {
                                        GlobalClass.g_VisionResult = "1";
                                        GlobalClass.g_VisionObservation = _TriggerResult.Split(',').ToList();
                                        //await Logger.WriteLogasTask(Logger.LogType.RunningLog, GlobalVariable.OperationMode.DryRun.ToString(), "Vision Sequence", " T43 - Triggger Completed ", " T43 - Triggger Completed ");
                                        #region Receive
                                        _ReceiveCmd = $"R4,3,{GlobalClass.g_HSGBarcode}";

                                        //_ReceiveResult = GlobalVariable.SendAndReceiveAsync(ObjectList.Vision3, _ReceiveCmd, 5000).GetAwaiter().GetResult();
                                        _ReceiveResult = await SeqGlobalClass.Vision_TCPObj.TCPTrigger(_ReceiveCmd, GlobalClass.g_VisionretryCount);

                                        if (TCPCommon.ChkTCPError(_ReceiveResult) && _ReceiveResult.Split(',')[0] == "R4" &&
                                            _ReceiveResult.Split(',')[1] == "3" && _ReceiveResult.Split(',')[2] == "1")
                                        {
                                            // await Logger.WriteLogasTask(Logger.LogType.RunningLog, GlobalVariable.OperationMode.DryRun.ToString(), "Vision Sequence", " T43 - Receive Completed ", " T43 - Receive Completed ");
                                            GlobalClass.g_VisionResult = "1";
                                            GlobalClass.g_VisionObservation = _ReceiveResult.Split(',').ToList();
                                        }
                                        else
                                        {
                                            GlobalClass.g_VisionResult = "0";
                                            // await Logger.WriteLogasTask(Logger.LogType.RunningLog, GlobalVariable.OperationMode.DryRun.ToString(), "Vision Sequence", " T43 - Receive failed ", " T43 - Receive failed ");
                                            //Throw Alarm Error***
                                        }
                                        #endregion
                                    }
                                    else
                                    {
                                        GlobalClass.g_VisionResult = "0";
                                        // await Logger.WriteLogasTask(Logger.LogType.RunningLog, GlobalVariable.OperationMode.DryRun.ToString(), "Vision Sequence", " T43 - Triggger Failed ", " T43 - Triggger Failed ");
                                        //Throw Alarm Error***
                                    }
                                    ClearVisionResults();
                                    #endregion
                                    #endregion
                                    break;
                                case "T74":
                                    #region CCD 6 & 7 Inspection for Robot Position Adjusts for Pressing
                                    #region Interlock
                                    #endregion
                                    #region Action

                                    #region Trigger Command

                                    _TriggerCmd = $"A7,4,{GlobalClass.g_HSGBarcode},{RobotSequence.RoboX_Pos}," +
                                        $"{RobotSequence.RoboY_Pos},{RobotSequence.Robo_Angle}";

                                    //_TriggerResult = GlobalVariable.SendAndReceiveAsync(ObjectList.Vision3, _TriggerCmd, 5000).GetAwaiter().GetResult();
                                    _TriggerResult = await SeqGlobalClass.Vision_TCPObj.TCPTrigger(_TriggerCmd, GlobalClass.g_VisionretryCount);

                                    #endregion
                                    if (TCPCommon.ChkTCPError(_TriggerResult) && _TriggerResult.Split(',')[0] == "A7" &&
                                        _TriggerResult.Split(',')[1] == "4" && _TriggerResult.Split(',')[2] == "1")
                                    {
                                        GlobalClass.g_VisionResult = "1";
                                        GlobalClass.g_VisionObservation = _TriggerResult.Split(',').ToList();

                                        C_ADH_X = Convert.ToDouble(GlobalClass.g_VisionObservation[3]);//Robot X Value
                                        C_ADH_Y = Convert.ToDouble(GlobalClass.g_VisionObservation[4]);//Robot Y Value
                                        C_ADH_C = Convert.ToDouble(GlobalClass.g_VisionObservation[5]);//Robot Angle
                                        IsClosedLoopOkay = Convert.ToBoolean(GlobalClass.g_VisionObservation[6]);
                                        // await Logger.WriteLogasTask(Logger.LogType.RunningLog, GlobalVariable.OperationMode.DryRun.ToString(), "Vision Sequence", " T44 - Triggger Completed ", " TT4421 - Triggger Completed ");
                                        #region Receive
                                        _ReceiveCmd = $"R4,4,{GlobalClass.g_HSGBarcode},{RobotSequence.RoboX_Pos}," +
                                            $"{RobotSequence.RoboY_Pos},{RobotSequence.Robo_Angle}";

                                        //_ReceiveResult = GlobalVariable.SendAndReceiveAsync(ObjectList.Vision3, _ReceiveCmd, 5000).GetAwaiter().GetResult();
                                        _ReceiveResult = await SeqGlobalClass.Vision_TCPObj.TCPTrigger(_ReceiveCmd, GlobalClass.g_VisionretryCount);

                                        if (TCPCommon.ChkTCPError(_ReceiveResult) && _ReceiveResult.Split(',')[0] == "R4" &&
                                            _ReceiveResult.Split(',')[1] == "4" && _ReceiveResult.Split(',')[2] == "1")
                                        {
                                            //await Logger.WriteLogasTask(Logger.LogType.RunningLog, GlobalVariable.OperationMode.DryRun.ToString(), "Vision Sequence", " T44 - Receive Completed ", " T44 - Receive Completed ");
                                            GlobalClass.g_VisionResult = "1";
                                            GlobalClass.g_VisionObservation = _ReceiveResult.Split(',').ToList();

                                            C_ADH_X = Convert.ToDouble(GlobalClass.g_VisionObservation[3]);//Robot X Value
                                            C_ADH_Y = Convert.ToDouble(GlobalClass.g_VisionObservation[4]);//Robot Y Value
                                            C_ADH_C = Convert.ToDouble(GlobalClass.g_VisionObservation[5]);//Robot Angle
                                            IsClosedLoopOkay = Convert.ToBoolean(GlobalClass.g_VisionObservation[6]);
                                        }
                                        else
                                        {
                                            GlobalClass.g_VisionResult = "0";
                                            //await Logger.WriteLogasTask(Logger.LogType.RunningLog, GlobalVariable.OperationMode.DryRun.ToString(), "Vision Sequence", " T44 - Receive failed ", " T44 - Receive failed ");
                                            //Throw Alarm Error***
                                        }
                                        #endregion
                                    }
                                    else
                                    {
                                        GlobalClass.g_VisionResult = "0";
                                        // await Logger.WriteLogasTask(Logger.LogType.RunningLog, GlobalVariable.OperationMode.DryRun.ToString(), "Vision Sequence", " T44 - Triggger Failed ", " T44 - Triggger Failed ");
                                        //Throw Alarm Error***
                                    }
                                    ClearVisionResults();
                                    #endregion
                                    #endregion
                                    break;
                                case "T83":
                                    #region CCD 8 - Final Inspection
                                    #region Interlock
                                    #endregion
                                    #region Action

                                    #region Trigger Command

                                    _TriggerCmd = $"A8,3,{GlobalClass.g_CarrierBarcode},{GlobalClass.g_ProductID}," +
                                        $"{GlobalClass.g_HSGBarcode},{GlobalClass.g_XTHBarcode}";

                                    //_TriggerResult = GlobalVariable.SendAndReceiveAsync(ObjectList.Vision6, _TriggerCmd, 5000).GetAwaiter().GetResult();
                                    _TriggerResult = await SeqGlobalClass.Vision_TCPObj.TCPTrigger(_TriggerCmd, GlobalClass.g_VisionretryCount);

                                    #endregion
                                    if (TCPCommon.ChkTCPError(_TriggerResult) && _TriggerResult.Split(',')[0] == "A8" &&
                                        _TriggerResult.Split(',')[1] == "3" && _TriggerResult.Split(',')[2] == "1")
                                    {

                                        //await Logger.WriteLogasTask(Logger.LogType.RunningLog, GlobalVariable.OperationMode.DryRun.ToString(), "Vision Sequence", " T63 - Triggger Completed ", " T63 - Triggger Completed ");
                                        #region Receive
                                        _ReceiveCmd = $"R8,3";

                                        //_ReceiveResult = GlobalVariable.SendAndReceiveAsync(ObjectList.Vision6, _ReceiveCmd, 5000).GetAwaiter().GetResult();
                                        _ReceiveResult = await SeqGlobalClass.Vision_TCPObj.TCPTrigger(_ReceiveCmd, GlobalClass.g_VisionretryCount);

                                        if (TCPCommon.ChkTCPError(_ReceiveResult) && _ReceiveResult.Split(',')[0] == "R8" &&
                                            _ReceiveResult.Split(',')[1] == "3" && _ReceiveResult.Split(',')[2] == "1")
                                        {
                                            //await Logger.WriteLogasTask(Logger.LogType.RunningLog, GlobalVariable.OperationMode.DryRun.ToString(), "Vision Sequence", " T63 - Receive Completed ", " T63 - Receive Completed ");
                                            GlobalClass.g_VisionResult = "1";
                                            GlobalClass.g_VisionObservation = _ReceiveResult.Split(',').ToList();
                                        }
                                        else
                                        {
                                            GlobalClass.g_VisionResult = "0";
                                            //await Logger.WriteLogasTask(Logger.LogType.RunningLog, GlobalVariable.OperationMode.DryRun.ToString(), "Vision Sequence", " T63 - Receive failed ", " T63 - Receive failed ");
                                            //Throw Alarm Error***
                                        }
                                        #endregion
                                    }
                                    else
                                    {
                                        GlobalClass.g_VisionResult = "0";
                                       // await Logger.WriteLogasTask(Logger.LogType.RunningLog, GlobalVariable.OperationMode.DryRun.ToString(), "Vision Sequence", " T63 - Triggger Failed ", " T63 - Triggger Failed ");
                                        //Throw Alarm Error***
                                    }
                                    ClearVisionResults();
                                    #endregion
                                    #endregion
                                    break;


                                #region Calibration Sequence
                                #region Cam 3 & 4 Calibration Process & Cam 6 & 7 Calibration Process
                                case "VIS1CALIBSTART":
                                    #region Vision 1 Calibration Start for CCD 3 & 4
                                    #region Interlock
                                    #endregion
                                    #region Action
                                    #region Trigger Command
                                    _TriggerCmd = "SC,1,1,4,11";

                                    _TriggerResult = await SeqGlobalClass.Vision_TCPObj.TCPTrigger(_TriggerCmd, GlobalClass.g_VisionretryCount);

                                    #endregion

                                    if (TCPCommon.ChkTCPError(_TriggerResult) && _TriggerResult.Split(',')[0] == "SC" &&
                                        _TriggerResult.Split(',')[1].Trim() == "1")
                                    {
                                        //await Logger.WriteLogasTask(Logger.LogType.RunningLog, GlobalVariable.OperationMode.DryRun.ToString(), "Vision Sequence", " VIS1CALIBSTART - Triggger Completed ", " VIS1CALIBSTART - Triggger Completed ");
                                        GlobalClass.g_VisionResult = "1";
                                        #region Receive Command
                                        #endregion
                                    }
                                    else
                                    {
                                        GlobalClass.g_VisionResult = "0";
                                        //await Logger.WriteLogasTask(Logger.LogType.RunningLog, GlobalVariable.OperationMode.DryRun.ToString(), "Vision Sequence", " VIS1CALIBSTART - Triggger Failed ", " VIS1CALIBSTART - Triggger Failed ");
                                        //Throw Alarm Error***
                                    }
                                    ClearVisionResults();
                                    #endregion
                                    #endregion
                                    break;
                                case "VIS2CALIBSTART":
                                    #region Vision 2 Calibration Start for CCD 6 & 7

                                    #region Interlock
                                    #endregion
                                    #region Action

                                    #region Trigger Command
                                    _TriggerCmd = "SC,2,1,4,11";

                                    _TriggerResult = await SeqGlobalClass.Vision_TCPObj.TCPTrigger(_TriggerCmd, GlobalClass.g_VisionretryCount);

                                    #endregion

                                    if (TCPCommon.ChkTCPError(_TriggerResult) && _TriggerResult.Split(',')[0] == "C2" &&
                                        _TriggerResult.Split(',')[1].Trim() == "1")
                                    {
                                        //await Logger.WriteLogasTask(Logger.LogType.RunningLog, GlobalVariable.OperationMode.DryRun.ToString(), "Vision Sequence", " VIS2CALIBSTART - Triggger Completed ", " VIS2CALIBSTART - Triggger Completed ");
                                        GlobalClass.g_VisionResult = "1";
                                        #region Receive Command
                                        #endregion
                                    }
                                    else
                                    {
                                        GlobalClass.g_VisionResult = "0";
                                        //await Logger.WriteLogasTask(Logger.LogType.RunningLog, GlobalVariable.OperationMode.DryRun.ToString(), "Vision Sequence", " VIS2CALIBSTART - Triggger Failed ", " VIS2CALIBSTART - Triggger Failed ");
                                        //Throw Alarm Error***
                                    }
                                    ClearVisionResults();
                                    #endregion
                                    #endregion
                                    break;
                                #endregion
                                #region Cam 1,2 and Cam 5 Calibration Process
                                case "VIS3CALIBSTART":
                                    #region Vision 3 Calibration Start for CCD 1 & 2

                                    #region Interlock
                                    #endregion
                                    #region Action

                                    #region Trigger Command
                                    _TriggerCmd = $"C3,{RobotSequence.RoboX_Pos},{RobotSequence.RoboY_Pos}," +
                                        $"{RobotSequence.Robo_Angle}";

                                    _TriggerResult = await SeqGlobalClass.Vision_TCPObj.TCPTrigger(_TriggerCmd, GlobalClass.g_VisionretryCount);

                                    #endregion

                                    if (TCPCommon.ChkTCPError(_TriggerResult) && _TriggerResult.Split(',')[0] == "C3" &&
                                        _TriggerResult.Split(',')[1].Trim() == "1")
                                    {
                                        //await Logger.WriteLogasTask(Logger.LogType.RunningLog, GlobalVariable.OperationMode.DryRun.ToString(), "Vision Sequence", " VIS3CALIBSTART - Triggger Completed ", " VIS3CALIBSTART - Triggger Completed ");
                                        GlobalClass.g_VisionResult = "1";
                                        #region Receive Command
                                        #endregion
                                    }
                                    else
                                    {
                                        GlobalClass.g_VisionResult = "0";
                                        //await Logger.WriteLogasTask(Logger.LogType.RunningLog, GlobalVariable.OperationMode.DryRun.ToString(), "Vision Sequence", " VIS3CALIBSTART - Triggger Failed ", " VIS3CALIBSTART - Triggger Failed ");
                                        //Throw Alarm Error***
                                    }
                                    ClearVisionResults();
                                    #endregion
                                    #endregion
                                    break;
                                case "VIS3CALIBSTART1":
                                    #region Vision 3-1 Calibration Start

                                    #region Interlock
                                    #endregion
                                    #region Action

                                    #region Trigger Command
                                    _TriggerCmd = $"C3,{RobotSequence.RoboX_Pos},{RobotSequence.RoboY_Pos}" +
                                        $",{RobotSequence.Robo_Angle}";

                                    _TriggerResult = await SeqGlobalClass.Vision_TCPObj.TCPTrigger(_TriggerCmd, GlobalClass.g_VisionretryCount);

                                    #endregion

                                    if (TCPCommon.ChkTCPError(_TriggerResult) && _TriggerResult.Split(',')[0] == "C3" &&
                                        _TriggerResult.Split(',')[1].Trim() == "1")
                                    {
                                        //await Logger.WriteLogasTask(Logger.LogType.RunningLog, GlobalVariable.OperationMode.DryRun.ToString(), "Vision Sequence", " VIS3CALIBSTART1 - Triggger Completed ", " VIS3CALIBSTART1 - Triggger Completed ");
                                        GlobalClass.g_VisionResult = "1";
                                        #region Receive Command
                                        #endregion
                                    }
                                    else
                                    {
                                        GlobalClass.g_VisionResult = "0";
                                        //await Logger.WriteLogasTask(Logger.LogType.RunningLog, GlobalVariable.OperationMode.DryRun.ToString(), "Vision Sequence", " VIS3CALIBSTART1 - Triggger Failed ", " VIS3CALIBSTART1 - Triggger Failed ");
                                        //Throw Alarm Error***
                                    }
                                    ClearVisionResults();
                                    #endregion
                                    #endregion
                                    break;
                                case "VIS3CALIBSTART2":
                                    #region Vision 3-2 Calibration Start

                                    #region Interlock
                                    #endregion
                                    #region Action

                                    #region Trigger Command
                                    _TriggerCmd = $"C3,{RobotSequence.RoboX_Pos},{RobotSequence.RoboY_Pos}" +
                                        $",{RobotSequence.Robo_Angle}";

                                    _TriggerResult = await SeqGlobalClass.Vision_TCPObj.TCPTrigger(_TriggerCmd, GlobalClass.g_VisionretryCount);

                                    #endregion

                                    if (TCPCommon.ChkTCPError(_TriggerResult) && _TriggerResult.Split(',')[0] == "C3" &&
                                        _TriggerResult.Split(',')[1].Trim() == "1")
                                    {
                                       // await Logger.WriteLogasTask(Logger.LogType.RunningLog, GlobalVariable.OperationMode.DryRun.ToString(), "Vision Sequence", " VIS3CALIBSTART2 - Triggger Completed ", " VIS3CALIBSTART2 - Triggger Completed ");
                                        GlobalClass.g_VisionResult = "1";
                                        #region Receive Command
                                        #endregion
                                    }
                                    else
                                    {
                                        GlobalClass.g_VisionResult = "0";
                                        //await Logger.WriteLogasTask(Logger.LogType.RunningLog, GlobalVariable.OperationMode.DryRun.ToString(), "Vision Sequence", " VIS3CALIBSTART2 - Triggger Failed ", " VIS3CALIBSTART2 - Triggger Failed ");
                                        //Throw Alarm Error***
                                    }
                                    ClearVisionResults();
                                    #endregion
                                    #endregion
                                    break;
                                case "VIS3CALIBSTART3":
                                    #region Vision 3-3 Calibration Start

                                    #region Interlock
                                    #endregion
                                    #region Action

                                    #region Trigger Command
                                    _TriggerCmd = $"C3,{RobotSequence.RoboX_Pos},{RobotSequence.RoboY_Pos}" +
                                        $",{RobotSequence.Robo_Angle}";

                                    _TriggerResult = await SeqGlobalClass.Vision_TCPObj.TCPTrigger(_TriggerCmd, GlobalClass.g_VisionretryCount);

                                    #endregion

                                    if (TCPCommon.ChkTCPError(_TriggerResult) && _TriggerResult.Split(',')[0] == "C3" &&
                                        _TriggerResult.Split(',')[1].Trim() == "1")
                                    {
                                        //await Logger.WriteLogasTask(Logger.LogType.RunningLog, GlobalVariable.OperationMode.DryRun.ToString(), "Vision Sequence", " VIS3CALIBSTART3 - Triggger Completed ", " VIS3CALIBSTART3 - Triggger Completed ");
                                        GlobalClass.g_VisionResult = "1";
                                        #region Receive Command
                                        #endregion
                                    }
                                    else
                                    {
                                        GlobalClass.g_VisionResult = "0";
                                        //await Logger.WriteLogasTask(Logger.LogType.RunningLog, GlobalVariable.OperationMode.DryRun.ToString(), "Vision Sequence", " VIS3CALIBSTART3 - Triggger Failed ", " VIS3CALIBSTART3 - Triggger Failed ");
                                        //Throw Alarm Error***
                                    }
                                    ClearVisionResults();
                                    #endregion
                                    #endregion
                                    break;
                                case "VIS3CALIBSTART4":
                                    #region Vision 3-4 Calibration Start

                                    #region Interlock
                                    #endregion
                                    #region Action

                                    #region Trigger Command
                                    _TriggerCmd = $"C3,{RobotSequence.RoboX_Pos},{RobotSequence.RoboY_Pos}" +
                                        $",{RobotSequence.Robo_Angle}";

                                    _TriggerResult = await SeqGlobalClass.Vision_TCPObj.TCPTrigger(_TriggerCmd, GlobalClass.g_VisionretryCount);

                                    #endregion

                                    if (TCPCommon.ChkTCPError(_TriggerResult) && _TriggerResult.Split(',')[0] == "C3" &&
                                        _TriggerResult.Split(',')[1].Trim() == "1")
                                    {
                                        //await Logger.WriteLogasTask(Logger.LogType.RunningLog, GlobalVariable.OperationMode.DryRun.ToString(), "Vision Sequence", " VIS3CALIBSTART4 - Triggger Completed ", " VIS3CALIBSTART4 - Triggger Completed ");
                                        GlobalClass.g_VisionResult = "1";
                                        #region Receive Command
                                        #endregion
                                    }
                                    else
                                    {
                                        GlobalClass.g_VisionResult = "0";
                                       // await Logger.WriteLogasTask(Logger.LogType.RunningLog, GlobalVariable.OperationMode.DryRun.ToString(), "Vision Sequence", " VIS3CALIBSTART4 - Triggger Failed ", " VIS3CALIBSTART4 - Triggger Failed ");
                                        //Throw Alarm Error***
                                    }
                                    ClearVisionResults();
                                    #endregion
                                    #endregion
                                    break;
                                case "VIS3CALIBSTART5":
                                    #region Vision 3-5 Calibration Start

                                    #region Interlock
                                    #endregion
                                    #region Action

                                    #region Trigger Command
                                    _TriggerCmd = $"C3,{RobotSequence.RoboX_Pos},{RobotSequence.RoboY_Pos}" +
                                        $",{RobotSequence.Robo_Angle}";

                                    _TriggerResult = await SeqGlobalClass.Vision_TCPObj.TCPTrigger(_TriggerCmd, GlobalClass.g_VisionretryCount);

                                    #endregion

                                    if (TCPCommon.ChkTCPError(_TriggerResult) && _TriggerResult.Split(',')[0] == "C3" &&
                                        _TriggerResult.Split(',')[1].Trim() == "1")
                                    {
                                        //await Logger.WriteLogasTask(Logger.LogType.RunningLog, GlobalVariable.OperationMode.DryRun.ToString(), "Vision Sequence", " VIS3CALIBSTART5 - Triggger Completed ", " VIS3CALIBSTART5 - Triggger Completed ");
                                        GlobalClass.g_VisionResult = "1";
                                        #region Receive Command
                                        #endregion
                                    }
                                    else
                                    {
                                        GlobalClass.g_VisionResult = "0";
                                       // await Logger.WriteLogasTask(Logger.LogType.RunningLog, GlobalVariable.OperationMode.DryRun.ToString(), "Vision Sequence", " VIS3CALIBSTART5 - Triggger Failed ", " VIS3CALIBSTART5 - Triggger Failed ");
                                        //Throw Alarm Error***
                                    }
                                    ClearVisionResults();
                                    #endregion
                                    #endregion
                                    break;
                                case "VIS3CALIBSTART6":
                                    #region Vision 3-6 Calibration Start

                                    #region Interlock
                                    #endregion
                                    #region Action

                                    #region Trigger Command
                                    _TriggerCmd = $"C3,{RobotSequence.RoboX_Pos},{RobotSequence.RoboY_Pos}" +
                                        $",{RobotSequence.Robo_Angle}";

                                    _TriggerResult = await SeqGlobalClass.Vision_TCPObj.TCPTrigger(_TriggerCmd, GlobalClass.g_VisionretryCount);

                                    #endregion

                                    if (TCPCommon.ChkTCPError(_TriggerResult) && _TriggerResult.Split(',')[0] == "C3" &&
                                        _TriggerResult.Split(',')[1].Trim() == "1")
                                    {
                                        //await Logger.WriteLogasTask(Logger.LogType.RunningLog, GlobalVariable.OperationMode.DryRun.ToString(), "Vision Sequence", " VIS3CALIBSTART6 - Triggger Completed ", " VIS3CALIBSTART6 - Triggger Completed ");
                                        GlobalClass.g_VisionResult = "1";
                                        #region Receive Command
                                        #endregion
                                    }
                                    else
                                    {
                                        GlobalClass.g_VisionResult = "0";
                                        //await Logger.WriteLogasTask(Logger.LogType.RunningLog, GlobalVariable.OperationMode.DryRun.ToString(), "Vision Sequence", " VIS3CALIBSTART6 - Triggger Failed ", " VIS3CALIBSTART6 - Triggger Failed ");
                                        //Throw Alarm Error***
                                    }
                                    ClearVisionResults();
                                    #endregion
                                    #endregion
                                    break;
                                case "VIS3CALIBSTART7":
                                    #region Vision 3-7 Calibration Start

                                    #region Interlock
                                    #endregion
                                    #region Action

                                    #region Trigger Command
                                    _TriggerCmd = $"C3,{RobotSequence.RoboX_Pos},{RobotSequence.RoboY_Pos}" +
                                        $",{RobotSequence.Robo_Angle}";

                                    _TriggerResult = await SeqGlobalClass.Vision_TCPObj.TCPTrigger(_TriggerCmd, GlobalClass.g_VisionretryCount);

                                    #endregion

                                    if (TCPCommon.ChkTCPError(_TriggerResult) && _TriggerResult.Split(',')[0] == "C3" &&
                                        _TriggerResult.Split(',')[1].Trim() == "1")
                                    {
                                       // await Logger.WriteLogasTask(Logger.LogType.RunningLog, GlobalVariable.OperationMode.DryRun.ToString(), "Vision Sequence", " VIS3CALIBSTART7 - Triggger Completed ", " VIS3CALIBSTART7 - Triggger Completed ");
                                        GlobalClass.g_VisionResult = "1";
                                        #region Receive Command
                                        #endregion
                                    }
                                    else
                                    {
                                        GlobalClass.g_VisionResult = "0";
                                        //await Logger.WriteLogasTask(Logger.LogType.RunningLog, GlobalVariable.OperationMode.DryRun.ToString(), "Vision Sequence", " VIS3CALIBSTART7 - Triggger Failed ", " VIS3CALIBSTART7 - Triggger Failed ");
                                        //Throw Alarm Error***
                                    }
                                    ClearVisionResults();
                                    #endregion
                                    #endregion
                                    break;
                                case "VIS3CALIBSTART8":
                                    #region Vision 3-8 Calibration Start

                                    #region Interlock
                                    #endregion
                                    #region Action

                                    #region Trigger Command
                                    _TriggerCmd = $"C3,{RobotSequence.RoboX_Pos},{RobotSequence.RoboY_Pos}" +
                                        $",{RobotSequence.Robo_Angle}";

                                    _TriggerResult = await SeqGlobalClass.Vision_TCPObj.TCPTrigger(_TriggerCmd, GlobalClass.g_VisionretryCount);

                                    #endregion

                                    if (TCPCommon.ChkTCPError(_TriggerResult) && _TriggerResult.Split(',')[0] == "C3" &&
                                        _TriggerResult.Split(',')[1].Trim() == "1")
                                    {
                                        //await Logger.WriteLogasTask(Logger.LogType.RunningLog, GlobalVariable.OperationMode.DryRun.ToString(), "Vision Sequence", " VIS3CALIBSTART8 - Triggger Completed ", " VIS3CALIBSTART8 - Triggger Completed ");
                                        GlobalClass.g_VisionResult = "1";
                                        #region Receive Command
                                        #endregion
                                    }
                                    else
                                    {
                                        GlobalClass.g_VisionResult = "0";
                                       // await Logger.WriteLogasTask(Logger.LogType.RunningLog, GlobalVariable.OperationMode.DryRun.ToString(), "Vision Sequence", " VIS3CALIBSTART8 - Triggger Failed ", " VIS3CALIBSTART8 - Triggger Failed ");
                                        //Throw Alarm Error***
                                    }
                                    ClearVisionResults();
                                    #endregion
                                    #endregion
                                    break;
                                case "VIS3CALIBSTART9":
                                    #region Vision 3-9 Calibration Start

                                    #region Interlock
                                    #endregion
                                    #region Action

                                    #region Trigger Command
                                    _TriggerCmd = $"C3,{RobotSequence.RoboX_Pos},{RobotSequence.RoboY_Pos}" +
                                        $",{RobotSequence.Robo_Angle}";

                                    _TriggerResult = await SeqGlobalClass.Vision_TCPObj.TCPTrigger(_TriggerCmd, GlobalClass.g_VisionretryCount);

                                    #endregion

                                    if (TCPCommon.ChkTCPError(_TriggerResult) && _TriggerResult.Split(',')[0] == "C3" &&
                                        _TriggerResult.Split(',')[1].Trim() == "1")
                                    {
                                        //await Logger.WriteLogasTask(Logger.LogType.RunningLog, GlobalVariable.OperationMode.DryRun.ToString(), "Vision Sequence", " VIS3CALIBSTART9 - Triggger Completed ", " VIS3CALIBSTART9 - Triggger Completed ");
                                        GlobalClass.g_VisionResult = "1";
                                        #region Receive Command
                                        #endregion
                                    }
                                    else
                                    {
                                        GlobalClass.g_VisionResult = "0";
                                        //await Logger.WriteLogasTask(Logger.LogType.RunningLog, GlobalVariable.OperationMode.DryRun.ToString(), "Vision Sequence", " VIS3CALIBSTART9 - Triggger Failed ", " VIS3CALIBSTART9 - Triggger Failed ");
                                        //Throw Alarm Error***
                                    }
                                    ClearVisionResults();
                                    #endregion
                                    #endregion
                                    break;
                                case "VIS3CALIBSTART10":
                                    #region Vision 3-10 Calibration Start

                                    #region Interlock
                                    #endregion
                                    #region Action

                                    #region Trigger Command
                                    _TriggerCmd = $"C3,{RobotSequence.RoboX_Pos},{RobotSequence.RoboY_Pos}" +
                                        $",{RobotSequence.Robo_Angle}";

                                    _TriggerResult = await SeqGlobalClass.Vision_TCPObj.TCPTrigger(_TriggerCmd, GlobalClass.g_VisionretryCount);

                                    #endregion

                                    if (TCPCommon.ChkTCPError(_TriggerResult) && _TriggerResult.Split(',')[0] == "C3" &&
                                        _TriggerResult.Split(',')[1].Trim() == "1")
                                    {
                                        //await Logger.WriteLogasTask(Logger.LogType.RunningLog, GlobalVariable.OperationMode.DryRun.ToString(), "Vision Sequence", " VIS3CALIBSTART10 - Triggger Completed ", " VIS3CALIBSTART10 - Triggger Completed ");
                                        GlobalClass.g_VisionResult = "1";
                                        #region Receive Command
                                        #endregion
                                    }
                                    else
                                    {
                                        GlobalClass.g_VisionResult = "0";
                                        //await Logger.WriteLogasTask(Logger.LogType.RunningLog, GlobalVariable.OperationMode.DryRun.ToString(), "Vision Sequence", " VIS3CALIBSTART10 - Triggger Failed ", " VIS3CALIBSTART10 - Triggger Failed ");
                                        //Throw Alarm Error***
                                    }
                                    ClearVisionResults();
                                    #endregion
                                    #endregion
                                    break;
                                case "VIS3CALIBSTART11":
                                    #region Vision 3-11 Calibration Start

                                    #region Interlock
                                    #endregion
                                    #region Action

                                    #region Trigger Command
                                    _TriggerCmd = $"C3,{RobotSequence.RoboX_Pos},{RobotSequence.RoboY_Pos}" +
                                        $",{RobotSequence.Robo_Angle}";

                                    _TriggerResult = await SeqGlobalClass.Vision_TCPObj.TCPTrigger(_TriggerCmd, GlobalClass.g_VisionretryCount);

                                    #endregion

                                    if (TCPCommon.ChkTCPError(_TriggerResult) && _TriggerResult.Split(',')[0] == "C3" &&
                                        _TriggerResult.Split(',')[1].Trim() == "1")
                                    {
                                        //await Logger.WriteLogasTask(Logger.LogType.RunningLog, GlobalVariable.OperationMode.DryRun.ToString(), "Vision Sequence", " VIS3CALIBSTART11 - Triggger Completed ", " VIS3CALIBSTART11 - Triggger Completed ");
                                        GlobalClass.g_VisionResult = "1";
                                        #region Receive Command
                                        #endregion
                                    }
                                    else
                                    {
                                        GlobalClass.g_VisionResult = "0";
                                        //await Logger.WriteLogasTask(Logger.LogType.RunningLog, GlobalVariable.OperationMode.DryRun.ToString(), "Vision Sequence", " TVIS3CALIBSTART1121 - Triggger Failed ", " VIS3CALIBSTART11 - Triggger Failed ");
                                        //Throw Alarm Error***
                                    }
                                    ClearVisionResults();
                                    #endregion
                                    #endregion
                                    break;
                                #endregion
                                #region End Trigger
                                case "EC":
                                    #region CCD End Trigger

                                    #region Interlock
                                    #endregion
                                    #region Action

                                    #region Trigger Command
                                    _TriggerCmd = $"EC";

                                    _TriggerResult = await SeqGlobalClass.Vision_TCPObj.TCPTrigger(_TriggerCmd, GlobalClass.g_VisionretryCount);

                                    #endregion

                                    if (TCPCommon.ChkTCPError(_TriggerResult) && _TriggerResult.Split(',')[0] == "EC" &&
                                        _TriggerResult.Split(',')[1].Trim() == "1")
                                    {
                                        // await Logger.WriteLogasTask(Logger.LogType.RunningLog, GlobalVariable.OperationMode.DryRun.ToString(), "Vision Sequence", " EC - Triggger Completed ", " EC - Triggger Completed ");
                                        GlobalClass.g_VisionResult = "1";
                                        #region Receive Command
                                        #endregion
                                    }
                                    else
                                    {
                                        GlobalClass.g_VisionResult = "0";
                                        //await Logger.WriteLogasTask(Logger.LogType.RunningLog, GlobalVariable.OperationMode.DryRun.ToString(), "Vision Sequence", " EC - Triggger Failed ", " EC - Triggger Failed ");
                                        //Throw Alarm Error***
                                    }
                                    ClearVisionResults();
                                    #endregion
                                    #endregion
                                    break;
                                #endregion
                                #region CCD 8 Calibration Process  - Final Inspection
                                case "CCD6STARTCALIB":
                                    #region Vision 6 Trigger at Final inspection

                                    #region Interlock
                                    #endregion
                                    #region Action

                                    #region Trigger Command
                                    _TriggerCmd = $"SC,8,6";

                                    _TriggerResult = await SeqGlobalClass.Vision_TCPObj.TCPTrigger(_TriggerCmd, GlobalClass.g_VisionretryCount);

                                    #endregion

                                    if (TCPCommon.ChkTCPError(_TriggerResult) && _TriggerResult.Split(',')[0] == "SC" &&
                                        _TriggerResult.Split(',')[1].Trim() == "1")
                                    {
                                        //await Logger.WriteLogasTask(Logger.LogType.RunningLog, GlobalVariable.OperationMode.DryRun.ToString(), "Vision Sequence", " CCD6STARTCALIB - Triggger Completed ", " CCD6STARTCALIB - Triggger Completed ");
                                        GlobalClass.g_VisionResult = "1";
                                        #region Receive Command
                                        #endregion
                                    }
                                    else
                                    {
                                        GlobalClass.g_VisionResult = "0";
                                        //await Logger.WriteLogasTask(Logger.LogType.RunningLog, GlobalVariable.OperationMode.DryRun.ToString(), "Vision Sequence", " CCD6STARTCALIB - Triggger Failed ", " CCD6STARTCALIB - Triggger Failed ");
                                        //Throw Alarm Error***
                                    }
                                    ClearVisionResults();
                                    #endregion
                                    #endregion
                                    break;
                                case "CCD6CALIBSTART1":
                                    #region Vision 6 Trigger at Final inspection - 1

                                    #region Interlock
                                    #endregion
                                    #region Action

                                    #region Trigger Command
                                    _TriggerCmd = $"C8,{RobotSequence.RoboX_Pos},{RobotSequence.RoboY_Pos},0";

                                    _TriggerResult = await SeqGlobalClass.Vision_TCPObj.TCPTrigger(_TriggerCmd, GlobalClass.g_VisionretryCount);

                                    #endregion

                                    if (TCPCommon.ChkTCPError(_TriggerResult) && _TriggerResult.Split(',')[0] == "C8" &&
                                        _TriggerResult.Split(',')[1].Trim() == "1")
                                    {
                                       // await Logger.WriteLogasTask(Logger.LogType.RunningLog, GlobalVariable.OperationMode.DryRun.ToString(), "Vision Sequence", " CCD6CALIBSTART1 - Triggger Completed ", " CCD6CALIBSTART1 - Triggger Completed ");
                                        GlobalClass.g_VisionResult = "1";
                                        #region Receive Command
                                        #endregion
                                    }
                                    else
                                    {
                                        GlobalClass.g_VisionResult = "0";
                                        //await Logger.WriteLogasTask(Logger.LogType.RunningLog, GlobalVariable.OperationMode.DryRun.ToString(), "Vision Sequence", " CCD6CALIBSTART1 - Triggger Failed ", " CCD6CALIBSTART1 - Triggger Failed ");
                                        //Throw Alarm Error***
                                    }
                                    ClearVisionResults();
                                    #endregion
                                    #endregion
                                    break;
                                case "CCD6CALIBSTART2":
                                    #region Vision 6 Trigger at Final inspection - 2

                                    #region Interlock
                                    #endregion
                                    #region Action

                                    #region Trigger Command
                                    _TriggerCmd = $"C8,{GlobalClass.g_RoboXValue},{GlobalClass.g_RoboYValue},0";

                                    _TriggerResult = await SeqGlobalClass.Vision_TCPObj.TCPTrigger(_TriggerCmd, GlobalClass.g_VisionretryCount);

                                    #endregion

                                    if (TCPCommon.ChkTCPError(_TriggerResult) && _TriggerResult.Split(',')[0] == "C8" &&
                                        _TriggerResult.Split(',')[1].Trim() == "1")
                                    {
                                       // await Logger.WriteLogasTask(Logger.LogType.RunningLog, GlobalVariable.OperationMode.DryRun.ToString(), "Vision Sequence", " CCD6CALIBSTART2 - Triggger Completed ", " CCD6CALIBSTART2 - Triggger Completed ");
                                        GlobalClass.g_VisionResult = "1";
                                        #region Receive Command
                                        #endregion
                                    }
                                    else
                                    {
                                        GlobalClass.g_VisionResult = "0";
                                        //await Logger.WriteLogasTask(Logger.LogType.RunningLog, GlobalVariable.OperationMode.DryRun.ToString(), "Vision Sequence", " CCD6CALIBSTART2 - Triggger Failed ", " CCD6CALIBSTART2 - Triggger Failed ");
                                        //Throw Alarm Error***
                                    }
                                    ClearVisionResults();
                                    #endregion
                                    #endregion
                                    break;
                                case "CCD6CALIBSTART3":
                                    #region Vision 6 Trigger at Final inspection - 3

                                    #region Interlock
                                    #endregion
                                    #region Action

                                    #region Trigger Command
                                    _TriggerCmd = $"C8,{GlobalClass.g_RoboXValue},{GlobalClass.g_RoboYValue},0";

                                    _TriggerResult = await SeqGlobalClass.Vision_TCPObj.TCPTrigger(_TriggerCmd, GlobalClass.g_VisionretryCount);

                                    #endregion

                                    if (TCPCommon.ChkTCPError(_TriggerResult) && _TriggerResult.Split(',')[0] == "C8" &&
                                        _TriggerResult.Split(',')[1].Trim() == "1")
                                    {
                                        //await Logger.WriteLogasTask(Logger.LogType.RunningLog, GlobalVariable.OperationMode.DryRun.ToString(), "Vision Sequence", " CCD6CALIBSTART3 - Triggger Completed ", " CCD6CALIBSTART3 - Triggger Completed ");
                                        GlobalClass.g_VisionResult = "1";
                                        #region Receive Command
                                        #endregion
                                    }
                                    else
                                    {
                                        GlobalClass.g_VisionResult = "0";
                                        //await Logger.WriteLogasTask(Logger.LogType.RunningLog, GlobalVariable.OperationMode.DryRun.ToString(), "Vision Sequence", " CCD6CALIBSTART3 - Triggger Failed ", " TCCD6CALIBSTART321 - Triggger Failed ");
                                        //Throw Alarm Error***
                                    }
                                    ClearVisionResults();
                                    #endregion
                                    #endregion
                                    break;
                                case "CCD6CALIBSTART4":
                                    #region Vision 6 Trigger at Final inspection - 4

                                    #region Interlock
                                    #endregion
                                    #region Action

                                    #region Trigger Command
                                    _TriggerCmd = $"C8,{GlobalClass.g_RoboXValue},{GlobalClass.g_RoboYValue},0";

                                    _TriggerResult = await SeqGlobalClass.Vision_TCPObj.TCPTrigger(_TriggerCmd, GlobalClass.g_VisionretryCount);

                                    #endregion

                                    if (TCPCommon.ChkTCPError(_TriggerResult) && _TriggerResult.Split(',')[0] == "C8" &&
                                        _TriggerResult.Split(',')[1].Trim() == "1")
                                    {
                                       // await Logger.WriteLogasTask(Logger.LogType.RunningLog, GlobalVariable.OperationMode.DryRun.ToString(), "Vision Sequence", " CCD6CALIBSTART4 - Triggger Completed ", " CCD6CALIBSTART4 - Triggger Completed ");
                                        GlobalClass.g_VisionResult = "1";
                                        #region Receive Command
                                        #endregion
                                    }
                                    else
                                    {
                                        GlobalClass.g_VisionResult = "0";
                                        //await Logger.WriteLogasTask(Logger.LogType.RunningLog, GlobalVariable.OperationMode.DryRun.ToString(), "Vision Sequence", " CCD6CALIBSTART4 - Triggger Failed ", " CCD6CALIBSTART4 - Triggger Failed ");
                                        //Throw Alarm Error***
                                    }
                                    ClearVisionResults();
                                    #endregion
                                    #endregion
                                    break;
                                case "CCD6CALIBSTART5":
                                    #region Vision 6 Trigger at Final inspection - 5

                                    #region Interlock
                                    #endregion
                                    #region Action

                                    #region Trigger Command
                                    _TriggerCmd = $"C8,{GlobalClass.g_RoboXValue},{GlobalClass.g_RoboYValue},0";

                                    _TriggerResult = await SeqGlobalClass.Vision_TCPObj.TCPTrigger(_TriggerCmd, GlobalClass.g_VisionretryCount);

                                    #endregion

                                    if (TCPCommon.ChkTCPError(_TriggerResult) && _TriggerResult.Split(',')[0] == "C8" &&
                                        _TriggerResult.Split(',')[1].Trim() == "1")
                                    {
                                        //await Logger.WriteLogasTask(Logger.LogType.RunningLog, GlobalVariable.OperationMode.DryRun.ToString(), "Vision Sequence", " CCD6CALIBSTART5 - Triggger Completed ", " CCD6CALIBSTART5 - Triggger Completed ");
                                        GlobalClass.g_VisionResult = "1";
                                        #region Receive Command
                                        #endregion
                                    }
                                    else
                                    {
                                        GlobalClass.g_VisionResult = "0";
                                        //await Logger.WriteLogasTask(Logger.LogType.RunningLog, GlobalVariable.OperationMode.DryRun.ToString(), "Vision Sequence", " CCD6CALIBSTART5 - Triggger Failed ", " CCD6CALIBSTART5 - Triggger Failed ");
                                        //Throw Alarm Error***
                                    }
                                    ClearVisionResults();
                                    #endregion
                                    #endregion
                                    break;
                                case "CCD6CALIBSTART6":
                                    #region Vision 6 Trigger at Final inspection - 6

                                    #region Interlock
                                    #endregion
                                    #region Action

                                    #region Trigger Command
                                    _TriggerCmd = $"C8,{GlobalClass.g_RoboXValue},{GlobalClass.g_RoboYValue},0";

                                    _TriggerResult = await SeqGlobalClass.Vision_TCPObj.TCPTrigger(_TriggerCmd, GlobalClass.g_VisionretryCount);

                                    #endregion

                                    if (TCPCommon.ChkTCPError(_TriggerResult) && _TriggerResult.Split(',')[0] == "C8" &&
                                        _TriggerResult.Split(',')[1].Trim() == "1")
                                    {
                                        //await Logger.WriteLogasTask(Logger.LogType.RunningLog, GlobalVariable.OperationMode.DryRun.ToString(), "Vision Sequence", " CCD6CALIBSTART6 - Triggger Completed ", " CCD6CALIBSTART6 - Triggger Completed ");
                                        GlobalClass.g_VisionResult = "1";
                                        #region Receive Command
                                        #endregion
                                    }
                                    else
                                    {
                                        GlobalClass.g_VisionResult = "0";
                                       // await Logger.WriteLogasTask(Logger.LogType.RunningLog, GlobalVariable.OperationMode.DryRun.ToString(), "Vision Sequence", " CCD6CALIBSTART6 - Triggger Failed ", " CCD6CALIBSTART6 - Triggger Failed ");
                                        //Throw Alarm Error***
                                    }
                                    ClearVisionResults();
                                    #endregion
                                    #endregion
                                    break;
                                case "EC6":
                                    #region CCD End Trigger

                                    #region Interlock
                                    #endregion
                                    #region Action

                                    #region Trigger Command
                                    _TriggerCmd = $"EC";

                                    _TriggerResult = await SeqGlobalClass.Vision_TCPObj.TCPTrigger(_TriggerCmd, GlobalClass.g_VisionretryCount);

                                    #endregion

                                    if (TCPCommon.ChkTCPError(_TriggerResult) && _TriggerResult.Split(',')[0] == "EC6" &&
                                        _TriggerResult.Split(',')[1].Trim() == "1")
                                    {
                                        //await Logger.WriteLogasTask(Logger.LogType.RunningLog, GlobalVariable.OperationMode.DryRun.ToString(), "Vision Sequence", " EC6 - Triggger Completed ", " EC6 - Triggger Completed ");
                                        GlobalClass.g_VisionResult = "1";
                                        #region Receive Command
                                        #endregion
                                    }
                                    else
                                    {
                                        GlobalClass.g_VisionResult = "0";
                                        //await Logger.WriteLogasTask(Logger.LogType.RunningLog, GlobalVariable.OperationMode.DryRun.ToString(), "Vision Sequence", " EC6 - Triggger Failed ", " EC6 - Triggger Failed ");
                                        //Throw Alarm Error***
                                    }
                                    ClearVisionResults();
                                    #endregion
                                    #endregion
                                    break;
                                #endregion
                                #endregion
                                default:
                                    break;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "Vision Sequence", "", ex.Message, ex.ToString());
            }
        }

        public static void ClearVisionResults()
        {
            try
            {
                _TriggerCmd = string.Empty;
                _TriggerResult = string.Empty;
                _ReceiveCmd = string.Empty;
                _ReceiveResult = string.Empty;
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "RoboSequence", "", ex.Message, ex.ToString());
            }
        }
    }
}
