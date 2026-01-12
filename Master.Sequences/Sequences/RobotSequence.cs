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
    public class RobotSequence
    {
        private static string _Robotcmd = string.Empty;
        private static string _RobotResult = string.Empty;
        private static string _RobotErrResult = string.Empty;
        public static double RoboX_Pos;        //Robot X
        public static double RoboY_Pos;        //Robot Y
        public static double Robo_Angle;       //Robot C
        public static string CameraSts = string.Empty;
        public static async Task RoboSequence(string _RobotStep)
        {
            try
            {
                if (GlobalClass.current_MCStatus == MachineStatus.Running && GlobalClass.b_gHomingDone)
                {
                    if (!string.IsNullOrEmpty(_RobotStep))
                    {

                        switch (_RobotStep)
                        {
                            #region Auto Sequence
                            case "SEQ_1":
                                #region Robot Move from Home to FEEDER PICK APPROACH
                                #region Interlock
                                #endregion
                                #region Action
                                _Robotcmd = $"SEQ_1,1,0,{CameraSts},{Vision.C_ADH_X},{Vision.C_ADH_Y},{Vision.C_ADH_C},999.999,999.999,999.999, " + $"{DateTime.Now.ToString("dd/MM/yyyy_HH:mm:ss:ffff")},IN,END";
                                
                                _RobotResult = await ObjectList.Robot.RobotSendandReceiveAsync(_Robotcmd, SeqGlobalClass.g_RobotretryCount);
                                _RobotErrResult = ObjectList.RobotErr.Receive(600001);
                                AssignError(_RobotErrResult);
                                SeqGlobalClass.g_RobotSeqRun = true;

                                if (TCPCommon.ChkTCPError(_RobotResult) && _RobotResult.Split(',')[(int)Robot.OutputFormat.Start_Bit] == "1" &&
                                    _RobotResult.Split(',')[(int)Robot.OutputFormat.End_Bit] == "1" &&
                                    _RobotResult.Split(',')[(int)Robot.OutputFormat.Seq_No] == "SEQ_1")
                                {
                                    RoboX_Pos = Convert.ToDouble(_RobotResult.Split(',')[(int)Robot.OutputFormat.Rbt_X]);
                                    RoboY_Pos = Convert.ToDouble(_RobotResult.Split(',')[(int)Robot.OutputFormat.Rbt_Y]);
                                    Robo_Angle = Convert.ToDouble(_RobotResult.Split(',')[(int)Robot.OutputFormat.Rbt_Z]);
                                    SeqGlobalClass.g_RobotResult = "1";
                                    SeqGlobalClass.g_RobotSeqCmd = _RobotResult.Split(',')[(int)Robot.OutputFormat.Seq_No].ToUpper();
                                    //await Logger.WriteLogasTask(Logger.LogType.Running, GlobalVariable.OperationMode.DryRun.ToString(), "Robo Sequence", " SEQ_1 ", " SEQ_1 Completed ");
                                }
                                else
                                {
                                    SeqGlobalClass.g_RobotResult = "0";
                                    //await Logger.WriteLogasTask(Logger.LogType.Running, GlobalVariable.OperationMode.DryRun.ToString(), "Robo Sequence", " SEQ_1 ", " SEQ_1 Falied ");
                                }
                                SeqGlobalClass.g_RobotSeqRun = false;
                                ClearResults();

                                #endregion
                                #endregion
                                break;
                            case "SEQ_2":
                                #region Robot Move from  FEEDER PICK APPROACH to FEEDER PICK POSITION -->FEEDER PICK APPROACH
                                #region Interlock
                                #endregion
                                #region Action
                                if (GlobalClass.g_bMachineMode == OperationMode.Production)
                                {
                                    _Robotcmd = $"SEQ_2,1,0,NA,{Vision.C_ADH_X},{Vision.C_ADH_Y},{Vision.C_ADH_C},999.999,999.999,999.999," +
                                        $"{DateTime.Now.ToString("dd/MM/yyyy_HH:mm:ss:ffff")},IN,END";
                                }
                                else
                                {
                                    _Robotcmd = $"SEQ_2,1,0,NA,999.999,999.999,999.999,999.999,999.999,999.999," +
                                        $"{DateTime.Now.ToString("dd/MM/yyyy_HH:mm:ss:ffff")},IN,END";
                                }

                                _RobotResult = await ObjectList.Robot.RobotSendandReceiveAsync(_Robotcmd, GlobalClass.g_RobotretryCount);
                                _RobotErrResult = ObjectList.RobotErr.Receive(600001);
                                AssignError(_RobotErrResult);
                                GlobalClass.g_RobotSeqRun = true;

                                if (TCPCommon.ChkTCPError(_RobotResult) && _RobotResult.Split(',')[(int)Robot.OutputFormat.Start_Bit] == "0" &&
                                    _RobotResult.Split(',')[(int)Robot.OutputFormat.End_Bit] == "1" &&
                                    _RobotResult.Split(',')[(int)Robot.OutputFormat.Seq_No] == "SEQ_2")
                                {
                                    GlobalClass.g_RobotResult = "1";
                                    GlobalClass.g_RobotSeqCmd = _RobotResult.Split(',')[(int)Robot.OutputFormat.Seq_No].ToUpper();
                                   // await Logger.WriteLogasTask(Logger.LogType.Running, GlobalVariable.OperationMode.DryRun.ToString(), "Robo Sequence", " SEQ_2 Completed ", " SEQ_2 Completed ");
                                }
                                else
                                {
                                    GlobalClass.g_RobotResult = "0";
                                    //await Logger.WriteLogasTask(Logger.LogType.Running, GlobalVariable.OperationMode.DryRun.ToString(), "Robo Sequence", " SEQ_2 Failed", " SEQ_2 Failed ");
                                }
                                GlobalClass.g_RobotSeqRun = false;
                                ClearResults();
                                #endregion
                                #endregion
                                break;
                            case "SEQ_3":
                                #region Robot Moves from FEEDER PICK APPROACH to BOTTOM CCD TRIGGER POSITION

                                #region Interlock
                                #endregion
                                #region Action
                                if (string.IsNullOrEmpty(Vision.Cam_Status))
                                {
                                    CameraSts = "OK";
                                }
                                else
                                {
                                    CameraSts = Vision.Cam_Status;
                                }
                                _Robotcmd = $"SEQ_3,1,0,{CameraSts},{Vision.C_ADH_X},{Vision.C_ADH_Y},{Vision.C_ADH_C},999.999,999.999,999.999," +
                                    $"{DateTime.Now.ToString("dd/MM/yyyy_HH:mm:ss:ffff")},IN,END";

                                _RobotResult = await ObjectList.Robot.RobotSendandReceiveAsync(_Robotcmd, GlobalClass.g_RobotretryCount);
                                _RobotErrResult = ObjectList.RobotErr.Receive(600001);
                                AssignError(_RobotErrResult);
                                GlobalClass.g_RobotSeqRun = true;

                                if (TCPCommon.ChkTCPError(_RobotResult) && _RobotResult.Split(',')[(int)Robot.OutputFormat.Start_Bit] == "0" &&
                                    _RobotResult.Split(',')[(int)Robot.OutputFormat.End_Bit] == "1" &&
                                    _RobotResult.Split(',')[(int)Robot.OutputFormat.Seq_No] == "SEQ_3")
                                {
                                    GlobalClass.g_RobotResult = "1";
                                    GlobalClass.g_RobotSeqCmd = _RobotResult.Split(',')[(int)Robot.OutputFormat.Seq_No].ToUpper();
                                    //await Logger.WriteLogasTask(Logger.LogType.Running, GlobalVariable.OperationMode.DryRun.ToString(), "Robo Sequence", " SEQ_3 Completed", " SEQ_3 Completed ");
                                }
                                else
                                {
                                    GlobalClass.g_RobotResult = "0";
                                   // await Logger.WriteLogasTask(Logger.LogType.Running, GlobalVariable.OperationMode.DryRun.ToString(), "Robo Sequence", " SEQ_3 Failed", " SEQ_3 Failed ");
                                }
                                GlobalClass.g_RobotSeqRun = false;
                                ClearResults();
                                #endregion
                                #endregion
                                break;
                            case "SEQ_4":
                                #region Robot Moves from BOTTOM CCD TRIGGER POSITION to Home position

                                #region Interlock
                                #endregion
                                #region Action
                                _Robotcmd = $"SEQ_4,1,0,NA,999.999,999.999,999.999,999.999,999.999,999.999," +
                                    $"{DateTime.Now.ToString("dd/MM/yyyy_HH:mm:ss:ffff")},IN,END";

                                _RobotResult = await ObjectList.Robot.RobotSendandReceiveAsync(_Robotcmd, GlobalClass.g_RobotretryCount);
                                _RobotErrResult = ObjectList.RobotErr.Receive(600001);
                                AssignError(_RobotErrResult);
                                GlobalClass.g_RobotSeqRun = true;

                                if (TCPCommon.ChkTCPError(_RobotResult) && _RobotResult.Split(',')[(int)Robot.OutputFormat.Start_Bit] == "0" &&
                                    _RobotResult.Split(',')[(int)Robot.OutputFormat.End_Bit] == "1" &&
                                    _RobotResult.Split(',')[(int)Robot.OutputFormat.Seq_No] == "SEQ_4")
                                {
                                    GlobalClass.g_RobotResult = "1";
                                    GlobalClass.g_RobotSeqCmd = _RobotResult.Split(',')[(int)Robot.OutputFormat.Seq_No].ToUpper();
                                    //await Logger.WriteLogasTask(Logger.LogType.Running, GlobalVariable.OperationMode.DryRun.ToString(), "Robo Sequence", " SEQ_4 Completed", " SEQ_4 Completed ");
                                }
                                else
                                {
                                    GlobalClass.g_RobotResult = "0";
                                    //await Logger.WriteLogasTask(Logger.LogType.Running, GlobalVariable.OperationMode.DryRun.ToString(), "Robo Sequence", " SEQ_4 Failed", " SEQ_4 Failed ");
                                }
                                GlobalClass.g_RobotSeqRun = false;
                                ClearResults();
                                #endregion
                                #endregion
                                break;
                            case "SEQ_5.1":
                                #region Robot Moves from Home position to PLACE APPROACH (CONV 1)

                                #region Interlock
                                #endregion
                                #region Action
                                _Robotcmd = $"SEQ_5.1,1,0,{CameraSts},{Vision.C_ADH_X},{Vision.C_ADH_Y},{Vision.C_ADH_C},999.999,999.999,999.999," +
                                    $"{DateTime.Now.ToString("dd/MM/yyyy_HH:mm:ss:ffff")},IN,END";

                                _RobotResult = await ObjectList.Robot.RobotSendandReceiveAsync(_Robotcmd, GlobalClass.g_RobotretryCount);
                                _RobotErrResult = ObjectList.RobotErr.Receive(600001);
                                AssignError(_RobotErrResult);
                                GlobalClass.g_RobotSeqRun = true;

                                if (TCPCommon.ChkTCPError(_RobotResult) && _RobotResult.Split(',')[(int)Robot.OutputFormat.Start_Bit] == "0" &&
                                    _RobotResult.Split(',')[(int)Robot.OutputFormat.End_Bit] == "1" &&
                                    _RobotResult.Split(',')[(int)Robot.OutputFormat.Seq_No] == "SEQ_5.1")
                                {
                                    GlobalClass.g_RobotResult = "1";
                                    GlobalClass.g_RobotSeqCmd = _RobotResult.Split(',')[(int)Robot.OutputFormat.Seq_No].ToUpper();
                                    //await Logger.WriteLogasTask(Logger.LogType.Running, GlobalVariable.OperationMode.DryRun.ToString(), "Robo Sequence", " SEQ_5 Completed", " SEQ_5 Completed ");
                                }
                                else
                                {
                                    GlobalClass.g_RobotResult = "0";
                                    //await Logger.WriteLogasTask(Logger.LogType.Running, GlobalVariable.OperationMode.DryRun.ToString(), "Robo Sequence", " SEQ_5 Failed", " SEQ_5 Failed ");
                                }
                                GlobalClass.g_RobotSeqRun = false;
                                ClearResults();
                                #endregion
                                #endregion
                                break;
                            case "SEQ_5.2":
                                #region Robot Moves from Home position to PLACE APPROACH (CONV 1)

                                #region Interlock
                                #endregion
                                #region Action
                                _Robotcmd = $"SEQ_5.2,1,0,{CameraSts},{Vision.C_ADH_X},{Vision.C_ADH_Y},{Vision.C_ADH_C},999.999,999.999,999.999," +
                                    $"{DateTime.Now.ToString("dd/MM/yyyy_HH:mm:ss:ffff")},IN,END";

                                _RobotResult = await ObjectList.Robot.RobotSendandReceiveAsync(_Robotcmd, GlobalClass.g_RobotretryCount);
                                _RobotErrResult = ObjectList.RobotErr.Receive(600001);
                                AssignError(_RobotErrResult);
                                GlobalClass.g_RobotSeqRun = true;

                                if (TCPCommon.ChkTCPError(_RobotResult) && _RobotResult.Split(',')[(int)Robot.OutputFormat.Start_Bit] == "0" &&
                                    _RobotResult.Split(',')[(int)Robot.OutputFormat.End_Bit] == "1" &&
                                    _RobotResult.Split(',')[(int)Robot.OutputFormat.Seq_No] == "SEQ_5.2")
                                {
                                    GlobalClass.g_RobotResult = "1";
                                    GlobalClass.g_RobotSeqCmd = _RobotResult.Split(',')[(int)Robot.OutputFormat.Seq_No].ToUpper();
                                    //await Logger.WriteLogasTask(Logger.LogType.Running, GlobalVariable.OperationMode.DryRun.ToString(), "Robo Sequence", " SEQ_5 Completed", " SEQ_5 Completed ");
                                }
                                else
                                {
                                    GlobalClass.g_RobotResult = "0";
                                    //await Logger.WriteLogasTask(Logger.LogType.Running, GlobalVariable.OperationMode.DryRun.ToString(), "Robo Sequence", " SEQ_5 Failed", " SEQ_5 Failed ");
                                }
                                GlobalClass.g_RobotSeqRun = false;
                                ClearResults();
                                #endregion
                                #endregion
                                break;
                            case "SEQ_6.1":
                                #region Robot Moves from PLACE APPROACH to Align Postion (Close Loop) - Can be repeated Multiple times (CONV 1)

                                #region Interlock
                                #endregion
                                #region Action
                                if (string.IsNullOrEmpty(Vision.Cam_Status))
                                {
                                    CameraSts = "OK";
                                }
                                else
                                {
                                    CameraSts = Vision.Cam_Status;
                                }

                                if (GlobalClass.g_bMachineMode == OperationMode.Production)
                                {
                                    _Robotcmd = $"SEQ_6.1,1,0,{CameraSts},{Vision.C_ADH_X},{Vision.C_ADH_Y},{Vision.C_ADH_C},999.999,999.999," +
                                    $"999.999,{DateTime.Now.ToString("dd/MM/yyyy_HH:mm:ss:ffff")},IN,END";
                                }
                                else
                                {
                                    _Robotcmd = $"SEQ_6.1,1,0,{CameraSts},999.999,999.999,999.999,999.999,999.999," +
                                    $"999.999,{DateTime.Now.ToString("dd/MM/yyyy_HH:mm:ss:ffff")},IN,END";
                                }

                                _RobotResult = await ObjectList.Robot.RobotSendandReceiveAsync(_Robotcmd, SeqGlobalClass.g_RobotretryCount);
                                _RobotErrResult = ObjectList.RobotErr.Receive(600001);
                                AssignError(_RobotErrResult);
                                SeqGlobalClass.g_RobotSeqRun = true;

                                if (TCPCommon.ChkTCPError(_RobotResult) && _RobotResult.Split(',')[(int)Robot.OutputFormat.Start_Bit] == "0" &&
                                    _RobotResult.Split(',')[(int)Robot.OutputFormat.End_Bit] == "1" &&
                                    _RobotResult.Split(',')[(int)Robot.OutputFormat.Seq_No] == "SEQ_6.1")
                                {
                                    SeqGlobalClass.g_RobotResult = "1";
                                    SeqGlobalClass.g_RobotSeqCmd = _RobotResult.Split(',')[(int)Robot.OutputFormat.Seq_No].ToUpper();
                                    //await Logger.WriteLogasTask(Logger.LogType.Running, GlobalVariable.OperationMode.DryRun.ToString(), "Robo Sequence", " SEQ_6 Completed", " SEQ_6 Completed ");
                                }
                                else
                                {
                                    SeqGlobalClass.g_RobotResult = "0";
                                    //await Logger.WriteLogasTask(Logger.LogType.Running, GlobalVariable.OperationMode.DryRun.ToString(), "Robo Sequence", " SEQ_6 Failed", " SEQ_6 Failed ");
                                }
                                SeqGlobalClass.g_RobotSeqRun = false;
                                ClearResults();
                                #endregion
                                #endregion
                                break;
                            case "SEQ_6.2":
                                #region Robot Moves from PLACE APPROACH to Align Postion (Close Loop) - Can be repeated Multiple times (CONV 2)

                                #region Interlock
                                #endregion
                                #region Action
                                if (string.IsNullOrEmpty(Vision.Cam_Status))
                                {
                                    CameraSts = "OK";
                                }
                                else
                                {
                                    CameraSts = Vision.Cam_Status;
                                }

                                if (GlobalClass.g_bMachineMode == OperationMode.Production)
                                {
                                    _Robotcmd = $"SEQ_6.2,1,0,{CameraSts},{Vision.C_ADH_X},{Vision.C_ADH_Y},{Vision.C_ADH_C},999.999,999.999," +
                                    $"999.999,{DateTime.Now.ToString("dd/MM/yyyy_HH:mm:ss:ffff")},IN,END";
                                }
                                else
                                {
                                    _Robotcmd = $"SEQ_6.2,1,0,{CameraSts},999.999,999.999,999.999,999.999,999.999," +
                                    $"999.999,{DateTime.Now.ToString("dd/MM/yyyy_HH:mm:ss:ffff")},IN,END";
                                }

                                _RobotResult = await ObjectList.Robot.RobotSendandReceiveAsync(_Robotcmd, SeqGlobalClass.g_RobotretryCount);
                                _RobotErrResult = ObjectList.RobotErr.Receive(600001);
                                AssignError(_RobotErrResult);
                                SeqGlobalClass.g_RobotSeqRun = true;

                                if (TCPCommon.ChkTCPError(_RobotResult) && _RobotResult.Split(',')[(int)Robot.OutputFormat.Start_Bit] == "0" &&
                                    _RobotResult.Split(',')[(int)Robot.OutputFormat.End_Bit] == "1" &&
                                    _RobotResult.Split(',')[(int)Robot.OutputFormat.Seq_No] == "SEQ_6.2")
                                {
                                    SeqGlobalClass.g_RobotResult = "1";
                                    SeqGlobalClass.g_RobotSeqCmd = _RobotResult.Split(',')[(int)Robot.OutputFormat.Seq_No].ToUpper();
                                    //await Logger.WriteLogasTask(Logger.LogType.Running, GlobalVariable.OperationMode.DryRun.ToString(), "Robo Sequence", " SEQ_6 Completed", " SEQ_6 Completed ");
                                }
                                else
                                {
                                    SeqGlobalClass.g_RobotResult = "0";
                                    //await Logger.WriteLogasTask(Logger.LogType.Running, GlobalVariable.OperationMode.DryRun.ToString(), "Robo Sequence", " SEQ_6 Failed", " SEQ_6 Failed ");
                                }
                                SeqGlobalClass.g_RobotSeqRun = false;
                                ClearResults();
                                #endregion
                                #endregion
                                break;
                            case "SEQ_7":
                                #region Robot Moves from Align Position --> Home Position

                                #region Interlock
                                #endregion
                                #region Action
                                _Robotcmd = $"SEQ_7,1,0,NA,999.999,999.999,999.999,999.999,999.999,999.999," +
                                    $"{DateTime.Now.ToString("dd/MM/yyyy_HH:mm:ss:ffff")},IN,END";

                                _RobotResult = await ObjectList.Robot.RobotSendandReceiveAsync(_Robotcmd, SeqGlobalClass.g_RobotretryCount);
                                _RobotErrResult = ObjectList.RobotErr.Receive(600001);
                                AssignError(_RobotErrResult);
                                SeqGlobalClass.g_RobotSeqRun = true;

                                if (TCPCommon.ChkTCPError(_RobotResult) && _RobotResult.Split(',')[(int)Robot.OutputFormat.Start_Bit] == "0" &&
                                    _RobotResult.Split(',')[(int)Robot.OutputFormat.End_Bit] == "1" &&
                                    _RobotResult.Split(',')[(int)Robot.OutputFormat.Seq_No] == "SEQ_7")
                                {
                                    SeqGlobalClass.g_RobotResult = "1";
                                    SeqGlobalClass.g_RobotSeqCmd = _RobotResult.Split(',')[(int)Robot.OutputFormat.Seq_No].ToUpper();
                                   // await Logger.WriteLogasTask(Logger.LogType.Running, GlobalVariable.OperationMode.DryRun.ToString(), "Robo Sequence", " SEQ_7 Completed", " SEQ_7 Completed ");
                                }
                                else
                                {
                                    SeqGlobalClass.g_RobotResult = "0";
                                    //await Logger.WriteLogasTask(Logger.LogType.Running, GlobalVariable.OperationMode.DryRun.ToString(), "Robo Sequence", " SEQ_7 Failed", " SEQ_7 Failed ");
                                }
                                SeqGlobalClass.g_RobotSeqRun = false;
                                ClearResults();
                                #endregion
                                #endregion
                                break;
                            case "SEQ_TOSS":
                                #region To Reject the Component In between the sequence

                                #region Interlock
                                #endregion
                                #region Action
                                _Robotcmd = "SEQ_TOSS,1,0,NA,999.999999.999,999.999,999.999,999.999,999.999," +
                                    "$\"{DateTime.Now.ToString(\"dd/MM/yyyy_HH:mm:ss:ffff\")},IN,END";

                                _RobotResult = await ObjectList.Robot.RobotSendandReceiveAsync(_Robotcmd, SeqGlobalClass.g_RobotretryCount);
                                _RobotErrResult = ObjectList.RobotErr.Receive(600001);
                                AssignError(_RobotErrResult);
                                SeqGlobalClass.g_RobotSeqRun = true;

                                if (TCPCommon.ChkTCPError(_RobotResult) && _RobotResult.Split(',')[(int)Robot.OutputFormat.Start_Bit] == "0" &&
                                    _RobotResult.Split(',')[(int)Robot.OutputFormat.End_Bit] == "1" &&
                                    _RobotResult.Split(',')[(int)Robot.OutputFormat.Seq_No] == "SEQ_TOSS")
                                {
                                    SeqGlobalClass.g_RobotResult = "1";

                                    RoboX_Pos = Convert.ToDouble(_RobotResult.Split(',')[(int)Robot.OutputFormat.Rbt_X]);
                                    RoboY_Pos = Convert.ToDouble(_RobotResult.Split(',')[(int)Robot.OutputFormat.Rbt_Y]);
                                    Robo_Angle = Convert.ToDouble(_RobotResult.Split(',')[(int)Robot.OutputFormat.Rbt_Z]);

                                    //await Logger.WriteLogasTask(Logger.LogType.Running, GlobalVariable.OperationMode.DryRun.ToString(), "Robo Sequence", " SEQ_TOSS - Robot Tossing Completed ", " SEQ_TOSS - Robot Tossing Completed ");

                                }
                                else
                                {
                                    SeqGlobalClass.g_RobotResult = "0";
                                    //await Logger.WriteLogasTask(Logger.LogType.Running, GlobalVariable.OperationMode.DryRun.ToString(), "Robo Sequence", " SEQ_TOSS - Robot Tossing failed ", " SEQ_TOSS - Robot Tossing failed ");
                                }
                                SeqGlobalClass.g_RobotSeqRun = false;
                                ClearResults();

                                #endregion
                                #endregion
                                break;
                            #endregion

                            #region Calibration Commands
                            case "C1.1":
                                #region Robot Send Conv 1 Place Position Value to TEAL software
                                #region Interlock
                                #endregion
                                #region Action
                                _Robotcmd = $"C1.1,1,0,NA,999.999.999.999,999.999,999.999,999.999,999.999," +
                                    $"{DateTime.Now.ToString("dd/MM/yyyy_HH:mm:ss:ffff")},IN,END";

                                _RobotResult = await ObjectList.Robot.RobotSendandReceiveAsync(_Robotcmd, SeqGlobalClass.g_RobotretryCount);
                                _RobotErrResult = ObjectList.RobotErr.Receive(600001);
                                AssignError(_RobotErrResult);
                                SeqGlobalClass.g_RobotSeqRun = true;

                                if (TCPCommon.ChkTCPError(_RobotResult) && _RobotResult.Split(',')[(int)Robot.OutputFormat.Start_Bit] == "0" &&
                                    _RobotResult.Split(',')[(int)Robot.OutputFormat.End_Bit] == "1" &&
                                    _RobotResult.Split(',')[(int)Robot.OutputFormat.Seq_No] == "C1.1")
                                {
                                    SeqGlobalClass.g_RobotResult = "1";

                                    RoboX_Pos = Convert.ToDouble(_RobotResult.Split(',')[(int)Robot.OutputFormat.Rbt_X]);
                                    RoboY_Pos = Convert.ToDouble(_RobotResult.Split(',')[(int)Robot.OutputFormat.Rbt_Y]);
                                    Robo_Angle = Convert.ToDouble(_RobotResult.Split(',')[(int)Robot.OutputFormat.Rbt_Z]);

                                    /// await Logger.WriteLogasTask(Logger.LogType.Running, GlobalVariable.OperationMode.DryRun.ToString(), "Robo Sequence", " CALIBSTART - Robot Picks up Calibration Completed ", " CALIBSTART - Robot Picks up Calibration Completed ");
                                }
                                else
                                {
                                    SeqGlobalClass.g_RobotResult = "0";
                                    //await Logger.WriteLogasTask(Logger.LogType.Running, GlobalVariable.OperationMode.DryRun.ToString(), "Robo Sequence", " CALIBSTART - Robot Picks up Calibration failed ", " CALIBSTART - Robot Picks up Calibration failed ");
                                }
                                SeqGlobalClass.g_RobotSeqRun = false;
                                ClearResults();
                                #endregion
                                #endregion
                                break;
                            case "C1.2":
                                #region Robot Send Conv 2 Place Position Value to TEAL software
                                #region Interlock
                                #endregion
                                #region Action
                                _Robotcmd = $"C1.2,1,0,NA,999.999.999.999,999.999,999.999,999.999,999.999," +
                                    $"{DateTime.Now.ToString("dd/MM/yyyy_HH:mm:ss:ffff")},IN,END";

                                _RobotResult = await ObjectList.Robot.RobotSendandReceiveAsync(_Robotcmd, SeqGlobalClass.g_RobotretryCount);
                                _RobotErrResult = ObjectList.RobotErr.Receive(600001);
                                AssignError(_RobotErrResult);
                                SeqGlobalClass.g_RobotSeqRun = true;

                                if (TCPCommon.ChkTCPError(_RobotResult) && _RobotResult.Split(',')[(int)Robot.OutputFormat.Start_Bit] == "0" &&
                                    _RobotResult.Split(',')[(int)Robot.OutputFormat.End_Bit] == "1" &&
                                    _RobotResult.Split(',')[(int)Robot.OutputFormat.Seq_No] == "C1.2")
                                {
                                    SeqGlobalClass.g_RobotResult = "1";

                                    RoboX_Pos = Convert.ToDouble(_RobotResult.Split(',')[(int)Robot.OutputFormat.Rbt_X]);
                                    RoboY_Pos = Convert.ToDouble(_RobotResult.Split(',')[(int)Robot.OutputFormat.Rbt_Y]);
                                    Robo_Angle = Convert.ToDouble(_RobotResult.Split(',')[(int)Robot.OutputFormat.Rbt_Z]);

                                    /// await Logger.WriteLogasTask(Logger.LogType.Running, GlobalVariable.OperationMode.DryRun.ToString(), "Robo Sequence", " CALIBSTART - Robot Picks up Calibration Completed ", " CALIBSTART - Robot Picks up Calibration Completed ");
                                }
                                else
                                {
                                    SeqGlobalClass.g_RobotResult = "0";
                                    //await Logger.WriteLogasTask(Logger.LogType.Running, GlobalVariable.OperationMode.DryRun.ToString(), "Robo Sequence", " CALIBSTART - Robot Picks up Calibration failed ", " CALIBSTART - Robot Picks up Calibration failed ");
                                }
                                SeqGlobalClass.g_RobotSeqRun = false;
                                ClearResults();
                                #endregion
                                #endregion
                                break;
                            case "C1.3":
                                #region Robot Send Bottom CCD conveyor Place Position Value to TEAL software
                                #region Interlock
                                #endregion
                                #region Action
                                _Robotcmd = $"C1.3,1,0,NA,999.999.999.999,999.999,999.999,999.999,999.999," +
                                    $"{DateTime.Now.ToString("dd/MM/yyyy_HH:mm:ss:ffff")},IN,END";

                                _RobotResult = await ObjectList.Robot.RobotSendandReceiveAsync(_Robotcmd, SeqGlobalClass.g_RobotretryCount);
                                _RobotErrResult = ObjectList.RobotErr.Receive(600001);
                                AssignError(_RobotErrResult);
                                SeqGlobalClass.g_RobotSeqRun = true;

                                if (TCPCommon.ChkTCPError(_RobotResult) && _RobotResult.Split(',')[(int)Robot.OutputFormat.Start_Bit] == "0" &&
                                    _RobotResult.Split(',')[(int)Robot.OutputFormat.End_Bit] == "1" &&
                                    _RobotResult.Split(',')[(int)Robot.OutputFormat.Seq_No] == "C1.3")
                                {
                                    SeqGlobalClass.g_RobotResult = "1";

                                    RoboX_Pos = Convert.ToDouble(_RobotResult.Split(',')[(int)Robot.OutputFormat.Rbt_X]);
                                    RoboY_Pos = Convert.ToDouble(_RobotResult.Split(',')[(int)Robot.OutputFormat.Rbt_Y]);
                                    Robo_Angle = Convert.ToDouble(_RobotResult.Split(',')[(int)Robot.OutputFormat.Rbt_Z]);

                                    /// await Logger.WriteLogasTask(Logger.LogType.Running, GlobalVariable.OperationMode.DryRun.ToString(), "Robo Sequence", " CALIBSTART - Robot Picks up Calibration Completed ", " CALIBSTART - Robot Picks up Calibration Completed ");
                                }
                                else
                                {
                                    SeqGlobalClass.g_RobotResult = "0";
                                    //await Logger.WriteLogasTask(Logger.LogType.Running, GlobalVariable.OperationMode.DryRun.ToString(), "Robo Sequence", " CALIBSTART - Robot Picks up Calibration failed ", " CALIBSTART - Robot Picks up Calibration failed ");
                                }
                                SeqGlobalClass.g_RobotSeqRun = false;
                                ClearResults();
                                #endregion
                                #endregion
                                break;

                            case "C2.1":
                                #region Robot Picks up Calibration Sheet from Place Conveyor1 --> Place Safe Point
                                #region Interlock
                                #endregion
                                #region Action
                                _Robotcmd = $"C2.1,1,0,NA,999.999.999.999,999.999,999.999,999.999,999.999," +
                                    $"{DateTime.Now.ToString("dd/MM/yyyy_HH:mm:ss:ffff")},IN,END";

                                _RobotResult = await ObjectList.Robot.RobotSendandReceiveAsync(_Robotcmd, SeqGlobalClass.g_RobotretryCount);
                                _RobotErrResult = ObjectList.RobotErr.Receive(600001);
                                AssignError(_RobotErrResult);
                                SeqGlobalClass.g_RobotSeqRun = true;

                                if (TCPCommon.ChkTCPError(_RobotResult) && _RobotResult.Split(',')[(int)Robot.OutputFormat.Start_Bit] == "0" &&
                                    _RobotResult.Split(',')[(int)Robot.OutputFormat.End_Bit] == "1" &&
                                    _RobotResult.Split(',')[(int)Robot.OutputFormat.Seq_No] == "C2.1")
                                {
                                    SeqGlobalClass.g_RobotResult = "1";

                                    RoboX_Pos = Convert.ToDouble(_RobotResult.Split(',')[(int)Robot.OutputFormat.Rbt_X]);
                                    RoboY_Pos = Convert.ToDouble(_RobotResult.Split(',')[(int)Robot.OutputFormat.Rbt_Y]);
                                    Robo_Angle = Convert.ToDouble(_RobotResult.Split(',')[(int)Robot.OutputFormat.Rbt_Z]);

                                    /// await Logger.WriteLogasTask(Logger.LogType.Running, GlobalVariable.OperationMode.DryRun.ToString(), "Robo Sequence", " CALIBSTART - Robot Picks up Calibration Completed ", " CALIBSTART - Robot Picks up Calibration Completed ");
                                }
                                else
                                {
                                    SeqGlobalClass.g_RobotResult = "0";
                                    //await Logger.WriteLogasTask(Logger.LogType.Running, GlobalVariable.OperationMode.DryRun.ToString(), "Robo Sequence", " CALIBSTART - Robot Picks up Calibration failed ", " CALIBSTART - Robot Picks up Calibration failed ");
                                }
                                SeqGlobalClass.g_RobotSeqRun = false;
                                ClearResults();
                                #endregion
                                #endregion
                                break;
                            case "C2.2":
                                #region Robot Picks up Calibration Sheet from Place Conveyor2 --> Place Safe Point
                                #region Interlock
                                #endregion
                                #region Action
                                _Robotcmd = $"C2.2,1,0,NA,999.999.999.999,999.999,999.999,999.999,999.999," +
                                    $"{DateTime.Now.ToString("dd/MM/yyyy_HH:mm:ss:ffff")},IN,END";

                                _RobotResult = await ObjectList.Robot.RobotSendandReceiveAsync(_Robotcmd, SeqGlobalClass.g_RobotretryCount);
                                _RobotErrResult = ObjectList.RobotErr.Receive(600001);
                                AssignError(_RobotErrResult);
                                SeqGlobalClass.g_RobotSeqRun = true;

                                if (TCPCommon.ChkTCPError(_RobotResult) && _RobotResult.Split(',')[(int)Robot.OutputFormat.Start_Bit] == "0" &&
                                    _RobotResult.Split(',')[(int)Robot.OutputFormat.End_Bit] == "1" &&
                                    _RobotResult.Split(',')[(int)Robot.OutputFormat.Seq_No] == "C2.2")
                                {
                                    SeqGlobalClass.g_RobotResult = "1";

                                    RoboX_Pos = Convert.ToDouble(_RobotResult.Split(',')[(int)Robot.OutputFormat.Rbt_X]);
                                    RoboY_Pos = Convert.ToDouble(_RobotResult.Split(',')[(int)Robot.OutputFormat.Rbt_Y]);
                                    Robo_Angle = Convert.ToDouble(_RobotResult.Split(',')[(int)Robot.OutputFormat.Rbt_Z]);

                                    /// await Logger.WriteLogasTask(Logger.LogType.Running, GlobalVariable.OperationMode.DryRun.ToString(), "Robo Sequence", " CALIBSTART - Robot Picks up Calibration Completed ", " CALIBSTART - Robot Picks up Calibration Completed ");
                                }
                                else
                                {
                                    SeqGlobalClass.g_RobotResult = "0";
                                    //await Logger.WriteLogasTask(Logger.LogType.Running, GlobalVariable.OperationMode.DryRun.ToString(), "Robo Sequence", " CALIBSTART - Robot Picks up Calibration failed ", " CALIBSTART - Robot Picks up Calibration failed ");
                                }
                                SeqGlobalClass.g_RobotSeqRun = false;
                                ClearResults();
                                #endregion
                                #endregion
                                break;
                            case "C2.3":
                                #region Robot Picks up Calibration Sheet from Bottom CCD Conveyor --> Place Safe Point
                                #region Interlock
                                #endregion
                                #region Action
                                _Robotcmd = $"C2.3,1,0,NA,999.999.999.999,999.999,999.999,999.999,999.999," +
                                    $"{DateTime.Now.ToString("dd/MM/yyyy_HH:mm:ss:ffff")},IN,END";

                                _RobotResult = await ObjectList.Robot.RobotSendandReceiveAsync(_Robotcmd, SeqGlobalClass.g_RobotretryCount);
                                _RobotErrResult = ObjectList.RobotErr.Receive(600001);
                                AssignError(_RobotErrResult);
                                SeqGlobalClass.g_RobotSeqRun = true;

                                if (TCPCommon.ChkTCPError(_RobotResult) && _RobotResult.Split(',')[(int)Robot.OutputFormat.Start_Bit] == "0" &&
                                    _RobotResult.Split(',')[(int)Robot.OutputFormat.End_Bit] == "1" &&
                                    _RobotResult.Split(',')[(int)Robot.OutputFormat.Seq_No] == "C2.3")
                                {
                                    SeqGlobalClass.g_RobotResult = "1";

                                    RoboX_Pos = Convert.ToDouble(_RobotResult.Split(',')[(int)Robot.OutputFormat.Rbt_X]);
                                    RoboY_Pos = Convert.ToDouble(_RobotResult.Split(',')[(int)Robot.OutputFormat.Rbt_Y]);
                                    Robo_Angle = Convert.ToDouble(_RobotResult.Split(',')[(int)Robot.OutputFormat.Rbt_Z]);

                                    /// await Logger.WriteLogasTask(Logger.LogType.Running, GlobalVariable.OperationMode.DryRun.ToString(), "Robo Sequence", " CALIBSTART - Robot Picks up Calibration Completed ", " CALIBSTART - Robot Picks up Calibration Completed ");
                                }
                                else
                                {
                                    SeqGlobalClass.g_RobotResult = "0";
                                    //await Logger.WriteLogasTask(Logger.LogType.Running, GlobalVariable.OperationMode.DryRun.ToString(), "Robo Sequence", " CALIBSTART - Robot Picks up Calibration failed ", " CALIBSTART - Robot Picks up Calibration failed ");
                                }
                                SeqGlobalClass.g_RobotSeqRun = false;
                                ClearResults();
                                #endregion
                                #endregion
                                break;

                            case "BOTCCDP1":
                                #region Bottom CCD Position 1

                                #region Interlock
                                #endregion
                                #region Action
                                _Robotcmd = $"C3.1,1,0,NA,999.999,999.999,999.999,999.999,999.999,999.999," +
                                    $"{DateTime.Now.ToString("dd/MM/yyyy_HH:mm:ss:ffff")},IN,END";

                                _RobotResult = await ObjectList.Robot.RobotSendandReceiveAsync(_Robotcmd,
                                    SeqGlobalClass.g_RobotretryCount);
                                _RobotErrResult = ObjectList.RobotErr.Receive(600001);
                                AssignError(_RobotErrResult);
                                SeqGlobalClass.g_RobotSeqRun = true;

                                if (TCPCommon.ChkTCPError(_RobotResult) && _RobotResult.Split(',')[(int)Robot.OutputFormat.Start_Bit] == "0" &&
                                    _RobotResult.Split(',')[(int)Robot.OutputFormat.End_Bit] == "1" &&
                                    _RobotResult.Split(',')[(int)Robot.OutputFormat.Seq_No] == "C3.1")
                                {
                                    SeqGlobalClass.g_RobotResult = "1";

                                    RoboX_Pos = Convert.ToDouble(_RobotResult.Split(',')[(int)Robot.OutputFormat.Rbt_X]);
                                    RoboY_Pos = Convert.ToDouble(_RobotResult.Split(',')[(int)Robot.OutputFormat.Rbt_Y]);
                                    Robo_Angle = Convert.ToDouble(_RobotResult.Split(',')[(int)Robot.OutputFormat.Rbt_Z]);

                                   // await Logger.WriteLogasTask(Logger.LogType.Running, GlobalVariable.OperationMode.DryRun.ToString(), "Robo Sequence", " BOTCCDP1 - Bottom CCD - Position 1 Completed ", " BOTCCDP1 - Bottom CCD - Position 1 Completed ");
                                }
                                else
                                {
                                    SeqGlobalClass.g_RobotResult = "0";
                                    //await Logger.WriteLogasTask(Logger.LogType.Running, GlobalVariable.OperationMode.DryRun.ToString(), "Robo Sequence", " BOTCCDP1 - Bottom CCD - Position 1 failed ", " BOTCCDP1 - Bottom CCD - Position 1 failed ");
                                }
                                SeqGlobalClass.g_RobotSeqRun = false;
                                ClearResults();
                                #endregion
                                #endregion
                                break;
                            case "BOTCCDP2":
                                #region Bottom CCD Position 2

                                #region Interlock
                                #endregion
                                #region Action
                                _Robotcmd = $"C3.2,1,0,NA,999.999,999.999,999.999,999.999,999.999,999.999," +
                                    $"{DateTime.Now.ToString("dd/MM/yyyy_HH:mm:ss:ffff")},IN,END";

                                _RobotResult = await ObjectList.Robot.RobotSendandReceiveAsync(_Robotcmd,
                                    SeqGlobalClass.g_RobotretryCount);
                                _RobotErrResult = ObjectList.RobotErr.Receive(600001);
                                AssignError(_RobotErrResult);
                                SeqGlobalClass.g_RobotSeqRun = true;

                                if (TCPCommon.ChkTCPError(_RobotResult) && _RobotResult.Split(',')[(int)Robot.OutputFormat.Start_Bit] == "0" &&
                                    _RobotResult.Split(',')[(int)Robot.OutputFormat.End_Bit] == "1" &&
                                    _RobotResult.Split(',')[(int)Robot.OutputFormat.Seq_No] == "C3.2")
                                {
                                    SeqGlobalClass.g_RobotResult = "1";

                                    RoboX_Pos = Convert.ToDouble(_RobotResult.Split(',')[(int)Robot.OutputFormat.Rbt_X]);
                                    RoboY_Pos = Convert.ToDouble(_RobotResult.Split(',')[(int)Robot.OutputFormat.Rbt_Y]);
                                    Robo_Angle = Convert.ToDouble(_RobotResult.Split(',')[(int)Robot.OutputFormat.Rbt_Z]);

                                    //await Logger.WriteLogasTask(Logger.LogType.Running, GlobalVariable.OperationMode.DryRun.ToString(), "Robo Sequence", " BOTCCDP2 - Bottom CCD - Position 2 Completed ", " BOTCCDP2 - Bottom CCD - Position 2 Completed ");
                                }
                                else
                                {
                                    SeqGlobalClass.g_RobotResult = "0";
                                    //await Logger.WriteLogasTask(Logger.LogType.Running, GlobalVariable.OperationMode.DryRun.ToString(), "Robo Sequence", " BOTCCDP2 - Bottom CCD - Position 2 failed ", " BOTCCDP2 - Bottom CCD - Position 2 failed ");
                                }
                                SeqGlobalClass.g_RobotSeqRun = false;
                                ClearResults();
                                #endregion
                                #endregion
                                break;
                            case "BOTCCDP3":
                                #region Bottom CCD Position 3

                                #region Interlock
                                #endregion
                                #region Action
                                _Robotcmd = $"C3.3,1,0,NA,999.999,999.999,999.999,999.999,999.999,999.999," +
                                    $"{DateTime.Now.ToString("dd/MM/yyyy_HH:mm:ss:ffff")},IN,END";

                                _RobotResult = await ObjectList.Robot.RobotSendandReceiveAsync(_Robotcmd,
                                    SeqGlobalClass.g_RobotretryCount);
                                _RobotErrResult = ObjectList.RobotErr.Receive(600001);
                                AssignError(_RobotErrResult);
                                SeqGlobalClass.g_RobotSeqRun = true;

                                if (TCPCommon.ChkTCPError(_RobotResult) && _RobotResult.Split(',')[(int)Robot.OutputFormat.Start_Bit] == "0" &&
                                    _RobotResult.Split(',')[(int)Robot.OutputFormat.End_Bit] == "1" &&
                                    _RobotResult.Split(',')[(int)Robot.OutputFormat.Seq_No] == "C3.3")
                                {
                                    SeqGlobalClass.g_RobotResult = "1";

                                    RoboX_Pos = Convert.ToDouble(_RobotResult.Split(',')[(int)Robot.OutputFormat.Rbt_X]);
                                    RoboY_Pos = Convert.ToDouble(_RobotResult.Split(',')[(int)Robot.OutputFormat.Rbt_Y]);
                                    Robo_Angle = Convert.ToDouble(_RobotResult.Split(',')[(int)Robot.OutputFormat.Rbt_Z]);

                                    //await Logger.WriteLogasTask(Logger.LogType.Running, GlobalVariable.OperationMode.DryRun.ToString(), "Robo Sequence", " BOTCCDP3 - Bottom CCD - Position 3 Completed ", " BOTCCDP3 - Bottom CCD - Position 3 Completed ");
                                }
                                else
                                {
                                    SeqGlobalClass.g_RobotResult = "0";
                                    //await Logger.WriteLogasTask(Logger.LogType.Running, GlobalVariable.OperationMode.DryRun.ToString(), "Robo Sequence", " BOTCCDP3 - Bottom CCD - Position 3 Completed ", " BOTCCDP3 - Bottom CCD - Position 3 Completed ");
                                }
                                SeqGlobalClass.g_RobotSeqRun = false;
                                ClearResults();
                                #endregion
                                #endregion
                                break;
                            case "BOTCCDP4":
                                #region Bottom CCD Position 4

                                #region Interlock
                                #endregion
                                #region Action
                                _Robotcmd = $"C3.4,1,0,NA,999.999,999.999,999.999,999.999,999.999,999.999," +
                                    $"{DateTime.Now.ToString("dd/MM/yyyy_HH:mm:ss:ffff")},IN,END";

                                _RobotResult = await ObjectList.Robot.RobotSendandReceiveAsync(_Robotcmd,
                                    SeqGlobalClass.g_RobotretryCount);
                                _RobotErrResult = ObjectList.RobotErr.Receive(600001);
                                AssignError(_RobotErrResult);
                                SeqGlobalClass.g_RobotSeqRun = true;

                                if (TCPCommon.ChkTCPError(_RobotResult) && _RobotResult.Split(',')[(int)Robot.OutputFormat.Start_Bit] == "0" &&
                                    _RobotResult.Split(',')[(int)Robot.OutputFormat.End_Bit] == "1" &&
                                    _RobotResult.Split(',')[(int)Robot.OutputFormat.Seq_No] == "C3.4")
                                {
                                    SeqGlobalClass.g_RobotResult = "1";

                                    RoboX_Pos = Convert.ToDouble(_RobotResult.Split(',')[(int)Robot.OutputFormat.Rbt_X]);
                                    RoboY_Pos = Convert.ToDouble(_RobotResult.Split(',')[(int)Robot.OutputFormat.Rbt_Y]);
                                    Robo_Angle = Convert.ToDouble(_RobotResult.Split(',')[(int)Robot.OutputFormat.Rbt_Z]);

                                    //await Logger.WriteLogasTask(Logger.LogType.Running, GlobalVariable.OperationMode.DryRun.ToString(), "Robo Sequence", " BOTCCDP4 - Bottom CCD - Position 4 Completed ", " BOTCCDP4 - Bottom CCD - Position 4 Completed ");
                                }
                                else
                                {
                                    SeqGlobalClass.g_RobotResult = "0";
                                    //await Logger.WriteLogasTask(Logger.LogType.Running, GlobalVariable.OperationMode.DryRun.ToString(), "Robo Sequence", " BOTCCDP4 - Bottom CCD - Position 4 Completed ", " BOTCCDP4 - Bottom CCD - Position 4 Completed ");
                                }
                                SeqGlobalClass.g_RobotSeqRun = false;
                                ClearResults();
                                #endregion
                                #endregion 
                                break;
                            case "BOTCCDP5":
                                #region Bottom CCD Position 5

                                #region Interlock
                                #endregion
                                #region Action
                                _Robotcmd = $"C3.5,1,0,NA,999.999,999.999,999.999,999.999,999.999,999.999," +
                                    $"{DateTime.Now.ToString("dd/MM/yyyy_HH:mm:ss:ffff")},IN,END";

                                _RobotResult = await ObjectList.Robot.RobotSendandReceiveAsync(_Robotcmd,
                                    SeqGlobalClass.g_RobotretryCount);
                                _RobotErrResult = ObjectList.RobotErr.Receive(600001);
                                AssignError(_RobotErrResult);
                                SeqGlobalClass.g_RobotSeqRun = true;

                                if (TCPCommon.ChkTCPError(_RobotResult) && _RobotResult.Split(',')[(int)Robot.OutputFormat.Start_Bit] == "0" &&
                                    _RobotResult.Split(',')[(int)Robot.OutputFormat.End_Bit] == "1" &&
                                    _RobotResult.Split(',')[(int)Robot.OutputFormat.Seq_No] == "C3.5")
                                {
                                    SeqGlobalClass.g_RobotResult = "1";

                                    RoboX_Pos = Convert.ToDouble(_RobotResult.Split(',')[(int)Robot.OutputFormat.Rbt_X]);
                                    RoboY_Pos = Convert.ToDouble(_RobotResult.Split(',')[(int)Robot.OutputFormat.Rbt_Y]);
                                    Robo_Angle = Convert.ToDouble(_RobotResult.Split(',')[(int)Robot.OutputFormat.Rbt_Z]);

                                    //await Logger.WriteLogasTask(Logger.LogType.Running, GlobalVariable.OperationMode.DryRun.ToString(), "Robo Sequence", " BOTCCDP5 - Bottom CCD - Position 5 Completed ", " BOTCCDP5 - Bottom CCD - Position 5 Completed ");
                                }
                                else
                                {
                                    SeqGlobalClass.g_RobotResult = "0";
                                    //await Logger.WriteLogasTask(Logger.LogType.Running, GlobalVariable.OperationMode.DryRun.ToString(), "Robo Sequence", " BOTCCDP5 - Bottom CCD - Position 5 failed ", " BOTCCDP5 - Bottom CCD - Position 5 failed ");
                                }
                                SeqGlobalClass.g_RobotSeqRun = false;
                                ClearResults();
                                #endregion
                                #endregion
                                break;
                            case "BOTCCDP6":
                                #region Bottom CCD Position 6

                                #region Interlock
                                #endregion
                                #region Action
                                _Robotcmd = $"C3.6,1,0,NA,999.999,999.999,999.999,999.999,999.999,999.999," +
                                    $"{DateTime.Now.ToString("dd/MM/yyyy_HH:mm:ss:ffff")},IN,END";

                                _RobotResult = await ObjectList.Robot.RobotSendandReceiveAsync(_Robotcmd,
                                    SeqGlobalClass.g_RobotretryCount);
                                _RobotErrResult = ObjectList.RobotErr.Receive(600001);
                                AssignError(_RobotErrResult);
                                SeqGlobalClass.g_RobotSeqRun = true;

                                if (TCPCommon.ChkTCPError(_RobotResult) && _RobotResult.Split(',')[(int)Robot.OutputFormat.Start_Bit] == "0" &&
                                    _RobotResult.Split(',')[(int)Robot.OutputFormat.End_Bit] == "1" &&
                                    _RobotResult.Split(',')[(int)Robot.OutputFormat.Seq_No] == "C3.6")
                                {
                                    SeqGlobalClass.g_RobotResult = "1";

                                    RoboX_Pos = Convert.ToDouble(_RobotResult.Split(',')[(int)Robot.OutputFormat.Rbt_X]);
                                    RoboY_Pos = Convert.ToDouble(_RobotResult.Split(',')[(int)Robot.OutputFormat.Rbt_Y]);
                                    Robo_Angle = Convert.ToDouble(_RobotResult.Split(',')[(int)Robot.OutputFormat.Rbt_Z]);

                                    //await Logger.WriteLogasTask(Logger.LogType.Running, GlobalVariable.OperationMode.DryRun.ToString(), "Robo Sequence", " BOTCCDP6 - Bottom CCD - Position 6 Completed ", " BOTCCDP6 - Bottom CCD - Position 6 Completed ");
                                }
                                else
                                {
                                    SeqGlobalClass.g_RobotResult = "0";
                                    //await Logger.WriteLogasTask(Logger.LogType.Running, GlobalVariable.OperationMode.DryRun.ToString(), "Robo Sequence", " BOTCCDP6 - Bottom CCD - Position 6 failed ", " BOTCCDP6 - Bottom CCD - Position 6 failed ");
                                }
                                SeqGlobalClass.g_RobotSeqRun = false;
                                ClearResults();
                                #endregion
                                #endregion
                                break;
                            case "BOTCCDP7":
                                #region Bottom CCD Position 7

                                #region Interlock
                                #endregion
                                #region Action
                                _Robotcmd = $"C3.7,1,0,NA,999.999,999.999,999.999,999.999,999.999,999.999," +
                                    $"{DateTime.Now.ToString("dd/MM/yyyy_HH:mm:ss:ffff")},IN,END";

                                _RobotResult = await ObjectList.Robot.RobotSendandReceiveAsync(_Robotcmd,
                                    SeqGlobalClass.g_RobotretryCount);
                                _RobotErrResult = ObjectList.RobotErr.Receive(600001);
                                AssignError(_RobotErrResult);
                                SeqGlobalClass.g_RobotSeqRun = true;

                                if (TCPCommon.ChkTCPError(_RobotResult) && _RobotResult.Split(',')[(int)Robot.OutputFormat.Start_Bit] == "0" &&
                                    _RobotResult.Split(',')[(int)Robot.OutputFormat.End_Bit] == "1" &&
                                    _RobotResult.Split(',')[(int)Robot.OutputFormat.Seq_No] == "C3.7")
                                {
                                    SeqGlobalClass.g_RobotResult = "1";

                                    RoboX_Pos = Convert.ToDouble(_RobotResult.Split(',')[(int)Robot.OutputFormat.Rbt_X]);
                                    RoboY_Pos = Convert.ToDouble(_RobotResult.Split(',')[(int)Robot.OutputFormat.Rbt_Y]);
                                    Robo_Angle = Convert.ToDouble(_RobotResult.Split(',')[(int)Robot.OutputFormat.Rbt_Z]);

                                   // await Logger.WriteLogasTask(Logger.LogType.Running, GlobalVariable.OperationMode.DryRun.ToString(), "Robo Sequence", " BOTCCDP7 - Bottom CCD - Position 7 Completed ", " BOTCCDP7 - Bottom CCD - Position 7 Completed ");
                                }
                                else
                                {
                                    SeqGlobalClass.g_RobotResult = "0";
                                    //await Logger.WriteLogasTask(Logger.LogType.Running, GlobalVariable.OperationMode.DryRun.ToString(), "Robo Sequence", " BOTCCDP7 - Bottom CCD - Position 7 Completed ", " BOTCCDP7 - Bottom CCD - Position 7 Completed ");
                                }
                                SeqGlobalClass.g_RobotSeqRun = false;
                                ClearResults();
                                #endregion
                                #endregion
                                break;
                            case "BOTCCDP8":
                                #region Bottom CCD Position 8

                                #region Interlock
                                #endregion
                                #region Action
                                _Robotcmd = $"C3.8,1,0,NA,999.999,999.999,999.999,999.999,999.999,999.999," +
                                    $"{DateTime.Now.ToString("dd/MM/yyyy_HH:mm:ss:ffff")},IN,END";

                                _RobotResult = await ObjectList.Robot.RobotSendandReceiveAsync(_Robotcmd,
                                    SeqGlobalClass.g_RobotretryCount);
                                _RobotErrResult = ObjectList.RobotErr.Receive(600001);
                                AssignError(_RobotErrResult);
                                SeqGlobalClass.g_RobotSeqRun = true;

                                if (TCPCommon.ChkTCPError(_RobotResult) && _RobotResult.Split(',')[(int)Robot.OutputFormat.Start_Bit] == "0" &&
                                    _RobotResult.Split(',')[(int)Robot.OutputFormat.End_Bit] == "1" &&
                                    _RobotResult.Split(',')[(int)Robot.OutputFormat.Seq_No] == "C3.8")
                                {
                                    SeqGlobalClass.g_RobotResult = "1";

                                    RoboX_Pos = Convert.ToDouble(_RobotResult.Split(',')[(int)Robot.OutputFormat.Rbt_X]);
                                    RoboY_Pos = Convert.ToDouble(_RobotResult.Split(',')[(int)Robot.OutputFormat.Rbt_Y]);
                                    Robo_Angle = Convert.ToDouble(_RobotResult.Split(',')[(int)Robot.OutputFormat.Rbt_Z]);

                                    //await Logger.WriteLogasTask(Logger.LogType.Running, GlobalVariable.OperationMode.DryRun.ToString(), "Robo Sequence", " BOTCCDP8 - Bottom CCD - Position 8 Completed ", " BOTCCDP8 - Bottom CCD - Position 8 Completed ");
                                }
                                else
                                {
                                    SeqGlobalClass.g_RobotResult = "0";
                                    //await Logger.WriteLogasTask(Logger.LogType.Running, GlobalVariable.OperationMode.DryRun.ToString(), "Robo Sequence", " BOTCCDP8 - Bottom CCD - Position 8 failed ", " BOTCCDP8 - Bottom CCD - Position 8 failed ");
                                }
                                SeqGlobalClass.g_RobotSeqRun = false;
                                ClearResults();
                                #endregion
                                #endregion
                                break;
                            case "BOTCCDP9":
                                #region Bottom CCD Position 9

                                #region Interlock
                                #endregion
                                #region Action
                                _Robotcmd = $"C3.9,1,0,NA,999.999,999.999,999.999,999.999,999.999,999.999," +
                                    $"{DateTime.Now.ToString("dd/MM/yyyy_HH:mm:ss:ffff")},IN,END";

                                _RobotResult = await ObjectList.Robot.RobotSendandReceiveAsync(_Robotcmd,
                                    SeqGlobalClass.g_RobotretryCount);
                                _RobotErrResult = ObjectList.RobotErr.Receive(600001);
                                AssignError(_RobotErrResult);
                                SeqGlobalClass.g_RobotSeqRun = true;

                                if (TCPCommon.ChkTCPError(_RobotResult) && _RobotResult.Split(',')[(int)Robot.OutputFormat.Start_Bit] == "0" &&
                                    _RobotResult.Split(',')[(int)Robot.OutputFormat.End_Bit] == "1" &&
                                    _RobotResult.Split(',')[(int)Robot.OutputFormat.Seq_No] == "C3.9")
                                {
                                    SeqGlobalClass.g_RobotResult = "1";

                                    RoboX_Pos = Convert.ToDouble(_RobotResult.Split(',')[(int)Robot.OutputFormat.Rbt_X]);
                                    RoboY_Pos = Convert.ToDouble(_RobotResult.Split(',')[(int)Robot.OutputFormat.Rbt_Y]);
                                    Robo_Angle = Convert.ToDouble(_RobotResult.Split(',')[(int)Robot.OutputFormat.Rbt_Z]);

                                    //await Logger.WriteLogasTask(Logger.LogType.Running, GlobalVariable.OperationMode.DryRun.ToString(), "Robo Sequence", " BOTCCDP9 - Bottom CCD - Position 9 Completed ", " BOTCCDP9 - Bottom CCD - Position 9 Completed ");
                                }
                                else
                                {
                                    SeqGlobalClass.g_RobotResult = "0";
                                    //await Logger.WriteLogasTask(Logger.LogType.Running, GlobalVariable.OperationMode.DryRun.ToString(), "Robo Sequence", " BOTCCDP9 - Robot ", " BOTCCDP9 - Bottom CCD - Position 9 failed ");
                                }
                                SeqGlobalClass.g_RobotSeqRun = false;
                                ClearResults();
                                #endregion
                                #endregion
                                break;
                            case "BOTCCDP10":
                                #region Bottom CCD Position 10

                                #region Interlock
                                #endregion
                                #region Action
                                _Robotcmd = $"C3.10,1,0,NA,999.999,999.999,999.999,999.999,999.999,999.999," +
                                    $"{DateTime.Now.ToString("dd/MM/yyyy_HH:mm:ss:ffff")},IN,END";

                                _RobotResult = await ObjectList.Robot.RobotSendandReceiveAsync(_Robotcmd,
                                    SeqGlobalClass.g_RobotretryCount);
                                _RobotErrResult = ObjectList.RobotErr.Receive(600001);
                                AssignError(_RobotErrResult);
                                SeqGlobalClass.g_RobotSeqRun = true;

                                if (TCPCommon.ChkTCPError(_RobotResult) && _RobotResult.Split(',')[(int)Robot.OutputFormat.Start_Bit] == "0" &&
                                    _RobotResult.Split(',')[(int)Robot.OutputFormat.End_Bit] == "1" &&
                                    _RobotResult.Split(',')[(int)Robot.OutputFormat.Seq_No] == "C3.10")
                                {
                                    SeqGlobalClass.g_RobotResult = "1";

                                    RoboX_Pos = Convert.ToDouble(_RobotResult.Split(',')[(int)Robot.OutputFormat.Rbt_X]);
                                    RoboY_Pos = Convert.ToDouble(_RobotResult.Split(',')[(int)Robot.OutputFormat.Rbt_Y]);
                                    Robo_Angle = Convert.ToDouble(_RobotResult.Split(',')[(int)Robot.OutputFormat.Rbt_Z]);

                                    //await Logger.WriteLogasTask(Logger.LogType.Running, GlobalVariable.OperationMode.DryRun.ToString(), "Robo Sequence", " BOTCCDP10 - Bottom CCD - Position 10 Completed ", " BOTCCDP10 - Bottom CCD - Position 10 Completed ");
                                }
                                else
                                {
                                    SeqGlobalClass.g_RobotResult = "0";
                                    //await Logger.WriteLogasTask(Logger.LogType.Running, GlobalVariable.OperationMode.DryRun.ToString(), "Robo Sequence", " BOTCCDP10 - Bottom CCD - Position 10 failed ", " BOTCCDP10 - Bottom CCD - Position 10 failed ");
                                }
                                SeqGlobalClass.g_RobotSeqRun = false;
                                ClearResults();
                                #endregion
                                #endregion
                                break;
                            case "BOTCCDP11":
                                #region Bottom CCD Position 11

                                #region Interlock
                                #endregion
                                #region Action
                                _Robotcmd = $"C3.11,1,0,NA,999.999,999.999,999.999,999.999,999.999,999.999," +
                                    $"{DateTime.Now.ToString("dd/MM/yyyy_HH:mm:ss:ffff")},IN,END";

                                _RobotResult = await ObjectList.Robot.RobotSendandReceiveAsync(_Robotcmd,
                                    SeqGlobalClass.g_RobotretryCount);
                                _RobotErrResult = ObjectList.RobotErr.Receive(600001);
                                AssignError(_RobotErrResult);
                                SeqGlobalClass.g_RobotSeqRun = true;

                                if (TCPCommon.ChkTCPError(_RobotResult) && _RobotResult.Split(',')[(int)Robot.OutputFormat.Start_Bit] == "0" &&
                                    _RobotResult.Split(',')[(int)Robot.OutputFormat.End_Bit] == "1" &&
                                    _RobotResult.Split(',')[(int)Robot.OutputFormat.Seq_No] == "C3.11")
                                {
                                    SeqGlobalClass.g_RobotResult = "1";

                                    RoboX_Pos = Convert.ToDouble(_RobotResult.Split(',')[(int)Robot.OutputFormat.Rbt_X]);
                                    RoboY_Pos = Convert.ToDouble(_RobotResult.Split(',')[(int)Robot.OutputFormat.Rbt_Y]);
                                    Robo_Angle = Convert.ToDouble(_RobotResult.Split(',')[(int)Robot.OutputFormat.Rbt_Z]);

                                    //await Logger.WriteLogasTask(Logger.LogType.Running, GlobalVariable.OperationMode.DryRun.ToString(), "Robo Sequence", " BOTCCDP11 - BOTCCDP11\", \"Bottom CCD - Position 11 Completed ", " BOTCCDP11 - BOTCCDP11\", \"Bottom CCD - Position 11 Completed ");
                                }
                                else
                                {
                                    SeqGlobalClass.g_RobotResult = "0";
                                    //await Logger.WriteLogasTask(Logger.LogType.Running, GlobalVariable.OperationMode.DryRun.ToString(), "Robo Sequence", " BOTCCDP11 - BOTCCDP11\", \"Bottom CCD - Position 11 failed ", " BOTCCDP11 - BOTCCDP11\", \"Bottom CCD - Position 11 failed ");
                                }
                                SeqGlobalClass.g_RobotSeqRun = false;
                                ClearResults();
                                #endregion
                                #endregion
                                break;

                            case "C4.1":
                                #region Bottom CCD - Position 11 --> Place the Calibration sheet on the Conveyor1

                                #region Interlock
                                #endregion
                                #region Action
                                _Robotcmd = $"C4.1,1,0,NA,999.999,999.999,999.999,999.999,999.999,999.999," +
                                    $"{DateTime.Now.ToString("dd/MM/yyyy_HH:mm:ss:ffff")},IN,END";

                                _RobotResult = await ObjectList.Robot.RobotSendandReceiveAsync(_Robotcmd,
                                    SeqGlobalClass.g_RobotretryCount);
                                _RobotErrResult = ObjectList.RobotErr.Receive(600001);
                                AssignError(_RobotErrResult);
                                SeqGlobalClass.g_RobotSeqRun = true;

                                if (TCPCommon.ChkTCPError(_RobotResult) && _RobotResult.Split(',')[(int)Robot.OutputFormat.Start_Bit] == "0" &&
                                    _RobotResult.Split(',')[(int)Robot.OutputFormat.End_Bit] == "1" &&
                                    _RobotResult.Split(',')[(int)Robot.OutputFormat.Seq_No] == "C4.1")
                                {
                                    SeqGlobalClass.g_RobotResult = "1";

                                    RoboX_Pos = Convert.ToDouble(_RobotResult.Split(',')[(int)Robot.OutputFormat.Rbt_X]);
                                    RoboY_Pos = Convert.ToDouble(_RobotResult.Split(',')[(int)Robot.OutputFormat.Rbt_Y]);
                                    Robo_Angle = Convert.ToDouble(_RobotResult.Split(',')[(int)Robot.OutputFormat.Rbt_Z]);
                                    //await Logger.WriteLogasTask(Logger.LogType.Running, GlobalVariable.OperationMode.DryRun.ToString(), "Robo Sequence", " BOTCCDP11_FEEDERPICK - Bottom CCD - Position 11 -> Feeder Pick Position Completed ", " BOTCCDP11_FEEDERPICK - Bottom CCD - Position 11 -> Feeder Pick Position Completed ");
                                }
                                else
                                {
                                    SeqGlobalClass.g_RobotResult = "0";
                                    //await Logger.WriteLogasTask(Logger.LogType.Running, GlobalVariable.OperationMode.DryRun.ToString(), "Robo Sequence", " BOTCCDP11_FEEDERPICK - Bottom CCD - Position 11 -> Feeder Pick Position failed ", " BOTCCDP11_FEEDERPICK - Bottom CCD - Position 11 -> Feeder Pick Position failed ");
                                }
                                SeqGlobalClass.g_RobotSeqRun = false;
                                ClearResults();
                                #endregion
                                #endregion
                                break;
                            case "C4.2":
                                #region Bottom CCD - Position 11 --> Place the Calibration sheet on the Conveyor2

                                #region Interlock
                                #endregion
                                #region Action
                                _Robotcmd = $"C4.2,1,0,NA,999.999,999.999,999.999,999.999,999.999,999.999," +
                                    $"{DateTime.Now.ToString("dd/MM/yyyy_HH:mm:ss:ffff")},IN,END";

                                _RobotResult = await ObjectList.Robot.RobotSendandReceiveAsync(_Robotcmd,
                                    SeqGlobalClass.g_RobotretryCount);
                                _RobotErrResult = ObjectList.RobotErr.Receive(600001);
                                AssignError(_RobotErrResult);
                                SeqGlobalClass.g_RobotSeqRun = true;

                                if (TCPCommon.ChkTCPError(_RobotResult) && _RobotResult.Split(',')[(int)Robot.OutputFormat.Start_Bit] == "0" &&
                                    _RobotResult.Split(',')[(int)Robot.OutputFormat.End_Bit] == "1" &&
                                    _RobotResult.Split(',')[(int)Robot.OutputFormat.Seq_No] == "C4.2")
                                {
                                    SeqGlobalClass.g_RobotResult = "1";

                                    RoboX_Pos = Convert.ToDouble(_RobotResult.Split(',')[(int)Robot.OutputFormat.Rbt_X]);
                                    RoboY_Pos = Convert.ToDouble(_RobotResult.Split(',')[(int)Robot.OutputFormat.Rbt_Y]);
                                    Robo_Angle = Convert.ToDouble(_RobotResult.Split(',')[(int)Robot.OutputFormat.Rbt_Z]);

                                    //await Logger.WriteLogasTask(Logger.LogType.Running, GlobalVariable.OperationMode.DryRun.ToString(), "Robo Sequence", " FEEDERPICKPTFM -  Feeder Pick Platform Completed", " FEEDERPICKPTFM -  Feeder Pick Platform Completed ");
                                }
                                else
                                {
                                    SeqGlobalClass.g_RobotResult = "0";
                                    //await Logger.WriteLogasTask(Logger.LogType.Running, GlobalVariable.OperationMode.DryRun.ToString(), "Robo Sequence", " FEEDERPICKPTFM - Feeder Pick Platform failed ", " FEEDERPICKPTFM - Feeder Pick Platform failed ");
                                }
                                SeqGlobalClass.g_RobotSeqRun = false;
                                ClearResults();
                                #endregion
                                #endregion
                                break;
                            case "4.3":
                                #region Bottom CCD - Position 11 --> Place the Calibration sheet on the Bottom CCD Conveyor

                                #region Interlock
                                #endregion
                                #region Action
                                _Robotcmd = $"C4.3,1,0,NA,999.999,999.999,999.999,999.999,999.999,999.999," +
                                    $"{DateTime.Now.ToString("dd/MM/yyyy_HH:mm:ss:ffff")},IN,END";

                                _RobotResult = await ObjectList.Robot.RobotSendandReceiveAsync(_Robotcmd,
                                    SeqGlobalClass.g_RobotretryCount);
                                _RobotErrResult = ObjectList.RobotErr.Receive(600001);
                                AssignError(_RobotErrResult);
                                SeqGlobalClass.g_RobotSeqRun = true;

                                if (TCPCommon.ChkTCPError(_RobotResult) && _RobotResult.Split(',')[(int)Robot.OutputFormat.Start_Bit] == "0" &&
                                    _RobotResult.Split(',')[(int)Robot.OutputFormat.End_Bit] == "1" &&
                                    _RobotResult.Split(',')[(int)Robot.OutputFormat.Seq_No] == "C4.3")
                                {
                                    SeqGlobalClass.g_RobotResult = "1";

                                    RoboX_Pos = Convert.ToDouble(_RobotResult.Split(',')[(int)Robot.OutputFormat.Rbt_X]);
                                    RoboY_Pos = Convert.ToDouble(_RobotResult.Split(',')[(int)Robot.OutputFormat.Rbt_Y]);
                                    Robo_Angle = Convert.ToDouble(_RobotResult.Split(',')[(int)Robot.OutputFormat.Rbt_Z]);
                                    //await Logger.WriteLogasTask(Logger.LogType.Running, GlobalVariable.OperationMode.DryRun.ToString(), "Robo Sequence", " BOTCCDP11_FEEDERPICK - Bottom CCD - Position 11 -> Feeder Pick Position Completed ", " BOTCCDP11_FEEDERPICK - Bottom CCD - Position 11 -> Feeder Pick Position Completed ");
                                }
                                else
                                {
                                    SeqGlobalClass.g_RobotResult = "0";
                                    //await Logger.WriteLogasTask(Logger.LogType.Running, GlobalVariable.OperationMode.DryRun.ToString(), "Robo Sequence", " BOTCCDP11_FEEDERPICK - Bottom CCD - Position 11 -> Feeder Pick Position failed ", " BOTCCDP11_FEEDERPICK - Bottom CCD - Position 11 -> Feeder Pick Position failed ");
                                }
                                SeqGlobalClass.g_RobotSeqRun = false;
                                ClearResults();
                                #endregion
                                #endregion
                                break;

                            #endregion

                            #region Static Mode

                            #region XAA - BottomCCD Dynamic Repeatability Protocol (CCD 5)
                            case "S1_1":
                                #region Robot Picks up Calibration Sheet from Conveyor --> BottomCCD Position
                                #region Interlock
                                #endregion
                                #region Action
                                _Robotcmd = $"S1_1,1,0,NA,999.999.999.999,999.999,999.999,999.999,999.999," +
                                    $"{DateTime.Now.ToString("dd/MM/yyyy_HH:mm:ss:ffff")},IN,END";

                                _RobotResult = await ObjectList.Robot.RobotSendandReceiveAsync(_Robotcmd, SeqGlobalClass.g_RobotretryCount);
                                _RobotErrResult = ObjectList.RobotErr.Receive(600001);
                                AssignError(_RobotErrResult);
                                SeqGlobalClass.g_RobotSeqRun = true;

                                if (TCPCommon.ChkTCPError(_RobotResult) && _RobotResult.Split(',')[(int)Robot.OutputFormat.Start_Bit] == "0" &&
                                    _RobotResult.Split(',')[(int)Robot.OutputFormat.End_Bit] == "1" &&
                                    _RobotResult.Split(',')[(int)Robot.OutputFormat.Seq_No] == "S1_1")
                                {
                                    SeqGlobalClass.g_RobotResult = "1";

                                    RoboX_Pos = Convert.ToDouble(_RobotResult.Split(',')[(int)Robot.OutputFormat.Rbt_X]);
                                    RoboY_Pos = Convert.ToDouble(_RobotResult.Split(',')[(int)Robot.OutputFormat.Rbt_Y]);
                                    Robo_Angle = Convert.ToDouble(_RobotResult.Split(',')[(int)Robot.OutputFormat.Rbt_Z]);

                                    /// await Logger.WriteLogasTask(Logger.LogType.Running, GlobalVariable.OperationMode.DryRun.ToString(), "Robo Sequence", " CALIBSTART - Robot Picks up Calibration Completed ", " CALIBSTART - Robot Picks up Calibration Completed ");
                                }
                                else
                                {
                                    SeqGlobalClass.g_RobotResult = "0";
                                    //await Logger.WriteLogasTask(Logger.LogType.Running, GlobalVariable.OperationMode.DryRun.ToString(), "Robo Sequence", " CALIBSTART - Robot Picks up Calibration failed ", " CALIBSTART - Robot Picks up Calibration failed ");
                                }
                                SeqGlobalClass.g_RobotSeqRun = false;
                                ClearResults();
                                #endregion
                                #endregion
                                break;
                            case "S1_2":
                                #region Can be repeated multiple times (Moves 50mm away from Bottom CCD Pos -> Back to BottomCCd Position)
                                #region Interlock
                                #endregion
                                #region Action
                                _Robotcmd = $"S1_2,1,0,NA,999.999.999.999,999.999,999.999,999.999,999.999," +
                                    $"{DateTime.Now.ToString("dd/MM/yyyy_HH:mm:ss:ffff")},IN,END";

                                _RobotResult = await ObjectList.Robot.RobotSendandReceiveAsync(_Robotcmd, SeqGlobalClass.g_RobotretryCount);
                                _RobotErrResult = ObjectList.RobotErr.Receive(600001);
                                AssignError(_RobotErrResult);
                                SeqGlobalClass.g_RobotSeqRun = true;

                                if (TCPCommon.ChkTCPError(_RobotResult) && _RobotResult.Split(',')[(int)Robot.OutputFormat.Start_Bit] == "0" &&
                                    _RobotResult.Split(',')[(int)Robot.OutputFormat.End_Bit] == "1" &&
                                    _RobotResult.Split(',')[(int)Robot.OutputFormat.Seq_No] == "D1_2")
                                {
                                    SeqGlobalClass.g_RobotResult = "1";

                                    RoboX_Pos = Convert.ToDouble(_RobotResult.Split(',')[(int)Robot.OutputFormat.Rbt_X]);
                                    RoboY_Pos = Convert.ToDouble(_RobotResult.Split(',')[(int)Robot.OutputFormat.Rbt_Y]);
                                    Robo_Angle = Convert.ToDouble(_RobotResult.Split(',')[(int)Robot.OutputFormat.Rbt_Z]);

                                    /// await Logger.WriteLogasTask(Logger.LogType.Running, GlobalVariable.OperationMode.DryRun.ToString(), "Robo Sequence", " CALIBSTART - Robot Picks up Calibration Completed ", " CALIBSTART - Robot Picks up Calibration Completed ");
                                }
                                else
                                {
                                    SeqGlobalClass.g_RobotResult = "0";
                                    //await Logger.WriteLogasTask(Logger.LogType.Running, GlobalVariable.OperationMode.DryRun.ToString(), "Robo Sequence", " CALIBSTART - Robot Picks up Calibration failed ", " CALIBSTART - Robot Picks up Calibration failed ");
                                }
                                SeqGlobalClass.g_RobotSeqRun = false;
                                ClearResults();
                                #endregion
                                #endregion
                                break;
                            #endregion

                            #region XAA - Pick Side Static Repeatability Protocol (CCD 1 & CCD 2)
                            case "S2_1":
                                #region Robot Home Position-->Pick Safe-->Pick side CCD Position
                                #region Interlock
                                #endregion
                                #region Action
                                _Robotcmd = $"S2_1,1,0,NA,999.999.999.999,999.999,999.999,999.999,999.999," +
                                    $"{DateTime.Now.ToString("dd/MM/yyyy_HH:mm:ss:ffff")},IN,END";

                                _RobotResult = await ObjectList.Robot.RobotSendandReceiveAsync(_Robotcmd, SeqGlobalClass.g_RobotretryCount);
                                _RobotErrResult = ObjectList.RobotErr.Receive(600001);
                                AssignError(_RobotErrResult);
                                SeqGlobalClass.g_RobotSeqRun = true;

                                if (TCPCommon.ChkTCPError(_RobotResult) && _RobotResult.Split(',')[(int)Robot.OutputFormat.Start_Bit] == "0" &&
                                    _RobotResult.Split(',')[(int)Robot.OutputFormat.End_Bit] == "1" &&
                                    _RobotResult.Split(',')[(int)Robot.OutputFormat.Seq_No] == "S2_1")
                                {
                                    SeqGlobalClass.g_RobotResult = "1";

                                    RoboX_Pos = Convert.ToDouble(_RobotResult.Split(',')[(int)Robot.OutputFormat.Rbt_X]);
                                    RoboY_Pos = Convert.ToDouble(_RobotResult.Split(',')[(int)Robot.OutputFormat.Rbt_Y]);
                                    Robo_Angle = Convert.ToDouble(_RobotResult.Split(',')[(int)Robot.OutputFormat.Rbt_Z]);

                                    /// await Logger.WriteLogasTask(Logger.LogType.Running, GlobalVariable.OperationMode.DryRun.ToString(), "Robo Sequence", " CALIBSTART - Robot Picks up Calibration Completed ", " CALIBSTART - Robot Picks up Calibration Completed ");
                                }
                                else
                                {
                                    SeqGlobalClass.g_RobotResult = "0";
                                    //await Logger.WriteLogasTask(Logger.LogType.Running, GlobalVariable.OperationMode.DryRun.ToString(), "Robo Sequence", " CALIBSTART - Robot Picks up Calibration failed ", " CALIBSTART - Robot Picks up Calibration failed ");
                                }
                                SeqGlobalClass.g_RobotSeqRun = false;
                                ClearResults();
                                #endregion
                                #endregion
                                break;
                            case "S2_2":
                                #region Pick side CCD Pos-->Pick Safe --> Home Position
                                #region Interlock
                                #endregion
                                #region Action
                                _Robotcmd = $"S2_2,1,0,NA,999.999.999.999,999.999,999.999,999.999,999.999," +
                                    $"{DateTime.Now.ToString("dd/MM/yyyy_HH:mm:ss:ffff")},IN,END";

                                _RobotResult = await ObjectList.Robot.RobotSendandReceiveAsync(_Robotcmd, SeqGlobalClass.g_RobotretryCount);
                                _RobotErrResult = ObjectList.RobotErr.Receive(600001);
                                AssignError(_RobotErrResult);
                                SeqGlobalClass.g_RobotSeqRun = true;

                                if (TCPCommon.ChkTCPError(_RobotResult) && _RobotResult.Split(',')[(int)Robot.OutputFormat.Start_Bit] == "0" &&
                                    _RobotResult.Split(',')[(int)Robot.OutputFormat.End_Bit] == "1" &&
                                    _RobotResult.Split(',')[(int)Robot.OutputFormat.Seq_No] == "S2_2")
                                {
                                    SeqGlobalClass.g_RobotResult = "1";

                                    RoboX_Pos = Convert.ToDouble(_RobotResult.Split(',')[(int)Robot.OutputFormat.Rbt_X]);
                                    RoboY_Pos = Convert.ToDouble(_RobotResult.Split(',')[(int)Robot.OutputFormat.Rbt_Y]);
                                    Robo_Angle = Convert.ToDouble(_RobotResult.Split(',')[(int)Robot.OutputFormat.Rbt_Z]);

                                    /// await Logger.WriteLogasTask(Logger.LogType.Running, GlobalVariable.OperationMode.DryRun.ToString(), "Robo Sequence", " CALIBSTART - Robot Picks up Calibration Completed ", " CALIBSTART - Robot Picks up Calibration Completed ");
                                }
                                else
                                {
                                    SeqGlobalClass.g_RobotResult = "0";
                                    //await Logger.WriteLogasTask(Logger.LogType.Running, GlobalVariable.OperationMode.DryRun.ToString(), "Robo Sequence", " CALIBSTART - Robot Picks up Calibration failed ", " CALIBSTART - Robot Picks up Calibration failed ");
                                }
                                SeqGlobalClass.g_RobotSeqRun = false;
                                ClearResults();
                                #endregion
                                #endregion
                                break;
                            #endregion

                            #region XAA - Place Side Static Repeatability Protocol - Conveyor 1 (CCD 3 & CCD 4)
                            case "S3_1":
                                #region Robot Home Position-->Place Safe-->Place side CCD Position
                                #region Interlock
                                #endregion
                                #region Action
                                _Robotcmd = $"S3_1,1,0,NA,999.999.999.999,999.999,999.999,999.999,999.999," +
                                    $"{DateTime.Now.ToString("dd/MM/yyyy_HH:mm:ss:ffff")},IN,END";

                                _RobotResult = await ObjectList.Robot.RobotSendandReceiveAsync(_Robotcmd, SeqGlobalClass.g_RobotretryCount);
                                _RobotErrResult = ObjectList.RobotErr.Receive(600001);
                                AssignError(_RobotErrResult);
                                SeqGlobalClass.g_RobotSeqRun = true;

                                if (TCPCommon.ChkTCPError(_RobotResult) && _RobotResult.Split(',')[(int)Robot.OutputFormat.Start_Bit] == "0" &&
                                    _RobotResult.Split(',')[(int)Robot.OutputFormat.End_Bit] == "1" &&
                                    _RobotResult.Split(',')[(int)Robot.OutputFormat.Seq_No] == "S3_1")
                                {
                                    SeqGlobalClass.g_RobotResult = "1";

                                    RoboX_Pos = Convert.ToDouble(_RobotResult.Split(',')[(int)Robot.OutputFormat.Rbt_X]);
                                    RoboY_Pos = Convert.ToDouble(_RobotResult.Split(',')[(int)Robot.OutputFormat.Rbt_Y]);
                                    Robo_Angle = Convert.ToDouble(_RobotResult.Split(',')[(int)Robot.OutputFormat.Rbt_Z]);

                                    /// await Logger.WriteLogasTask(Logger.LogType.Running, GlobalVariable.OperationMode.DryRun.ToString(), "Robo Sequence", " CALIBSTART - Robot Picks up Calibration Completed ", " CALIBSTART - Robot Picks up Calibration Completed ");
                                }
                                else
                                {
                                    SeqGlobalClass.g_RobotResult = "0";
                                    //await Logger.WriteLogasTask(Logger.LogType.Running, GlobalVariable.OperationMode.DryRun.ToString(), "Robo Sequence", " CALIBSTART - Robot Picks up Calibration failed ", " CALIBSTART - Robot Picks up Calibration failed ");
                                }
                                SeqGlobalClass.g_RobotSeqRun = false;
                                ClearResults();
                                #endregion
                                #endregion
                                break;
                            case "S3_2":
                                #region Place side CCD Pos-->Place Safe --> Home Position
                                #region Interlock
                                #endregion
                                #region Action
                                _Robotcmd = $"S3_2,1,0,NA,999.999.999.999,999.999,999.999,999.999,999.999," +
                                    $"{DateTime.Now.ToString("dd/MM/yyyy_HH:mm:ss:ffff")},IN,END";

                                _RobotResult = await ObjectList.Robot.RobotSendandReceiveAsync(_Robotcmd, SeqGlobalClass.g_RobotretryCount);
                                _RobotErrResult = ObjectList.RobotErr.Receive(600001);
                                AssignError(_RobotErrResult);
                                SeqGlobalClass.g_RobotSeqRun = true;

                                if (TCPCommon.ChkTCPError(_RobotResult) && _RobotResult.Split(',')[(int)Robot.OutputFormat.Start_Bit] == "0" &&
                                    _RobotResult.Split(',')[(int)Robot.OutputFormat.End_Bit] == "1" &&
                                    _RobotResult.Split(',')[(int)Robot.OutputFormat.Seq_No] == "S3_2")
                                {
                                    SeqGlobalClass.g_RobotResult = "1";

                                    RoboX_Pos = Convert.ToDouble(_RobotResult.Split(',')[(int)Robot.OutputFormat.Rbt_X]);
                                    RoboY_Pos = Convert.ToDouble(_RobotResult.Split(',')[(int)Robot.OutputFormat.Rbt_Y]);
                                    Robo_Angle = Convert.ToDouble(_RobotResult.Split(',')[(int)Robot.OutputFormat.Rbt_Z]);

                                    /// await Logger.WriteLogasTask(Logger.LogType.Running, GlobalVariable.OperationMode.DryRun.ToString(), "Robo Sequence", " CALIBSTART - Robot Picks up Calibration Completed ", " CALIBSTART - Robot Picks up Calibration Completed ");
                                }
                                else
                                {
                                    SeqGlobalClass.g_RobotResult = "0";
                                    //await Logger.WriteLogasTask(Logger.LogType.Running, GlobalVariable.OperationMode.DryRun.ToString(), "Robo Sequence", " CALIBSTART - Robot Picks up Calibration failed ", " CALIBSTART - Robot Picks up Calibration failed ");
                                }
                                SeqGlobalClass.g_RobotSeqRun = false;
                                ClearResults();
                                #endregion
                                #endregion
                                break;
                            #endregion

                            #region XAA - Place Side Static Repeatability Protocol - Conveyor 2 (CCD 6 & CCD 7)
                            case "S4_1":
                                #region Robot Home Position-->Place Safe-->Place side CCD Position
                                #region Interlock
                                #endregion
                                #region Action
                                _Robotcmd = $"S4_1,1,0,NA,999.999.999.999,999.999,999.999,999.999,999.999," +
                                    $"{DateTime.Now.ToString("dd/MM/yyyy_HH:mm:ss:ffff")},IN,END";

                                _RobotResult = await ObjectList.Robot.RobotSendandReceiveAsync(_Robotcmd, SeqGlobalClass.g_RobotretryCount);
                                _RobotErrResult = ObjectList.RobotErr.Receive(600001);
                                AssignError(_RobotErrResult);
                                SeqGlobalClass.g_RobotSeqRun = true;

                                if (TCPCommon.ChkTCPError(_RobotResult) && _RobotResult.Split(',')[(int)Robot.OutputFormat.Start_Bit] == "0" &&
                                    _RobotResult.Split(',')[(int)Robot.OutputFormat.End_Bit] == "1" &&
                                    _RobotResult.Split(',')[(int)Robot.OutputFormat.Seq_No] == "S4_1")
                                {
                                    SeqGlobalClass.g_RobotResult = "1";

                                    RoboX_Pos = Convert.ToDouble(_RobotResult.Split(',')[(int)Robot.OutputFormat.Rbt_X]);
                                    RoboY_Pos = Convert.ToDouble(_RobotResult.Split(',')[(int)Robot.OutputFormat.Rbt_Y]);
                                    Robo_Angle = Convert.ToDouble(_RobotResult.Split(',')[(int)Robot.OutputFormat.Rbt_Z]);

                                    /// await Logger.WriteLogasTask(Logger.LogType.Running, GlobalVariable.OperationMode.DryRun.ToString(), "Robo Sequence", " CALIBSTART - Robot Picks up Calibration Completed ", " CALIBSTART - Robot Picks up Calibration Completed ");
                                }
                                else
                                {
                                    SeqGlobalClass.g_RobotResult = "0";
                                    //await Logger.WriteLogasTask(Logger.LogType.Running, GlobalVariable.OperationMode.DryRun.ToString(), "Robo Sequence", " CALIBSTART - Robot Picks up Calibration failed ", " CALIBSTART - Robot Picks up Calibration failed ");
                                }
                                SeqGlobalClass.g_RobotSeqRun = false;
                                ClearResults();
                                #endregion
                                #endregion
                                break;
                            case "S4_2":
                                #region Place side CCD Pos-->Place Safe --> Home Position
                                #region Interlock
                                #endregion
                                #region Action
                                _Robotcmd = $"S4_2,1,0,NA,999.999.999.999,999.999,999.999,999.999,999.999," +
                                    $"{DateTime.Now.ToString("dd/MM/yyyy_HH:mm:ss:ffff")},IN,END";

                                _RobotResult = await ObjectList.Robot.RobotSendandReceiveAsync(_Robotcmd, SeqGlobalClass.g_RobotretryCount);
                                _RobotErrResult = ObjectList.RobotErr.Receive(600001);
                                AssignError(_RobotErrResult);
                                SeqGlobalClass.g_RobotSeqRun = true;

                                if (TCPCommon.ChkTCPError(_RobotResult) && _RobotResult.Split(',')[(int)Robot.OutputFormat.Start_Bit] == "0" &&
                                    _RobotResult.Split(',')[(int)Robot.OutputFormat.End_Bit] == "1" &&
                                    _RobotResult.Split(',')[(int)Robot.OutputFormat.Seq_No] == "S4_2")
                                {
                                    SeqGlobalClass.g_RobotResult = "1";

                                    RoboX_Pos = Convert.ToDouble(_RobotResult.Split(',')[(int)Robot.OutputFormat.Rbt_X]);
                                    RoboY_Pos = Convert.ToDouble(_RobotResult.Split(',')[(int)Robot.OutputFormat.Rbt_Y]);
                                    Robo_Angle = Convert.ToDouble(_RobotResult.Split(',')[(int)Robot.OutputFormat.Rbt_Z]);

                                    /// await Logger.WriteLogasTask(Logger.LogType.Running, GlobalVariable.OperationMode.DryRun.ToString(), "Robo Sequence", " CALIBSTART - Robot Picks up Calibration Completed ", " CALIBSTART - Robot Picks up Calibration Completed ");
                                }
                                else
                                {
                                    SeqGlobalClass.g_RobotResult = "0";
                                    //await Logger.WriteLogasTask(Logger.LogType.Running, GlobalVariable.OperationMode.DryRun.ToString(), "Robo Sequence", " CALIBSTART - Robot Picks up Calibration failed ", " CALIBSTART - Robot Picks up Calibration failed ");
                                }
                                SeqGlobalClass.g_RobotSeqRun = false;
                                ClearResults();
                                #endregion
                                #endregion
                                break;
                            #endregion

                            #endregion

                            #region Dynamic Mode
                            #region XAA - BottomCCD Dynamic Repeatability Protocol (CCD 5)
                            case "D1_1":
                                #region Robot Picks up Calibration Sheet from Conveyor --> BottomCCD Position
                                #region Interlock
                                #endregion
                                #region Action
                                _Robotcmd = $"D1_1,1,0,NA,999.999.999.999,999.999,999.999,999.999,999.999," +
                                    $"{DateTime.Now.ToString("dd/MM/yyyy_HH:mm:ss:ffff")},IN,END";

                                _RobotResult = await ObjectList.Robot.RobotSendandReceiveAsync(_Robotcmd, SeqGlobalClass.g_RobotretryCount);
                                _RobotErrResult = ObjectList.RobotErr.Receive(600001);
                                AssignError(_RobotErrResult);
                                SeqGlobalClass.g_RobotSeqRun = true;

                                if (TCPCommon.ChkTCPError(_RobotResult) && _RobotResult.Split(',')[(int)Robot.OutputFormat.Start_Bit] == "0" &&
                                    _RobotResult.Split(',')[(int)Robot.OutputFormat.End_Bit] == "1" &&
                                    _RobotResult.Split(',')[(int)Robot.OutputFormat.Seq_No] == "D1_1")
                                {
                                    SeqGlobalClass.g_RobotResult = "1";

                                    RoboX_Pos = Convert.ToDouble(_RobotResult.Split(',')[(int)Robot.OutputFormat.Rbt_X]);
                                    RoboY_Pos = Convert.ToDouble(_RobotResult.Split(',')[(int)Robot.OutputFormat.Rbt_Y]);
                                    Robo_Angle = Convert.ToDouble(_RobotResult.Split(',')[(int)Robot.OutputFormat.Rbt_Z]);

                                    /// await Logger.WriteLogasTask(Logger.LogType.Running, GlobalVariable.OperationMode.DryRun.ToString(), "Robo Sequence", " CALIBSTART - Robot Picks up Calibration Completed ", " CALIBSTART - Robot Picks up Calibration Completed ");
                                }
                                else
                                {
                                    SeqGlobalClass.g_RobotResult = "0";
                                    //await Logger.WriteLogasTask(Logger.LogType.Running, GlobalVariable.OperationMode.DryRun.ToString(), "Robo Sequence", " CALIBSTART - Robot Picks up Calibration failed ", " CALIBSTART - Robot Picks up Calibration failed ");
                                }
                                SeqGlobalClass.g_RobotSeqRun = false;
                                ClearResults();
                                #endregion
                                #endregion
                                break;
                            case "D1_2":
                                #region Can be repeated multiple times (Moves 50mm away from Bottom CCD Pos -> Back to BottomCCd Position)
                                #region Interlock
                                #endregion
                                #region Action
                                _Robotcmd = $"D1_2,1,0,NA,999.999.999.999,999.999,999.999,999.999,999.999," +
                                    $"{DateTime.Now.ToString("dd/MM/yyyy_HH:mm:ss:ffff")},IN,END";

                                _RobotResult = await ObjectList.Robot.RobotSendandReceiveAsync(_Robotcmd, SeqGlobalClass.g_RobotretryCount);
                                _RobotErrResult = ObjectList.RobotErr.Receive(600001);
                                AssignError(_RobotErrResult);
                                SeqGlobalClass.g_RobotSeqRun = true;

                                if (TCPCommon.ChkTCPError(_RobotResult) && _RobotResult.Split(',')[(int)Robot.OutputFormat.Start_Bit] == "0" &&
                                    _RobotResult.Split(',')[(int)Robot.OutputFormat.End_Bit] == "1" &&
                                    _RobotResult.Split(',')[(int)Robot.OutputFormat.Seq_No] == "D1_2")
                                {
                                    SeqGlobalClass.g_RobotResult = "1";

                                    RoboX_Pos = Convert.ToDouble(_RobotResult.Split(',')[(int)Robot.OutputFormat.Rbt_X]);
                                    RoboY_Pos = Convert.ToDouble(_RobotResult.Split(',')[(int)Robot.OutputFormat.Rbt_Y]);
                                    Robo_Angle = Convert.ToDouble(_RobotResult.Split(',')[(int)Robot.OutputFormat.Rbt_Z]);

                                    /// await Logger.WriteLogasTask(Logger.LogType.Running, GlobalVariable.OperationMode.DryRun.ToString(), "Robo Sequence", " CALIBSTART - Robot Picks up Calibration Completed ", " CALIBSTART - Robot Picks up Calibration Completed ");
                                }
                                else
                                {
                                    SeqGlobalClass.g_RobotResult = "0";
                                    //await Logger.WriteLogasTask(Logger.LogType.Running, GlobalVariable.OperationMode.DryRun.ToString(), "Robo Sequence", " CALIBSTART - Robot Picks up Calibration failed ", " CALIBSTART - Robot Picks up Calibration failed ");
                                }
                                SeqGlobalClass.g_RobotSeqRun = false;
                                ClearResults();
                                #endregion
                                #endregion
                                break;
                            case "D1_3":
                                #region Robot Places Calibration Sheet on the Conveyor--> Moves to Home Position
                                #region Interlock
                                #endregion
                                #region Action
                                _Robotcmd = $"D1_3,1,0,NA,999.999.999.999,999.999,999.999,999.999,999.999," +
                                    $"{DateTime.Now.ToString("dd/MM/yyyy_HH:mm:ss:ffff")},IN,END";

                                _RobotResult = await ObjectList.Robot.RobotSendandReceiveAsync(_Robotcmd, SeqGlobalClass.g_RobotretryCount);
                                _RobotErrResult = ObjectList.RobotErr.Receive(600001);
                                AssignError(_RobotErrResult);
                                SeqGlobalClass.g_RobotSeqRun = true;

                                if (TCPCommon.ChkTCPError(_RobotResult) && _RobotResult.Split(',')[(int)Robot.OutputFormat.Start_Bit] == "0" &&
                                    _RobotResult.Split(',')[(int)Robot.OutputFormat.End_Bit] == "1" &&
                                    _RobotResult.Split(',')[(int)Robot.OutputFormat.Seq_No] == "D1_3")
                                {
                                    SeqGlobalClass.g_RobotResult = "1";

                                    RoboX_Pos = Convert.ToDouble(_RobotResult.Split(',')[(int)Robot.OutputFormat.Rbt_X]);
                                    RoboY_Pos = Convert.ToDouble(_RobotResult.Split(',')[(int)Robot.OutputFormat.Rbt_Y]);
                                    Robo_Angle = Convert.ToDouble(_RobotResult.Split(',')[(int)Robot.OutputFormat.Rbt_Z]);

                                    /// await Logger.WriteLogasTask(Logger.LogType.Running, GlobalVariable.OperationMode.DryRun.ToString(), "Robo Sequence", " CALIBSTART - Robot Picks up Calibration Completed ", " CALIBSTART - Robot Picks up Calibration Completed ");
                                }
                                else
                                {
                                    SeqGlobalClass.g_RobotResult = "0";
                                    //await Logger.WriteLogasTask(Logger.LogType.Running, GlobalVariable.OperationMode.DryRun.ToString(), "Robo Sequence", " CALIBSTART - Robot Picks up Calibration failed ", " CALIBSTART - Robot Picks up Calibration failed ");
                                }
                                SeqGlobalClass.g_RobotSeqRun = false;
                                ClearResults();
                                #endregion
                                #endregion
                                break;
                            #endregion

                            #region XAA - Pick Side Dynamic Repeatability Protocol (CCD 1 & CCD 2)
                            case "D2_1":
                                #region Robot Home Position-->Pick Safe-->Pick side CCD Position
                                #region Interlock
                                #endregion
                                #region Action
                                _Robotcmd = $"D2_1,1,0,NA,999.999.999.999,999.999,999.999,999.999,999.999," +
                                    $"{DateTime.Now.ToString("dd/MM/yyyy_HH:mm:ss:ffff")},IN,END";

                                _RobotResult = await ObjectList.Robot.RobotSendandReceiveAsync(_Robotcmd, SeqGlobalClass.g_RobotretryCount);
                                _RobotErrResult = ObjectList.RobotErr.Receive(600001);
                                AssignError(_RobotErrResult);
                                SeqGlobalClass.g_RobotSeqRun = true;

                                if (TCPCommon.ChkTCPError(_RobotResult) && _RobotResult.Split(',')[(int)Robot.OutputFormat.Start_Bit] == "0" &&
                                    _RobotResult.Split(',')[(int)Robot.OutputFormat.End_Bit] == "1" &&
                                    _RobotResult.Split(',')[(int)Robot.OutputFormat.Seq_No] == "D2_1")
                                {
                                    SeqGlobalClass.g_RobotResult = "1";

                                    RoboX_Pos = Convert.ToDouble(_RobotResult.Split(',')[(int)Robot.OutputFormat.Rbt_X]);
                                    RoboY_Pos = Convert.ToDouble(_RobotResult.Split(',')[(int)Robot.OutputFormat.Rbt_Y]);
                                    Robo_Angle = Convert.ToDouble(_RobotResult.Split(',')[(int)Robot.OutputFormat.Rbt_Z]);

                                    /// await Logger.WriteLogasTask(Logger.LogType.Running, GlobalVariable.OperationMode.DryRun.ToString(), "Robo Sequence", " CALIBSTART - Robot Picks up Calibration Completed ", " CALIBSTART - Robot Picks up Calibration Completed ");
                                }
                                else
                                {
                                    SeqGlobalClass.g_RobotResult = "0";
                                    //await Logger.WriteLogasTask(Logger.LogType.Running, GlobalVariable.OperationMode.DryRun.ToString(), "Robo Sequence", " CALIBSTART - Robot Picks up Calibration failed ", " CALIBSTART - Robot Picks up Calibration failed ");
                                }
                                SeqGlobalClass.g_RobotSeqRun = false;
                                ClearResults();
                                #endregion
                                #endregion
                                break;
                            case "D2_2":
                                #region Can be repeated multiple times (50mm away from Pick side CCD-->  Pick side CCD position)
                                #region Interlock
                                #endregion
                                #region Action
                                _Robotcmd = $"D2_2,1,0,NA,999.999.999.999,999.999,999.999,999.999,999.999," +
                                    $"{DateTime.Now.ToString("dd/MM/yyyy_HH:mm:ss:ffff")},IN,END";

                                _RobotResult = await ObjectList.Robot.RobotSendandReceiveAsync(_Robotcmd, SeqGlobalClass.g_RobotretryCount);
                                _RobotErrResult = ObjectList.RobotErr.Receive(600001);
                                AssignError(_RobotErrResult);
                                SeqGlobalClass.g_RobotSeqRun = true;

                                if (TCPCommon.ChkTCPError(_RobotResult) && _RobotResult.Split(',')[(int)Robot.OutputFormat.Start_Bit] == "0" &&
                                    _RobotResult.Split(',')[(int)Robot.OutputFormat.End_Bit] == "1" &&
                                    _RobotResult.Split(',')[(int)Robot.OutputFormat.Seq_No] == "D2_2")
                                {
                                    SeqGlobalClass.g_RobotResult = "1";

                                    RoboX_Pos = Convert.ToDouble(_RobotResult.Split(',')[(int)Robot.OutputFormat.Rbt_X]);
                                    RoboY_Pos = Convert.ToDouble(_RobotResult.Split(',')[(int)Robot.OutputFormat.Rbt_Y]);
                                    Robo_Angle = Convert.ToDouble(_RobotResult.Split(',')[(int)Robot.OutputFormat.Rbt_Z]);

                                    /// await Logger.WriteLogasTask(Logger.LogType.Running, GlobalVariable.OperationMode.DryRun.ToString(), "Robo Sequence", " CALIBSTART - Robot Picks up Calibration Completed ", " CALIBSTART - Robot Picks up Calibration Completed ");
                                }
                                else
                                {
                                    SeqGlobalClass.g_RobotResult = "0";
                                    //await Logger.WriteLogasTask(Logger.LogType.Running, GlobalVariable.OperationMode.DryRun.ToString(), "Robo Sequence", " CALIBSTART - Robot Picks up Calibration failed ", " CALIBSTART - Robot Picks up Calibration failed ");
                                }
                                SeqGlobalClass.g_RobotSeqRun = false;
                                ClearResults();
                                #endregion
                                #endregion
                                break;
                            case "D2_3":
                                #region Pick side CCD Pos-->Pick Safe --> Home Position
                                #region Interlock
                                #endregion
                                #region Action
                                _Robotcmd = $"D2_3,1,0,NA,999.999.999.999,999.999,999.999,999.999,999.999," +
                                    $"{DateTime.Now.ToString("dd/MM/yyyy_HH:mm:ss:ffff")},IN,END";

                                _RobotResult = await ObjectList.Robot.RobotSendandReceiveAsync(_Robotcmd, SeqGlobalClass.g_RobotretryCount);
                                _RobotErrResult = ObjectList.RobotErr.Receive(600001);
                                AssignError(_RobotErrResult);
                                SeqGlobalClass.g_RobotSeqRun = true;

                                if (TCPCommon.ChkTCPError(_RobotResult) && _RobotResult.Split(',')[(int)Robot.OutputFormat.Start_Bit] == "0" &&
                                    _RobotResult.Split(',')[(int)Robot.OutputFormat.End_Bit] == "1" &&
                                    _RobotResult.Split(',')[(int)Robot.OutputFormat.Seq_No] == "D2_3")
                                {
                                    SeqGlobalClass.g_RobotResult = "1";

                                    RoboX_Pos = Convert.ToDouble(_RobotResult.Split(',')[(int)Robot.OutputFormat.Rbt_X]);
                                    RoboY_Pos = Convert.ToDouble(_RobotResult.Split(',')[(int)Robot.OutputFormat.Rbt_Y]);
                                    Robo_Angle = Convert.ToDouble(_RobotResult.Split(',')[(int)Robot.OutputFormat.Rbt_Z]);

                                    /// await Logger.WriteLogasTask(Logger.LogType.Running, GlobalVariable.OperationMode.DryRun.ToString(), "Robo Sequence", " CALIBSTART - Robot Picks up Calibration Completed ", " CALIBSTART - Robot Picks up Calibration Completed ");
                                }
                                else
                                {
                                    SeqGlobalClass.g_RobotResult = "0";
                                    //await Logger.WriteLogasTask(Logger.LogType.Running, GlobalVariable.OperationMode.DryRun.ToString(), "Robo Sequence", " CALIBSTART - Robot Picks up Calibration failed ", " CALIBSTART - Robot Picks up Calibration failed ");
                                }
                                SeqGlobalClass.g_RobotSeqRun = false;
                                ClearResults();
                                #endregion
                                #endregion
                                break;
                            #endregion

                            #region XAA - Place Side Dynamic Repeatability Protocol - Conveyor 1 (CCD 3 & CCD 4)
                            case "D3_1":
                                #region Robot Home Position-->Place Safe-->Place side CCD Position
                                #region Interlock
                                #endregion
                                #region Action
                                _Robotcmd = $"D3_1,1,0,NA,999.999.999.999,999.999,999.999,999.999,999.999," +
                                    $"{DateTime.Now.ToString("dd/MM/yyyy_HH:mm:ss:ffff")},IN,END";

                                _RobotResult = await ObjectList.Robot.RobotSendandReceiveAsync(_Robotcmd, SeqGlobalClass.g_RobotretryCount);
                                _RobotErrResult = ObjectList.RobotErr.Receive(600001);
                                AssignError(_RobotErrResult);
                                SeqGlobalClass.g_RobotSeqRun = true;

                                if (TCPCommon.ChkTCPError(_RobotResult) && _RobotResult.Split(',')[(int)Robot.OutputFormat.Start_Bit] == "0" &&
                                    _RobotResult.Split(',')[(int)Robot.OutputFormat.End_Bit] == "1" &&
                                    _RobotResult.Split(',')[(int)Robot.OutputFormat.Seq_No] == "D3_1")
                                {
                                    SeqGlobalClass.g_RobotResult = "1";

                                    RoboX_Pos = Convert.ToDouble(_RobotResult.Split(',')[(int)Robot.OutputFormat.Rbt_X]);
                                    RoboY_Pos = Convert.ToDouble(_RobotResult.Split(',')[(int)Robot.OutputFormat.Rbt_Y]);
                                    Robo_Angle = Convert.ToDouble(_RobotResult.Split(',')[(int)Robot.OutputFormat.Rbt_Z]);

                                    /// await Logger.WriteLogasTask(Logger.LogType.Running, GlobalVariable.OperationMode.DryRun.ToString(), "Robo Sequence", " CALIBSTART - Robot Picks up Calibration Completed ", " CALIBSTART - Robot Picks up Calibration Completed ");
                                }
                                else
                                {
                                    SeqGlobalClass.g_RobotResult = "0";
                                    //await Logger.WriteLogasTask(Logger.LogType.Running, GlobalVariable.OperationMode.DryRun.ToString(), "Robo Sequence", " CALIBSTART - Robot Picks up Calibration failed ", " CALIBSTART - Robot Picks up Calibration failed ");
                                }
                                SeqGlobalClass.g_RobotSeqRun = false;
                                ClearResults();
                                #endregion
                                #endregion
                                break;
                            case "D3_2":
                                #region Can be repeated multiple times (50mm away from Place side CCD-->  Place side CCD position)
                                #region Interlock
                                #endregion
                                #region Action
                                _Robotcmd = $"D3_2,1,0,NA,999.999.999.999,999.999,999.999,999.999,999.999," +
                                    $"{DateTime.Now.ToString("dd/MM/yyyy_HH:mm:ss:ffff")},IN,END";

                                _RobotResult = await ObjectList.Robot.RobotSendandReceiveAsync(_Robotcmd, SeqGlobalClass.g_RobotretryCount);
                                _RobotErrResult = ObjectList.RobotErr.Receive(600001);
                                AssignError(_RobotErrResult);
                                SeqGlobalClass.g_RobotSeqRun = true;

                                if (TCPCommon.ChkTCPError(_RobotResult) && _RobotResult.Split(',')[(int)Robot.OutputFormat.Start_Bit] == "0" &&
                                    _RobotResult.Split(',')[(int)Robot.OutputFormat.End_Bit] == "1" &&
                                    _RobotResult.Split(',')[(int)Robot.OutputFormat.Seq_No] == "D3_2")
                                {
                                    SeqGlobalClass.g_RobotResult = "1";

                                    RoboX_Pos = Convert.ToDouble(_RobotResult.Split(',')[(int)Robot.OutputFormat.Rbt_X]);
                                    RoboY_Pos = Convert.ToDouble(_RobotResult.Split(',')[(int)Robot.OutputFormat.Rbt_Y]);
                                    Robo_Angle = Convert.ToDouble(_RobotResult.Split(',')[(int)Robot.OutputFormat.Rbt_Z]);

                                    /// await Logger.WriteLogasTask(Logger.LogType.Running, GlobalVariable.OperationMode.DryRun.ToString(), "Robo Sequence", " CALIBSTART - Robot Picks up Calibration Completed ", " CALIBSTART - Robot Picks up Calibration Completed ");
                                }
                                else
                                {
                                    SeqGlobalClass.g_RobotResult = "0";
                                    //await Logger.WriteLogasTask(Logger.LogType.Running, GlobalVariable.OperationMode.DryRun.ToString(), "Robo Sequence", " CALIBSTART - Robot Picks up Calibration failed ", " CALIBSTART - Robot Picks up Calibration failed ");
                                }
                                SeqGlobalClass.g_RobotSeqRun = false;
                                ClearResults();
                                #endregion
                                #endregion
                                break;
                            case "D3_3":
                                #region Place side CCD Pos-->Place Safe --> Home Position
                                #region Interlock
                                #endregion
                                #region Action
                                _Robotcmd = $"D3_3,1,0,NA,999.999.999.999,999.999,999.999,999.999,999.999," +
                                    $"{DateTime.Now.ToString("dd/MM/yyyy_HH:mm:ss:ffff")},IN,END";

                                _RobotResult = await ObjectList.Robot.RobotSendandReceiveAsync(_Robotcmd, SeqGlobalClass.g_RobotretryCount);
                                _RobotErrResult = ObjectList.RobotErr.Receive(600001);
                                AssignError(_RobotErrResult);
                                SeqGlobalClass.g_RobotSeqRun = true;

                                if (TCPCommon.ChkTCPError(_RobotResult) && _RobotResult.Split(',')[(int)Robot.OutputFormat.Start_Bit] == "0" &&
                                    _RobotResult.Split(',')[(int)Robot.OutputFormat.End_Bit] == "1" &&
                                    _RobotResult.Split(',')[(int)Robot.OutputFormat.Seq_No] == "D3_3")
                                {
                                    SeqGlobalClass.g_RobotResult = "1";

                                    RoboX_Pos = Convert.ToDouble(_RobotResult.Split(',')[(int)Robot.OutputFormat.Rbt_X]);
                                    RoboY_Pos = Convert.ToDouble(_RobotResult.Split(',')[(int)Robot.OutputFormat.Rbt_Y]);
                                    Robo_Angle = Convert.ToDouble(_RobotResult.Split(',')[(int)Robot.OutputFormat.Rbt_Z]);

                                    /// await Logger.WriteLogasTask(Logger.LogType.Running, GlobalVariable.OperationMode.DryRun.ToString(), "Robo Sequence", " CALIBSTART - Robot Picks up Calibration Completed ", " CALIBSTART - Robot Picks up Calibration Completed ");
                                }
                                else
                                {
                                    SeqGlobalClass.g_RobotResult = "0";
                                    //await Logger.WriteLogasTask(Logger.LogType.Running, GlobalVariable.OperationMode.DryRun.ToString(), "Robo Sequence", " CALIBSTART - Robot Picks up Calibration failed ", " CALIBSTART - Robot Picks up Calibration failed ");
                                }
                                SeqGlobalClass.g_RobotSeqRun = false;
                                ClearResults();
                                #endregion
                                #endregion
                                break;
                            #endregion

                            #region XAA - Place Side Dynamic Repeatability Protocol - Conveyor 2 (CCD 6 & CCD 7)
                            case "D4_1":
                                #region Robot Home Position-->Place Safe-->Place side CCD Position
                                #region Interlock
                                #endregion
                                #region Action
                                _Robotcmd = $"D4_1,1,0,NA,999.999.999.999,999.999,999.999,999.999,999.999," +
                                    $"{DateTime.Now.ToString("dd/MM/yyyy_HH:mm:ss:ffff")},IN,END";

                                _RobotResult = await ObjectList.Robot.RobotSendandReceiveAsync(_Robotcmd, SeqGlobalClass.g_RobotretryCount);
                                _RobotErrResult = ObjectList.RobotErr.Receive(600001);
                                AssignError(_RobotErrResult);
                                SeqGlobalClass.g_RobotSeqRun = true;

                                if (TCPCommon.ChkTCPError(_RobotResult) && _RobotResult.Split(',')[(int)Robot.OutputFormat.Start_Bit] == "0" &&
                                    _RobotResult.Split(',')[(int)Robot.OutputFormat.End_Bit] == "1" &&
                                    _RobotResult.Split(',')[(int)Robot.OutputFormat.Seq_No] == "D4_1")
                                {
                                    SeqGlobalClass.g_RobotResult = "1";

                                    RoboX_Pos = Convert.ToDouble(_RobotResult.Split(',')[(int)Robot.OutputFormat.Rbt_X]);
                                    RoboY_Pos = Convert.ToDouble(_RobotResult.Split(',')[(int)Robot.OutputFormat.Rbt_Y]);
                                    Robo_Angle = Convert.ToDouble(_RobotResult.Split(',')[(int)Robot.OutputFormat.Rbt_Z]);

                                    /// await Logger.WriteLogasTask(Logger.LogType.Running, GlobalVariable.OperationMode.DryRun.ToString(), "Robo Sequence", " CALIBSTART - Robot Picks up Calibration Completed ", " CALIBSTART - Robot Picks up Calibration Completed ");
                                }
                                else
                                {
                                    SeqGlobalClass.g_RobotResult = "0";
                                    //await Logger.WriteLogasTask(Logger.LogType.Running, GlobalVariable.OperationMode.DryRun.ToString(), "Robo Sequence", " CALIBSTART - Robot Picks up Calibration failed ", " CALIBSTART - Robot Picks up Calibration failed ");
                                }
                                SeqGlobalClass.g_RobotSeqRun = false;
                                ClearResults();
                                #endregion
                                #endregion
                                break;
                            case "D4_2":
                                #region Can be repeated multiple times (50mm away from Place side CCD-->  Place side CCD position)
                                #region Interlock
                                #endregion
                                #region Action
                                _Robotcmd = $"D4_2,1,0,NA,999.999.999.999,999.999,999.999,999.999,999.999," +
                                    $"{DateTime.Now.ToString("dd/MM/yyyy_HH:mm:ss:ffff")},IN,END";

                                _RobotResult = await ObjectList.Robot.RobotSendandReceiveAsync(_Robotcmd, SeqGlobalClass.g_RobotretryCount);
                                _RobotErrResult = ObjectList.RobotErr.Receive(600001);
                                AssignError(_RobotErrResult);
                                SeqGlobalClass.g_RobotSeqRun = true;

                                if (TCPCommon.ChkTCPError(_RobotResult) && _RobotResult.Split(',')[(int)Robot.OutputFormat.Start_Bit] == "0" &&
                                    _RobotResult.Split(',')[(int)Robot.OutputFormat.End_Bit] == "1" &&
                                    _RobotResult.Split(',')[(int)Robot.OutputFormat.Seq_No] == "D4_2")
                                {
                                    SeqGlobalClass.g_RobotResult = "1";

                                    RoboX_Pos = Convert.ToDouble(_RobotResult.Split(',')[(int)Robot.OutputFormat.Rbt_X]);
                                    RoboY_Pos = Convert.ToDouble(_RobotResult.Split(',')[(int)Robot.OutputFormat.Rbt_Y]);
                                    Robo_Angle = Convert.ToDouble(_RobotResult.Split(',')[(int)Robot.OutputFormat.Rbt_Z]);

                                    /// await Logger.WriteLogasTask(Logger.LogType.Running, GlobalVariable.OperationMode.DryRun.ToString(), "Robo Sequence", " CALIBSTART - Robot Picks up Calibration Completed ", " CALIBSTART - Robot Picks up Calibration Completed ");
                                }
                                else
                                {
                                    SeqGlobalClass.g_RobotResult = "0";
                                    //await Logger.WriteLogasTask(Logger.LogType.Running, GlobalVariable.OperationMode.DryRun.ToString(), "Robo Sequence", " CALIBSTART - Robot Picks up Calibration failed ", " CALIBSTART - Robot Picks up Calibration failed ");
                                }
                                SeqGlobalClass.g_RobotSeqRun = false;
                                ClearResults();
                                #endregion
                                #endregion
                                break;
                            case "D4_3":
                                #region Place side CCD Pos-->Place Safe --> Home Position
                                #region Interlock
                                #endregion
                                #region Action
                                _Robotcmd = $"D4_3,1,0,NA,999.999.999.999,999.999,999.999,999.999,999.999," +
                                    $"{DateTime.Now.ToString("dd/MM/yyyy_HH:mm:ss:ffff")},IN,END";

                                _RobotResult = await ObjectList.Robot.RobotSendandReceiveAsync(_Robotcmd, SeqGlobalClass.g_RobotretryCount);
                                _RobotErrResult = ObjectList.RobotErr.Receive(600001);
                                AssignError(_RobotErrResult);
                                SeqGlobalClass.g_RobotSeqRun = true;

                                if (TCPCommon.ChkTCPError(_RobotResult) && _RobotResult.Split(',')[(int)Robot.OutputFormat.Start_Bit] == "0" &&
                                    _RobotResult.Split(',')[(int)Robot.OutputFormat.End_Bit] == "1" &&
                                    _RobotResult.Split(',')[(int)Robot.OutputFormat.Seq_No] == "D4_3")
                                {
                                    SeqGlobalClass.g_RobotResult = "1";

                                    RoboX_Pos = Convert.ToDouble(_RobotResult.Split(',')[(int)Robot.OutputFormat.Rbt_X]);
                                    RoboY_Pos = Convert.ToDouble(_RobotResult.Split(',')[(int)Robot.OutputFormat.Rbt_Y]);
                                    Robo_Angle = Convert.ToDouble(_RobotResult.Split(',')[(int)Robot.OutputFormat.Rbt_Z]);

                                    /// await Logger.WriteLogasTask(Logger.LogType.Running, GlobalVariable.OperationMode.DryRun.ToString(), "Robo Sequence", " CALIBSTART - Robot Picks up Calibration Completed ", " CALIBSTART - Robot Picks up Calibration Completed ");
                                }
                                else
                                {
                                    SeqGlobalClass.g_RobotResult = "0";
                                    //await Logger.WriteLogasTask(Logger.LogType.Running, GlobalVariable.OperationMode.DryRun.ToString(), "Robo Sequence", " CALIBSTART - Robot Picks up Calibration failed ", " CALIBSTART - Robot Picks up Calibration failed ");
                                }
                                SeqGlobalClass.g_RobotSeqRun = false;
                                ClearResults();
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
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "RobotSequence", "", ex.Message, ex.ToString());
            }
        }

        public static void ClearResults()
        {
            try
            {
                _Robotcmd = string.Empty;
                _RobotResult = string.Empty;
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "RobotSequence", "", ex.Message, ex.ToString());
            }
        }

        public static void AssignError(string errCmd)
        {
            try
            {
                if (!string.IsNullOrEmpty(errCmd))
                {
                    SeqGlobalClass.g_RobotErrCmd = errCmd;
                }
                else
                {
                    SeqGlobalClass.g_RobotErrCmd = string.Empty;
                }
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "RobotSequence", "", ex.Message, ex.ToString());
            }
        }
    }
}
