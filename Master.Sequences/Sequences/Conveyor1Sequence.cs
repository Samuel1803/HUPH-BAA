using Advantech.Motion;
using ExceptionLib;
using Master.AlarmHandler;
using Master.AutoSequences;
using Master.Configuration;
using Master.SharedUtilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms.VisualStyles;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ProgressBar;

namespace Master.Sequences.Sequences
{
    internal class Conveyor1Sequence
    {
        public static async Task Conveyor1Streamline1(CancellationToken token)
        {
            int errorcnt = 1;
            try
            {
                SeqGlobalClass.Shuttle_Convy_Wrk = true;
                while (GlobalClass.b_gHomingDone && !token.IsCancellationRequested)
                {
                    if (GlobalClass.current_MCStatus == MachineStatus.Running)
                    {
                        if (!SeqGlobalClass.Conv1Strm1retry)
                        {
                            errorcnt = 1;
                        }
                        if (ConfigGlobalClass.DI[(int)EInput.C1_S1_Pall_Ent_Pres_Sen])
                        {
                            switch (SeqGlobalClass.conv1Strm1Step)
                            {
                                case 10:
                                    #region Initially Conveyor-1 Streamline-1 Stopper Cylinder Up condition
                                    #region InterLocks
                                    #endregion
                                    #region Action
                                    await Logger.WriteLogasTask(Logger.LogType.Running, OperationMode.Production.ToString(), "Conv1 Strm1 Sequence", " Conv1 Strm1 Production Sequence Started ", " Conv1 Strm1 Production Sequence Started ");

                                    //Step 1: Initially Conveyor 1 Streamline 1 Pallet Stopper Cylinder Up, If not liftup need to be Lift up
                                    if (!ConfigGlobalClass.DI[(int)EInput.C1_S1_Stp_Cyl_Up])
                                    {
                                        if (!Cylinder_config.Cylinders_List[(int)Cylinders.C1_S1_Stp_Cyl].Cylinder_Extend())//C1_S1_Stp_Cyl_Up
                                        {
                                            return;
                                        }

                                        await Logger.WriteLogasTask(Logger.LogType.Running, "Conv1 Strm1 Sequence", "Case 10", " Conv1 Strm1 Stopper Cyclinder Goes up ", " Conv1 Strm1 Stopper Cyclinder Goes up ");
                                    }
                                    #endregion
                                    #region Goto Next Step
                                    SeqGlobalClass.conv1Strm1Step = 20;
                                    #endregion
                                    #endregion
                                    break;
                                case 20:
                                    #region  Conveyor-1 Streamline-1 Pallet Entry Presence Sensor detects the pallet
                                    #region InterLocks
                                    #endregion
                                    #region Action
                                    if (ConfigGlobalClass.DI[(int)EInput.C1_S1_Pall_Ent_Pres_Sen] &&
                                        GlobalClass.g_bMachineMode == OperationMode.Production)
                                    {
                                        //Time Delay for Sensor
                                        await Task.Delay(SeqGlobalClass.Sensor_DelayTime);
                                        #region Next Step
                                        SeqGlobalClass.conv1Strm1Step = 30;
                                        #endregion
                                    }
                                    else if (GlobalClass.g_bMachineMode == OperationMode.DryRun)
                                    {
                                        await Logger.WriteLogasTask(Logger.LogType.Running, OperationMode.DryRun.ToString(), "Conv1 Strm1 Sequence", " Case 20 - Shuttling Conveyor Sequence Dry Run Started ", "Shuttling Conveyor Sequence Dry Run Started");
                                        //Time Delay for Sensor
                                        await Task.Delay(SeqGlobalClass.Sensor_DelayTime);
                                        #region Next Step
                                        SeqGlobalClass.conv1Strm1Step = 20;
                                        #endregion
                                    }
                                    else
                                    {
                                        #region Sensor Feedback Retry
                                        if (errorcnt <= 3)
                                        {
                                            errorcnt = errorcnt + 1;
                                            SeqGlobalClass.Conv1Strm1retry = true;
                                            SeqGlobalClass.conv1Strm1Step = 10;
                                        }
                                        else
                                        {
                                            errorcnt = 1;
                                            SeqGlobalClass.Conv1Strm1retry = false;
                                        }
                                        #endregion
                                    }
                                    #endregion
                                    #region Goto Next Step
                                    SeqGlobalClass.conv1Strm1Step = 30;
                                    #endregion
                                    #endregion
                                    break;
                                case 30:
                                    #region  Conveyor-1 Streamline-1 Stepper motor begins to rotate
                                    #region InterLocks
                                    #endregion
                                    #region Action
                                    //Step 1 : Conveyor1 Streamline1 Pallet Entry Presence Sensor detects the pallet

                                    //Conveyor1 STreamline1 motor begins to rotate when it receive the sensor feedback
                                    if (SeqGlobalClass.Conv1_Strm1.MoveForward(ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Shuttling_Servo].HomingSpeed,
                                        ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Shuttling_Servo].Acc,
                                        ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Shuttling_Servo].DeAcc))
                                    {
                                         await Logger.WriteLogasTask(Logger.LogType.Running, OperationMode.DryRun.ToString(), "Conv1 Strm1 Sequence", " Case 30 - Conveyor1 Streamline1 Motor Starts ", "Conveyor1 Streamline1 Motor Starts");
                                        #region TimeDelay for Sensor
                                        await Task.Delay(SeqGlobalClass.Sensor_DelayTime);
                                        #endregion
                                        //Conveyor1 Streamline1 Pallet Inplace Sensor detects the pallet 
                                        if (ConfigGlobalClass.DI[(int)EInput.C1_S1_Pall_Inp_Sen] &&
                                            GlobalClass.g_bMachineMode == OperationMode.Production)
                                        {
                                            //Conveyor1 Streamline1 motor stops.
                                            //SeqGlobalClass.Conv1_Strm1.StopJog();
                                            if (SeqGlobalClass.Conv1_Strm1.Stop())
                                            {
                                                await Logger.WriteLogasTask(Logger.LogType.Running, "Conv1 Strm1 Sequence", "Case 30", " Conveyor1 Streamline1 Motor Stops ", " Conveyor1 Streamline1 Motor Stops");
                                                await Task.Delay(SeqGlobalClass.Sensor_DelayTime);

                                                #region Next Step
                                                SeqGlobalClass.conv1Strm1Step = 40;
                                                #endregion
                                            }
                                        }
                                        else if (GlobalClass.g_bMachineMode == OperationMode.DryRun)
                                        {
                                            await Task.Delay(SeqGlobalClass.Conv_DelayTime);
                                            SeqGlobalClass.Conv1_Strm1.Stop();
                                            #region Next Step
                                            SeqGlobalClass.conv1Strm1Step = 40;
                                            #endregion
                                        }
                                    }


                                    #endregion
                                    #region Goto Next Step
                                    // SeqGlobalClass.conv1Strm1Step = 40;
                                    #endregion
                                    #endregion
                                    break;
                                case 40:
                                    #region Conveyor-1 Streamline-1 Pallet Lift Cylinder Up  & Conveyor-1 Streamline-1 Pallet Gripping Cylinder clamp the Pallet
                                    #region InterLocks
                                    #endregion
                                    #region Action
                                    //Pallet Lift Cyclinder up
                                    if (!Cylinder_config.Cylinders_List[(int)Cylinders.C1_S1_Pall_Lift_Cyl].Cylinder_Extend())//C1_S1_Pall_Lift_Cyl_Up
                                    {
                                        return;
                                    }
                                    await Logger.WriteLogasTask(Logger.LogType.Running, "Conv1 Strm1 Sequence", "Case 40", " Conv1 Strm1 Pallet Lift Cylinder up ", " Conv1 Strm1 Pallet Lift Cyclinder up ");

                                    //Pallet Grip Cylinder Clamp
                                    if (!Cylinder_config.Cylinders_List[(int)Cylinders.C1_S1_Pall_Grip_Cyl].Cylinder_Extend())//C1_S1_Pall_Grip_Cyl_Clamp
                                    {
                                        return;
                                    }
                                    await Logger.WriteLogasTask(Logger.LogType.Running, "Conv1 Strm1 Sequence", "Case 40", " Conv1 Strm1 Pallet Grip Cyclinder Clamp ", " Conv1 Strm1 Pallet Grip Cyclinder Clamp ");
                                    #endregion
                                    #region Goto Next Step
                                    SeqGlobalClass.conv1Strm1Step = 50;
                                    #endregion
                                    #endregion
                                    break;
                                case 50:
                                    #region The Conveyor-1 Streamline-1 Guide cylinder clamp the HSG at one side &  Streamline-1 Compact lock clamping cylinder clamp the HSG at operator loading side
                                    #region InterLocks
                                    #endregion
                                    #region Action
                                    //Conveyor-1 Streamline-1 Guide cylinder clamp the HSG at one side
                                    if (!Cylinder_config.Cylinders_List[(int)Cylinders.C1_S1_Pall_Gde_Cyl].Cylinder_Extend())//C1_S1_Pall_Gde_Cyl_Wrk
                                    {
                                        return;
                                    }
                                    await Logger.WriteLogasTask(Logger.LogType.Running, "Conv1 Strm1 Sequence", "Case 50", " Conv1 Strm1 Pallet Guide Cylinder Clamp ", " Conv1 Strm1 Pallet Guide Cylinder Clamp ");

                                    //Streamline-1 Compact lock clamping cylinder clamp the HSG at operator loading side
                                    if (!Cylinder_config.Cylinders_List[(int)Cylinders.C1_S1_Lck_Cmt_Sld_Cyl].Cylinder_Extend())//C1_S1_Lck_Cmt_Sld_Cyl_Clamp
                                    {
                                        return;
                                    }
                                    await Logger.WriteLogasTask(Logger.LogType.Running, "Conv1 Strm1 Sequence", " Case 50", " Conv1 Strm1 Locking compact Cyclinder Clamp ", " Conv1 Strm1 Locking compact Cyclinder Clamp ");

                                    #endregion
                                    #region Goto Next Step
                                    SeqGlobalClass.conv1Strm1Step = 60;
                                    #endregion
                                    #endregion
                                    break;
                                case 60:
                                    #region Light Mask X Axis Cylinder( Pneumatic Slide Table Cylinder) Forward(work) to center conveyor from initial position
                                    #region InterLocks
                                    #endregion
                                    #region Action
                                    if (!Cylinder_config.Cylinders_List[(int)Cylinders.C1_S1_Pne_Sld_Tbl_Cyl].Cylinder_Extend())//C1_S1_Pne_Sld_Tbl_Cyl_Wrk
                                    {
                                        return;
                                    }
                                    await Logger.WriteLogasTask(Logger.LogType.Running, "Conv1 Strm1 Sequence", "Case 60", " Conveyor1 StreamLine1 Pnuematic Slide Table Cyclinder Work ", " Conveyor1 StreamLine1 Pnuematic Slide Table Cyclinder Work ");

                                    #endregion
                                    #region Goto Next Step
                                    SeqGlobalClass.conv1Strm1Step = 70;
                                    #endregion
                                    #endregion
                                    break;
                                case 70:
                                    #region Light Mask Z Axis Cylinder(Light Precision Slide Table Cylinder) (work) down & lightmask is on in center conveyor
                                    #region InterLocks
                                    #endregion
                                    #region Action
                                    if (!Cylinder_config.Cylinders_List[(int)Cylinders.C1_S1_Lgt_Prc_Sld_Tbl_Cyl].Cylinder_Extend())//C1_S1_Lgt_Prc_Sld_Tbl_Cyl_Wrk
                                    {
                                        return;
                                    }
                                    await Logger.WriteLogasTask(Logger.LogType.Running, "Conv1 Strm1 Sequence", "Case 70", " Conveyor1 StreamLine1 Light Precision Slide Table Cyclinder Work ", " Conveyor1 StreamLine1 Light Precision Slide Table Cyclinder Work ");

                                    #endregion
                                    #region Goto Next Step
                                    SeqGlobalClass.conv1Strm1Step = 80;
                                    #endregion
                                    #endregion
                                    break;
                                case 80:
                                    #region Software provide the commend to CCD 3&4 to check the presence of HSG on the conveyor with lightmask(For orientation and Presence)
                                    #region InterLocks
                                    #endregion
                                    #region Action
                                    if (GlobalClass.g_bMachineMode == OperationMode.Production
                                        && !SeqGlobalClass.Conv1_Strm1_InspectionDone
                                        && SeqGlobalClass.Conv2_Strm1_InspectionDone)
                                    {
                                        //Command for Vision with LightMask T41(with master plate of gantry tool to trigger)

                                        await Vision.VisionSequence("T41");

                                        #region Vision Results

                                        if (!string.IsNullOrEmpty(SeqGlobalClass.g_VisionResult))
                                        {
                                            if (SeqGlobalClass.g_VisionResult == "1")
                                            {

                                                //await GlobalVariable.Sequence("Working Conveyor", "Step 400", "CCD 3 & 4 Inspection with LightMask");
                                                SeqGlobalClass.g_VisionResult = string.Empty;
                                                //Pass the result to PDCA result in GlobalVariable.g_VisionObservation***
                                                SeqGlobalClass.Conv1_Strm1_InspectionDone = true;
                                                SeqGlobalClass.Conv2_Strm1_InspectionDone = false;
                                                #region Next Step
                                                SeqGlobalClass.conv1Strm1Step = 90;
                                                #endregion
                                            }
                                            else
                                            {
                                                SeqGlobalClass.Conv1_Strm1_InspectionDone = false;
                                                SeqGlobalClass.Conv2_Strm1_InspectionDone = true;
                                                //Tossing Sequence
                                                await TossingSequence.TossingSeq("T41&T43");
                                                SeqGlobalClass.conv1Strm1Step = 10;
                                            }
                                        }
                                        #endregion
                                    }
                                    else          //DryRun
                                    {
                                        SeqGlobalClass.conv1Strm1Step = 90;
                                    }
                                    #endregion
                                    #region Goto Next Step
                                    SeqGlobalClass.conv1Strm1Step = 90;
                                    #endregion
                                    #endregion
                                    break;
                                case 90:
                                    #region After completion of the inspection Light Mask Z Axis Cylinder Backward & Light Mask X Axis Cylinder Backward to initial position 
                                    #region InterLocks
                                    #endregion
                                    #region Action
                                    if (!Cylinder_config.Cylinders_List[(int)Cylinders.C1_S1_Pne_Sld_Tbl_Cyl].Cylinder_Retract())//C1_S1_Pne_Sld_Tbl_Cyl_Home
                                    {
                                        return;
                                    }
                                    await Logger.WriteLogasTask(Logger.LogType.Running, "Conv1 Strm1 Sequence", "Case 90", " Conveyor1 StreamLine1 Pnuematic Slide Table Cyclinder Home ", " Conveyor1 StreamLine1 Pnuematic Slide Table Cyclinder Home ");

                                    if (!Cylinder_config.Cylinders_List[(int)Cylinders.C1_S1_Lgt_Prc_Sld_Tbl_Cyl].Cylinder_Retract())//C1_S1_Lgt_Prc_Sld_Tbl_Cyl_Home
                                    {
                                        return;
                                    }

                                    await Logger.WriteLogasTask(Logger.LogType.Running, "Conv1 Strm1 Sequence", "Case 90", " Conveyor1 StreamLine1 Light Precision Slide Table Cyclinder Home ", " Conveyor1 StreamLine1 Light Precision Slide Table Cyclinder Home ");

                                    #endregion
                                    #region Goto Next Step
                                    SeqGlobalClass.conv1Strm1Step = 100;
                                    #endregion
                                    #endregion
                                    break;
                                case 100:
                                    #region Software provide the command for CCD 3 & 4 check the presence of HSG on the conveyor without lightmask (For orientation and Presence) .
                                    #region InterLocks
                                    #endregion
                                    #region Action

                                    if (GlobalClass.g_bMachineMode == OperationMode.Production)
                                    {
                                        //Command for Vision without LightMask 
                                        await Vision.VisionSequence("T43");    //Trigger

                                        #region Vision Results

                                        if (!string.IsNullOrEmpty(SeqGlobalClass.g_VisionResult))
                                        {
                                            if (SeqGlobalClass.g_VisionResult == "1")
                                            {
                                                await Logger.WriteLogasTask(Logger.LogType.Running, "Conv1 Strm1 Sequence", "Case 100", " CCD 3 & 4 Inspection without LightMask ", " CCD 3 & 4 Inspection without LightMask ");

                                                SeqGlobalClass.g_VisionResult = string.Empty;
                                                //Pass the result to PDCA result in GlobalVariable.g_VisionObservation
                                                if (SeqGlobalClass.IsSFCPassed)
                                                {
                                                    #region Next Step
                                                    SeqGlobalClass.conv1Strm1Step = 110;
                                                    #endregion
                                                }
                                                //If CCD 3 & 4 inspection NOK, Product moves to tossing (refer tossing sequence)
                                                else
                                                {
                                                    //Tossing Sequence
                                                    await TossingSequence.TossingSeq("T41&T43");
                                                    await Logger.WriteLogasTask(Logger.LogType.Running, "Conv1 Strm1 Sequence", "Case 100", "CCD 3 & 4 Inspection without LightMask failed and moved to Tossing Sequence T41&T43", "CCD 3 & 4 Inspection without LightMask failed and moved to Tossing Sequence T41&T43");
                                                    await Task.Delay(SeqGlobalClass.TCPIP_DelayTime);
                                                }
                                            }
                                            else
                                            {
                                                break;
                                            }
                                        }
                                        #endregion
                                    }
                                    else               //DryRun
                                    {
                                        SeqGlobalClass.IsSFCPassed = true;
                                        SeqGlobalClass.conv1Strm1Step = 110;
                                    }
                                    #endregion
                                    #region Goto Next Step
                                    SeqGlobalClass.conv1Strm1Step = 110;
                                    #endregion
                                    #endregion
                                    break;
                                case 110:
                                    #region If inspection is OK, Software provide commend to robo for P4,5 position and Robo move on work p4,5 position after moves down to p5 position 
                                    #region InterLocks
                                    #endregion
                                    #region Action
                                    //Robo moves to P4, P5 Position
                                    await RobotSequence.RoboSequence("SEQ_5.1");

                                    #region Robot Results

                                    if (!string.IsNullOrEmpty(GlobalClass.g_RobotErrCmd))
                                    {
                                        AlarmHelper.TriggerAlarmAsync(ECode.Robot_Receive_TimeOut_Error, true, 1);
                                        break;
                                    }
                                    if (!string.IsNullOrEmpty(GlobalClass.g_RobotResult))
                                    {
                                        if (GlobalClass.g_RobotResult == "1")
                                        {
                                            await Logger.WriteLogasTask(Logger.LogType.Running, "Conv1 Strm1 Sequence", "Case 110", " Robot Goes to P5 Position ", " Robot Goes to P5 Position ");
                                            if (GlobalClass.g_RobotSeqCmd.ToUpper() == "SEQ_5.1")
                                            {
                                                GlobalClass.g_RobotResult = string.Empty;
                                                GlobalClass.g_RobotSeqCmd = string.Empty;

                                                #region Next Case
                                                SeqGlobalClass.conv1Strm1Step = 800;
                                                #endregion
                                            }
                                        }
                                        else
                                        {
                                            AlarmHelper.TriggerAlarmAsync(ECode.Robot_Receive_TimeOut_Error, true, 1);
                                            break;
                                        }
                                    }
                                    #endregion
                                    #endregion
                                    #region Goto Next Step
                                    SeqGlobalClass.conv1Strm1Step = 120;
                                    #endregion
                                    #endregion
                                    break;
                                case 120:
                                    #region Software provide command for CCD 3&4 to check robo end effector co-ordinate.
                                    #region InterLocks
                                    #endregion
                                    #region Action
                                    //Pass the above obtained Positions & trigger the CCD 3 & 4 from GETPOSE Robot command
                                    if (GlobalClass.g_bMachineMode == OperationMode.Production)
                                    {
                                        await Vision.VisionSequence("T44");

                                        #region Vision Results

                                        if (!string.IsNullOrEmpty(GlobalClass.g_VisionResult))
                                        {
                                            if (GlobalClass.g_VisionResult == "1")
                                            {
                                                //await GlobalVariable.LogSequence("Working Conveyor", "Step 800",
                                                //    "CCD 3 & 4 to check Robo-end effector CoOrdinate");

                                                GlobalClass.g_VisionResult = string.Empty;

                                                //if (_PrevStep == 900)
                                                //{
                                                //    IsClosedLoopOkay = Vision.IsClosedLoopOkay;
                                                //}
                                                #region Next Step
                                                SeqGlobalClass.conv1Strm1Step = 130;
                                                #endregion
                                            }
                                            else
                                            {
                                                // GlobalVariable.AlarmTrigger(DIDO.ECode.Vision_Receive_TimeOut_Error, true, 1);
                                               // AlarmHelper.TriggerAlarmAsync(ECode.re, true, 1);
                                                break;
                                            }
                                        }
                                        #endregion
                                    }
                                    else
                                    {
                                        //DryRun
                                        //IsClosedLoopOkay = false;
                                        SeqGlobalClass.conv1Strm1Step = 130;
                                    }
                                    #endregion
                                    #region Goto Next Step
                                    SeqGlobalClass.conv1Strm1Step = 20;
                                    #endregion
                                    #endregion
                                    break;
                                case 130:
                                    #region Based on camera instruction, Robo take exact position then move down & assemble the XTH onto HSG
                                    #region InterLocks
                                    #endregion
                                    #region Action
                                    //Robo moves to HSG Position    
                                    await RobotSequence.RoboSequence("SEQ_6.1");

                                    #region Robot Results

                                    if (!string.IsNullOrEmpty(GlobalClass.g_RobotErrCmd))
                                    {
                                        //GlobalVariable.AlarmTrigger(DIDO.ECode.Robot_ReceiveCmd_Error, true, 1);
                                        break;
                                    }
                                    if (!string.IsNullOrEmpty(GlobalClass.g_RobotResult))
                                    {
                                        if (GlobalClass.g_RobotResult == "1")
                                        {
                                            // await GlobalVariable.LogSequence("Working Conveyor", "Step 700", "Robot Goes to P5 Position");

                                            if (GlobalClass.g_RobotSeqCmd.ToUpper() == "SEQ_5")
                                            {
                                                GlobalClass.g_RobotResult = string.Empty;
                                                GlobalClass.g_RobotSeqCmd = string.Empty;

                                                #region Next Case
                                                SeqGlobalClass.conv1Strm1Step = 800;
                                                #endregion
                                            }
                                        }
                                        else
                                        {
                                            //GlobalVariable.AlarmTrigger(DIDO.ECode.Robot_Receive_TimeOut_Error, true, 1);
                                            break;
                                        }
                                    }
                                    #endregion
                                    #region Goto Next Step
                                    SeqGlobalClass.conv1Strm1Step = 140;
                                    #endregion
                                    #endregion
                                    #endregion
                                    break;
                                //case 140:
                                //    #region Robo press the XTH on the HSG upto 1 to 1.5sec and load cell value is taken 
                                //    #region InterLocks
                                //    #endregion
                                //    #region Action
                                //    #endregion
                                //    #region Goto Next Step
                                //    SeqGlobalClass.conv1Strm1Step = 150;
                                //    #endregion
                                //    #endregion
                                //    break;
                                case 150:
                                    #region Robo moves up & go to home position / waiting for next next command
                                    #region InterLocks
                                    #endregion
                                    #region Action
                                    //Robo moves to Home Position    
                                    await RobotSequence.RoboSequence("SEQ_7");

                                    #region Robot Results

                                    if (!string.IsNullOrEmpty(GlobalClass.g_RobotErrCmd))
                                    {
                                        //GlobalVariable.AlarmTrigger(DIDO.ECode.Robot_ReceiveCmd_Error, true, 1);
                                        break;
                                    }
                                    if (!string.IsNullOrEmpty(GlobalClass.g_RobotResult))
                                    {
                                        if (GlobalClass.g_RobotResult == "1")
                                        {
                                            // await GlobalVariable.LogSequence("Working Conveyor", "Step 700", "Robot Goes to P5 Position");

                                            if (GlobalClass.g_RobotSeqCmd.ToUpper() == "SEQ_7")
                                            {
                                                GlobalClass.g_RobotResult = string.Empty;
                                                GlobalClass.g_RobotSeqCmd = string.Empty;

                                                #region Next Case
                                                SeqGlobalClass.conv1Strm1Step = 800;
                                                #endregion
                                            }
                                        }
                                        else
                                        {
                                            //GlobalVariable.AlarmTrigger(DIDO.ECode.Robot_Receive_TimeOut_Error, true, 1);
                                            break;
                                        }
                                    }
                                    #endregion
                                    #endregion
                                    #region Goto Next Step
                                    SeqGlobalClass.conv1Strm1Step = 160;
                                    #endregion
                                    #endregion
                                    break;
                                case 160:
                                    #region The Conveyor-1 Streamline - 1 Guide cylinder unclamp the HSG & Streamline - 1 Compact lock clamping cylinder unclamp the HSG
                                    #region InterLocks
                                    #endregion
                                    #region Action
                                    //Conveyor-1 Streamline-1 Guide cylinder Unclamp the HSG at one side
                                    if (!Cylinder_config.Cylinders_List[(int)Cylinders.C1_S1_Pall_Gde_Cyl].Cylinder_Retract())//C1_S1_Pall_Gde_Cyl_Home
                                    {
                                        return;
                                    }
                                    await Logger.WriteLogasTask(Logger.LogType.Running, "Conv1 Strm1 Sequence", "Case 160", " Conv1 Strm1 Pallet Guide Cylinder Unclamp ", " Conv1 Strm1 Pallet Guide Cylinder Unclamp ");

                                    //Streamline-1 Compact lock clamping cylinder Unclamp the HSG at operator loading side
                                    if (!Cylinder_config.Cylinders_List[(int)Cylinders.C1_S1_Lck_Cmt_Sld_Cyl].Cylinder_Retract())//C1_S1_Lck_Cmt_Sld_Cyl_Unclamp
                                    {
                                        return;
                                    }
                                    await Logger.WriteLogasTask(Logger.LogType.Running, "Conv1 Strm1 Sequence", "Case 160", " Conv1 Strm1 Locking compact Cyclinder Unclamp ", " Conv1 Strm1 Locking compact Cyclinder Unclamp ");

                                    #endregion
                                    #region Goto Next Step
                                    SeqGlobalClass.conv1Strm1Step = 170;
                                    #endregion
                                    #endregion
                                    break;
                                case 170:
                                    #region Conveyor-1 Streamline-1 Pallet Lifting Cylinder goes down & Conveyor-1 Streamline-1 Pallet Gripping Cylinder Unclamp
                                    #region InterLocks
                                    #endregion
                                    #region Action
                                    //Pallet Lift Cyclinder up
                                    if (!Cylinder_config.Cylinders_List[(int)Cylinders.C1_S1_Pall_Lift_Cyl].Cylinder_Retract())//C1_S1_Pall_Lift_Cyl_Down
                                    {
                                        return;
                                    }
                                    await Logger.WriteLogasTask(Logger.LogType.Running, "Conv1 Strm1 Sequence", "Case 170", " Conv1 Strm1 Pallet Lift Cylinder Down ", " Conv1 Strm1 Pallet Lift Cyclinder Down ");

                                    //Pallet Grip Cylinder Clamp
                                    if (!Cylinder_config.Cylinders_List[(int)Cylinders.C1_S1_Pall_Grip_Cyl].Cylinder_Retract())//C1_S1_Pall_Grip_Cyl_Unclamp
                                    {
                                        return;
                                    }
                                    await Logger.WriteLogasTask(Logger.LogType.Running, "Conv1 Strm1 Sequence", "Case 170", " Conv1 Strm1 Pallet Grip Cyclinder Unclamp ", " Conv1 Strm1 Pallet Grip Cyclinder Unclamp ");
                                    #endregion
                                    #region Goto Next Step
                                    SeqGlobalClass.conv1Strm1Step = 180;
                                    #endregion
                                    #endregion
                                    break;
                                case 180:
                                    #region Conveyor-1 Streamline-1 Pallet Inplace Sensor detects the pallet
                                    //Conveyor-1 Streamline-1 Stopper Cylinder goes down
                                    //Conveyor-1 Streamline-1 Stepper motor begins to rotate
                                    #region InterLocks
                                    #endregion
                                    #region Action
                                    if (ConfigGlobalClass.DI[(int)EInput.C1_S1_Pall_Inp_Sen])
                                    {
                                        //Conveyor-1 Streamline-1 Stopper Cylinder goes down
                                        if (!Cylinder_config.Cylinders_List[(int)Cylinders.C1_S1_Stp_Cyl].Cylinder_Retract())//C1_S1_Stp_Cyl_Down
                                        {
                                            return;
                                        }
                                        await Logger.WriteLogasTask(Logger.LogType.Running, "Conv1 Strm1 Sequence", "Case 180", " Conv1 Strm1 Stopper Cyclinder Goes Down ", " Conv1 Strm1 Stopper Cyclinder Goes Down ");
                                        //Conveyor-1 Streamline-1 Stepper motor begins to rotate

                                        SeqGlobalClass.Conv1_Strm1.MoveForward(GlobalClass.g_lstAxisConfig[(int)EAxis.Conv1_Strm1].Speed,
                                             GlobalClass.g_lstAxisConfig[(int)EAxis.Conv1_Strm1].Acc,
                                            GlobalClass.g_lstAxisConfig[(int)EAxis.Conv1_Strm1].DeAcc);

                                        // await Logger.WriteLogasTask(Logger.LogType.Running, GlobalVariable.OperationMode.DryRun.ToString(), "Conv1 Strm1 Sequence", " Case 30 - Conveyor1 Streamline1 Motor Starts ", "Conveyor1 Streamline1 Motor Starts");
                                    }
                                    #endregion
                                    #region Goto Next Step
                                    SeqGlobalClass.conv1Strm1Step = 190;
                                    #endregion
                                    #endregion
                                    break;
                                case 190:
                                    #region Conveyor-1 Streamline-2 Pallet Inplace sensor, Feedback is taken
                                    //Conveyor 1 Streamline 1 Stepper motor stops.
                                    //Conveyor 1 Streamline 1 Stopper cylinder lift up
                                    #region InterLocks
                                    #endregion
                                    #region Action
                                    if (ConfigGlobalClass.DI[(int)EInput.C1_S2_Pall_Inp_Sen])
                                    {
                                        //Conveyor 1 Streamline 1 Stepper motor stops.
                                        if (SeqGlobalClass.Conv1_Strm1.Stop())
                                        {
                                            await Logger.WriteLogasTask(Logger.LogType.Running, "Conv1 Strm1 Sequence", "Case 190", " Conveyor1 Streamline1 Motor Stops ", " Conveyor1 Streamline1 Motor Stops");
                                            await Task.Delay(SeqGlobalClass.Sensor_DelayTime);

                                            #region Next Step
                                            SeqGlobalClass.conv1Strm1Step = 30;
                                            #endregion
                                        }
                                        //Conveyor 1 Streamline 1 Stopper cylinder lift up

                                        if (!Cylinder_config.Cylinders_List[(int)Cylinders.C1_S1_Stp_Cyl].Cylinder_Extend())//C1_S1_Stp_Cyl_Up
                                        {
                                            return;
                                        }
                                        await Logger.WriteLogasTask(Logger.LogType.Running, "Conv1 Strm1 Sequence", "Case 190", "  - Conv1 Strm1 Stopper Cyclinder Goes up ", " Conv1 Strm1 Stopper Cyclinder Goes up ");
                                    }
                                    #endregion
                                    #region Goto Next Step
                                    SeqGlobalClass.conv1Strm1Step = 200;
                                    #endregion
                                    #endregion
                                    break;
                                case 200:
                                    #region Cycle Time Calculation
                                    #region InterLocks
                                    #endregion
                                    #region Action
                                    SeqGlobalClass.Conv1_Strm1_Wrk = false;
                                    SeqGlobalClass.Conv1_Strm2_Wrk = true;
                                    SeqGlobalClass.conv1Strm1Step = 0;


                                    //SeqGlobalClass.Conv1Strm1.Stop();

                                    // TimeSpan ts = SeqGlobalClass.Conv1Strm1CycleTime.Elapsed;
                                    // SeqGlobalClass.Conv1Strm1CycleTime = Math.Round(ts.TotalSeconds, 2);
                                    #endregion
                                    #region Goto Next Step
                                    #endregion
                                    #endregion
                                    break;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {

            }
        }

        public static async Task Conveyor1Streamline2(CancellationToken token)
        {
            int errorcnt = 1;
            try
            {
                while (GlobalClass.b_gHomingDone && !token.IsCancellationRequested)
                {
                    if (GlobalClass.current_MCStatus == MachineStatus.Running)
                    {
                        if (!SeqGlobalClass.Conv1Strm2retry)
                        {
                            errorcnt = 1;
                        }
                        if (ConfigGlobalClass.DI[(int)EInput.C1_S2_Pall_Ent_Pres_Sen] && !SeqGlobalClass.Conv1_Strm2_SC_Rej_Done && !SeqGlobalClass.Conv1_Strm2_Inp_Rej_Done)
                        {
                            switch (SeqGlobalClass.conv1Strm2Step)
                            {
                                case 10:
                                    #region Initially Conveyor-1 Streamline-2 Stopper Cylinder Up condition
                                    //Initially Conveyor-1 Streamline-2 Stopper Cylinder Up condition
                                    SeqGlobalClass.Conv1Strm2Cycle_time.Restart();
                                    #region InterLocks
                                    #endregion
                                    #region Action
                                    await Logger.WriteLogasTask(Logger.LogType.Running, OperationMode.Production.ToString(), "Conv1 Strm2 Sequence", "Case 10 - Conv1 Strm2 Production Sequence Started ", " Conv1 Strm2 Production Sequence Started ");
                                    //Step 1: Initially Conveyor 1 Streamline 1 Pallet Stopper Cylinder Up, If not liftup need to be Lift up
                                    if (!ConfigGlobalClass.DI[(int)EInput.C1_S2_Pall_Stp_Cyl_Up])
                                    {
                                        if (!Cylinder_config.Cylinders_List[(int)Cylinders.C1_S2_Pall_Stp_Cyl].Cylinder_Extend())//C1_S2_Pall_Stp_Cyl_Up
                                        {
                                            return;
                                        }
                                        await Logger.WriteLogasTask(Logger.LogType.Running, OperationMode.DryRun.ToString(), "Conv1 Strm2 Sequence", " Case 10 - Conv1 Strm2 Stopper Cyclinder Goes up ", " Conv1 Strm2 Stopper Cyclinder Goes up ");
                                    }
                                    #endregion
                                    #region Goto Next Step
                                    SeqGlobalClass.conv1Strm2Step = 20;
                                    #endregion
                                    #endregion
                                    break;
                                case 20:
                                    #region Conveyor-1 Streamline-2 Pallet Entry Presence Sensor detects the pallet
                                    #region InterLocks
                                    #endregion
                                    #region Action
                                    if (ConfigGlobalClass.DI[(int)EInput.C1_S2_Pall_Ent_Pres_Sen] && GlobalClass.g_bMachineMode == OperationMode.Production)
                                    {
                                        //Time Delay for Sensor
                                        await Task.Delay(SeqGlobalClass.Sensor_DelayTime);
                                        #region Next Step
                                        SeqGlobalClass.conv1Strm2Step = 30;
                                        #endregion
                                    }
                                    else if (GlobalClass.g_bMachineMode == OperationMode.DryRun)
                                    {
                                        await Logger.WriteLogasTask(Logger.LogType.Running, OperationMode.DryRun.ToString(), "Conv1 Strm2 Sequence", " Case 20 - Conv1 Strm2 Dry Run Started ", "Conv1 Strm2 Sequence Dry Run Started");
                                        //Time Delay for Sensor
                                        await Task.Delay(SeqGlobalClass.Sensor_DelayTime);
                                        #region Next Step
                                        SeqGlobalClass.conv1Strm2Step = 20;
                                        #endregion
                                    }
                                    #endregion
                                    #region Goto Next Step
                                    SeqGlobalClass.conv1Strm2Step = 30;
                                    #endregion
                                    #endregion
                                    break;
                                case 30:
                                    #region Conveyor-1 Streamline-1 Stepper motor begins to rotate
                                    #region InterLocks
                                    #endregion
                                    #region Action
                                    //Step 1 : Conveyor1 Streamline1 Pallet Entry Presence Sensor detects the pallet
                                    if (ConfigGlobalClass.DI[(int)EInput.C1_S2_Pall_Ent_Pres_Sen])
                                    {
                                        if (SeqGlobalClass.Conv1_Strm2.MoveForward(ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Conv1_Strm2].HomingSpeed,
                                            ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Shuttling_Servo].Acc,
                                            ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Shuttling_Servo].DeAcc))
                                        //Conveyor1 STreamline1 motor begins to rotate when it receive the sensor feedback
                                        {
                                            await Logger.WriteLogasTask(Logger.LogType.Running, OperationMode.DryRun.ToString(), "Conv1 Strm2 Sequence", " Case 30 - Conveyor1 Streamline2 Motor Starts ", "Conveyor1 Streamline2 Motor Starts");
                                            #region TimeDelay for Sensor
                                            await Task.Delay(SeqGlobalClass.Sensor_DelayTime);
                                            #endregion
                                            //Conveyor1 Streamline1 Pallet Inplace Sensor detects the pallet 
                                            if (ConfigGlobalClass.DI[(int)EInput.C1_S2_Pall_Inp_Sen] && GlobalClass.g_bMachineMode == OperationMode.Production)
                                            {
                                                //Conveyor1 Streamline1 motor stops.
                                                SeqGlobalClass.Conv1_Strm2.Stop();
                                                if (SeqGlobalClass.Conv1_Strm2.Stop())
                                                {
                                                    await Logger.WriteLogasTask(Logger.LogType.Running, OperationMode.DryRun.ToString(), "Conv1 Strm2 Sequence", " Case 30 - Conveyor1 Streamline2 Motor Stops ", " Conveyor1 Streamline2 Motor Stops");
                                                    await Task.Delay(SeqGlobalClass.Sensor_DelayTime);
                                                    #region Next Step
                                                    SeqGlobalClass.conv1Strm2Step = 40;
                                                    #endregion
                                                }
                                            }
                                            else if (GlobalClass.g_bMachineMode == OperationMode.DryRun)
                                            {
                                                await Task.Delay(SeqGlobalClass.Conv_DelayTime);
                                                #region Next Step
                                                SeqGlobalClass.conv1Strm2Step = 40;
                                                #endregion
                                            }
                                        }
                                    }

                                    #endregion
                                    #region Goto Next Step
                                    SeqGlobalClass.conv1Strm2Step = 40;
                                    #endregion
                                    #endregion
                                    break;
                                case 40:
                                    #region Conveyor 1 Streamline 2 Pallet Lift Cylinder Up& Gripping cylinder clamp the pallet
                                    #region InterLocks
                                    #endregion
                                    #region Action
                                    //Pallet Lift Cyclinder up
                                    if (!Cylinder_config.Cylinders_List[(int)Cylinders.C1_S2_Pall_Lift_Cyl].Cylinder_Extend())//C1_S2_Pall_Lift_Cyl_Up
                                    {
                                        return;
                                    }
                                    await Logger.WriteLogasTask(Logger.LogType.Running, OperationMode.DryRun.ToString(), "Conv1 Strm2 Sequence", " Case 40 - Conv1 Strm2 Pallet Lift Cylinder up ", " Conv1 Strm2 Pallet Lift Cyclinder up ");

                                    //Pallet Grip Cylinder Clamp
                                    if (!Cylinder_config.Cylinders_List[(int)Cylinders.C1_S2_Pall_Grip_Cyl].Cylinder_Extend())//C1_S2_Pall_Grip_Cyl_Clamp
                                    {
                                        return;
                                    }
                                    await Logger.WriteLogasTask(Logger.LogType.Running, OperationMode.DryRun.ToString(), "Conv1 Strm2 Sequence", " Case 40 - Conv1 Strm2 Pallet Grip Cyclinder Clamp ", " Conv1 Strm2 Pallet Grip Cyclinder Clamp ");
                                    #endregion
                                    #region Goto Next Step
                                    SeqGlobalClass.conv1Strm2Step = 50;
                                    #endregion
                                    #endregion
                                    break;
                                case 50:
                                    #region After lifting the pallet the lifter cylinder will be locked using lifter lock cylinder
                                    #region InterLocks
                                    #endregion
                                    #region Action
                                    //Lift Lock Cyclinder work
                                    if (!Cylinder_config.Cylinders_List[(int)Cylinders.C1_S2_Lift_Lock_Cyl].Cylinder_Extend())//C1_S2_Lift_Lock_Cyl_Wrk
                                    {
                                        return;
                                    }
                                    await Logger.WriteLogasTask(Logger.LogType.Running, OperationMode.DryRun.ToString(), "Conv1 Strm2 Sequence", " Case 50 - Conv1 Strm2 Lift lock Cylinder work ", " Conv1 Strm2 Pallet Lift Lock Cyclinder work ");

                                    #endregion
                                    #region Goto Next Step
                                    SeqGlobalClass.conv1Strm2Step = 60;
                                    #endregion
                                    #endregion
                                    break;
                                case 60:
                                    #region Conveyor 1 Streamline 2 Guide cylinder clamps the HSG at one side and Compact lock cylinder clamps HSG at operator side
                                    #region InterLocks
                                    #endregion
                                    #region Action
                                    //Conveyor-1 Streamline-2 Guide cylinder clamp the HSG at one side
                                    if (!Cylinder_config.Cylinders_List[(int)Cylinders.C1_S2_Pall_Gde_Cyl].Cylinder_Extend())//C1_S2_Pall_Gde_Cyl_Wrk
                                    {
                                        return;
                                    }
                                    await Logger.WriteLogasTask(Logger.LogType.Running, OperationMode.DryRun.ToString(), "Conv1 Strm2 Sequence", " Case 60 - Conv1 Strm2 Pallet Guide Cylinder Clamp ", " Conv1 Strm2 Pallet Guide Cylinder Clamp ");

                                    //Streamline-2 Compact lock clamping cylinder clamp the HSG at operator loading side
                                    if (!Cylinder_config.Cylinders_List[(int)Cylinders.C1_S2_Lck_Cmt_Sld_Cyl].Cylinder_Extend())//C1_S2_Lck_Cmt_Sld_Cyl_Clamp
                                    {
                                        return;
                                    }
                                    await Logger.WriteLogasTask(Logger.LogType.Running, OperationMode.DryRun.ToString(), "Conv1 Strm2 Sequence", " Case 60 - Conv1 Strm2 Locking compact Cyclinder Clamp ", " Conv1 Strm2 Locking compact Cyclinder Clamp ");

                                    #endregion
                                    #region Goto Next Step
                                    SeqGlobalClass.conv1Strm2Step = 70;
                                    #endregion
                                    #endregion
                                    break;
                                case 70:
                                    #region Pressing Module Z-axis Servo1 moves down & press the HSG in 2 to 2.5 sec.
                                    #region InterLocks
                                    #endregion
                                    #region Action
                                    if (SeqGlobalClass.Pressing_Z1axis_Servo.Move_Abs(SeqGlobalClass.Receipe_Pressing_Z1[1],
                                            GlobalClass.g_lstAxisConfig[(int)EAxis.Pressing_Z1axis_Servo].Speed,
                                            GlobalClass.g_lstAxisConfig[(int)EAxis.Pressing_Z1axis_Servo].Acc,
                                            GlobalClass.g_lstAxisConfig[(int)EAxis.Pressing_Z1axis_Servo].DeAcc, 5000))
                                    {
                                        #region Next Step
                                        await Task.Delay(SeqGlobalClass.Pressing_DelayTime);
                                        SeqGlobalClass.conv1Strm2Step = 80;
                                        #endregion
                                    }
                                    await Logger.WriteLogasTask(Logger.LogType.Running, OperationMode.Production.ToString(), "Conv1 Strm2 Sequence", " Case 70 - Pressing_Z1_Axis_Servo Moves to Work Poition ", " Pressing_Z1_Axis_Servo Moves to Work Poition ");

                                    #endregion
                                    #region Goto Next Step
                                    SeqGlobalClass.conv1Strm2Step = 80;
                                    #endregion
                                    #endregion
                                    break;
                                case 80:
                                    #region Pressing Module Z-axis moves up
                                    #region InterLocks
                                    #endregion
                                    #region Action
                                    if (SeqGlobalClass.Pressing_Z1axis_Servo.Move_Abs(SeqGlobalClass.Receipe_Pressing_Z1[0],
                                           GlobalClass.g_lstAxisConfig[(int)EAxis.Pressing_Z1axis_Servo].Speed,
                                           GlobalClass.g_lstAxisConfig[(int)EAxis.Pressing_Z1axis_Servo].Acc,
                                           GlobalClass.g_lstAxisConfig[(int)EAxis.Pressing_Z1axis_Servo].DeAcc, 5000))
                                    {
                                        #region Next Step

                                        SeqGlobalClass.conv1Strm2Step = 90;
                                        #endregion
                                    }
                                    await Logger.WriteLogasTask(Logger.LogType.Running, OperationMode.Production.ToString(), "Conv1 Strm2 Sequence", " Case 80 - Pressing Module Z1-axis moves up ", " Pressing Module Z1-axis moves up ");

                                    #endregion
                                    #region Goto Next Step
                                    SeqGlobalClass.conv1Strm2Step = 90;
                                    #endregion
                                    #endregion
                                    break;
                                case 90:
                                    #region The Conveyor-1 Streamline - 2 Guide cylinder unclamp the HSG & Streamline - 2 Compact lock clamping cylinder unclamp the HSG
                                    #region InterLocks
                                    #endregion
                                    #region Action
                                    //Conveyor-1 Streamline-2 Guide cylinder Unclamp the HSG at one side
                                    if (!Cylinder_config.Cylinders_List[(int)Cylinders.C1_S2_Pall_Gde_Cyl].Cylinder_Retract())//C1_S2_Pall_Gde_Cyl_Home
                                    {
                                        return;
                                    }
                                    await Logger.WriteLogasTask(Logger.LogType.Running, OperationMode.DryRun.ToString(), "Conv1 Strm2 Sequence", " Case 90 - Conv1 Strm2 Pallet Guide Cylinder Unclamp ", " Conv1 Strm2 Pallet Guide Cylinder Unclamp ");

                                    //Streamline-2 Compact lock clamping cylinder Unclamp the HSG at operator loading side
                                    if (!Cylinder_config.Cylinders_List[(int)Cylinders.C1_S2_Lck_Cmt_Sld_Cyl].Cylinder_Retract())//C1_S2_Lck_Cmt_Sld_Cyl_Clamp
                                    {
                                        return;
                                    }
                                    await Logger.WriteLogasTask(Logger.LogType.Running, OperationMode.DryRun.ToString(), "Conv1 Strm2 Sequence", " Case 90 - Conv1 Strm2 Locking compact Cyclinder Unclamp ", " Conv1 Strm2 Locking compact Cyclinder Unclamp ");

                                    #endregion
                                    #region Goto Next Step
                                    SeqGlobalClass.conv1Strm2Step = 100;
                                    #endregion
                                    #endregion
                                    break;
                                case 100:
                                    #region  lifter cylinder will be unlocked by the lifter lock cylinder
                                    #region InterLocks
                                    #endregion
                                    #region Action
                                    //Lift Lock Cyclinder Home
                                    if (!Cylinder_config.Cylinders_List[(int)Cylinders.C1_S2_Lift_Lock_Cyl].Cylinder_Retract())//C1_S2_Lift_Lock_Cyl_Home
                                    {
                                        return;
                                    }
                                    await Logger.WriteLogasTask(Logger.LogType.Running, OperationMode.DryRun.ToString(), "Conv1 Strm2 Sequence", " Case 100 - Conv1 Strm2 Lift lock Cylinder Home ", " Conv1 Strm2 Pallet Lift Lock Cyclinder Home ");

                                    #endregion
                                    #region Goto Next Step
                                    SeqGlobalClass.conv1Strm2Step = 110;
                                    #endregion
                                    #endregion
                                    break;
                                case 110:
                                    #region Conveyor 1 Streamline 2 Pallet Lift Cylinder down& Gripping cylinder unclamp the pallet
                                    #region InterLocks
                                    #endregion
                                    #region Action
                                    //Pallet Lift Cyclinder Down
                                    if (!Cylinder_config.Cylinders_List[(int)Cylinders.C1_S2_Pall_Lift_Cyl].Cylinder_Retract())//C1_S2_Pall_Lift_Cyl_Down
                                    {
                                        return;
                                    }
                                    await Logger.WriteLogasTask(Logger.LogType.Running, OperationMode.DryRun.ToString(), "Conv1 Strm2 Sequence", " Case 110 - Conv1 Strm2 Pallet Lift Cylinder Down ", " Conv1 Strm2 Pallet Lift Cyclinder Down ");

                                    //Pallet Grip Cylinder UnClamp
                                    if (!Cylinder_config.Cylinders_List[(int)Cylinders.C1_S2_Pall_Grip_Cyl].Cylinder_Retract())//C1_S2_Pall_Grip_Cyl_Unclamp
                                    {
                                        return;
                                    }
                                    await Logger.WriteLogasTask(Logger.LogType.Running, OperationMode.DryRun.ToString(), "Conv1 Strm2 Sequence", " Case 110 - Conv1 Strm2 Pallet Grip Cyclinder UnClamp ", " Conv1 Strm2 Pallet Grip Cyclinder Unclamp ");
                                    #endregion
                                    #region Goto Next Step
                                    SeqGlobalClass.conv1Strm2Step = 120;
                                    #endregion
                                    #endregion
                                    break;
                                case 120:
                                    #region Conveyor-1 Streamline-2 Pallet Inplace Sensor detects the pallet
                                    //Conveyor-1 Streamline-2 Stopper Cylinder goes down
                                    //Conveyor-1 Streamline-2 Stepper motor begins to rotate
                                    #region InterLocks
                                    #endregion
                                    #region Action
                                    if (ConfigGlobalClass.DI[(int)EInput.C1_S2_Pall_Inp_Sen])
                                    {
                                        //Conveyor-1 Streamline-1 Stopper Cylinder goes down
                                        if (!Cylinder_config.Cylinders_List[(int)Cylinders.C1_S2_Pall_Stp_Cyl].Cylinder_Retract())//C1_S2_Pall_Stp_Cyl_Down
                                        {
                                            return;
                                        }
                                        await Logger.WriteLogasTask(Logger.LogType.Running, OperationMode.DryRun.ToString(), "Conv1 Strm2 Sequence", " Case 120 - Conv1 Strm2 Stopper Cyclinder Goes Down ", " Conv1 Strm2 Stopper Cyclinder Goes Down ");
                                        //Conveyor-1 Streamline-2 Stepper motor begins to rotate
                                        SeqGlobalClass.Conv1_Strm2.MoveForward(ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Conv1_Strm2].HomingSpeed,
                                            ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Conv1_Strm2].Acc,
                                            ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Conv1_Strm2].DeAcc);
                                        await Logger.WriteLogasTask(Logger.LogType.Running, OperationMode.DryRun.ToString(), "Conv1 Strm2 Sequence", " Case 120 - Conveyor1 Streamline2 Motor Starts ", "Conveyor1 Streamline2 Motor Starts");
                                    }
                                    #endregion
                                    #region Goto Next Step
                                    SeqGlobalClass.conv1Strm2Step = 130;
                                    #endregion
                                    #endregion
                                    break;
                                case 130:
                                    #region Conveyor-1 Streamline-3 Pallet Inplace sensor, Feedback is taken
                                    //Conveyor 1 Streamline 2 Stepper motor stops.
                                    //Conveyor 1 Streamline 2 Stopper cylinder lift up
                                    #region InterLocks
                                    #endregion
                                    #region Action
                                    if (ConfigGlobalClass.DI[(int)EInput.C1_S3_Pall_Inp_Sen])
                                    {
                                        //Conveyor 1 Streamline 2 Stepper motor stops.
                                        SeqGlobalClass.Conv1_Strm2.Stop();
                                        if (SeqGlobalClass.Conv1_Strm2.Stop())
                                        {
                                            await Logger.WriteLogasTask(Logger.LogType.Running, OperationMode.DryRun.ToString(), "Conv1 Strm2 Sequence", " Case 130 - Conveyor1 Streamline2 Motor Stops ", " Conveyor1 Streamline2 Motor Stops");
                                            await Task.Delay(SeqGlobalClass.Sensor_DelayTime);

                                            //#region Next Step
                                            //conv1Strm2Step = 30;
                                            //#endregion
                                        }
                                        //Conveyor 1 Streamline 2 Stopper cylinder lift up

                                        if (!Cylinder_config.Cylinders_List[(int)Cylinders.C1_S2_Pall_Stp_Cyl].Cylinder_Extend())//C1_S2_Pall_Stp_Cyl_Up
                                        {
                                            return;
                                        }
                                        await Logger.WriteLogasTask(Logger.LogType.Running, OperationMode.DryRun.ToString(), "Conv1 Strm2 Sequence", " Case 130 - Conv1 Strm2 Stopper Cyclinder Goes up ", " Conv1 Strm2 Stopper Cyclinder Goes up ");
                                    }
                                    #endregion
                                    #region Goto Next Step
                                    SeqGlobalClass.conv1Strm2Step = 140;
                                    #endregion
                                    #endregion
                                    break;
                                case 140:
                                    #region Cycle Time Calculation
                                    #region InterLocks
                                    #endregion
                                    #region Action
                                    SeqGlobalClass.Conv1_Strm2_Wrk = true;
                                    SeqGlobalClass.Conv1_Strm2_Wrk = false;
                                    //SeqGlobalClass.Conv1_Strm3_Wrk = true;
                                    SeqGlobalClass.conv1Strm2Step = 100;

                                    SeqGlobalClass.Conv1_Strm1.Stop();

                                    //TimeSpan ts = SeqGlobalClass.Conv1Strm1CycleTime.Elapsed;
                                    // GlobalVariable.Conv1Strm2CycleTime = Math.Round(ts.TotalSeconds, 2);
                                    // GlobalVariable.Conv1Strm2CycleTime += GlobalVariable.Conv1Strm1CycleTime;
                                    #endregion
                                    #region Goto Next Step
                                    #endregion
                                    #endregion
                                    break;
                            }
                        }
                    }
                }

            }
            catch (Exception ex)
            {

            }
        }

        public static async Task Conveyor1Streamline3(CancellationToken token)
        {
            try
            {
                int errorcnt = 1;
                // GlobalVariable.Shutl_ConvWrk = true;
                while (GlobalClass.b_gHomingDone && !token.IsCancellationRequested)
                {
                    if (GlobalClass.current_MCStatus == MachineStatus.Running)
                    {
                        if (!SeqGlobalClass.Conv1Strm3retry)
                        {
                            errorcnt = 1;
                        }
                        if (ConfigGlobalClass.DI[(int)EInput.C1_S3_Pall_Ent_Pres_Sen] && !SeqGlobalClass.Conv1_Strm3_SC_Rej_Done && !SeqGlobalClass.Conv1_Strm3_Inp_Rej_Done)
                        {
                            switch (SeqGlobalClass.conv1Strm3Step)
                            {
                                case 10:
                                    #region Initially Conveyor-1 Streamline-3 Stopper Cylinder Up condition
                                    SeqGlobalClass.Conv1Strm3Cycle_time.Restart();
                                    #region InterLocks
                                    #endregion
                                    #region Action
                                    //await Logger.WriteLogasTask(Logger.LogType.Running, OperationMode.Production.ToString(), "Conv1 Strm3 Sequence", " Conv1 Strm3 Production Sequence Started ", " Conv1 Strm3 Production Sequence Started ");
                                    //Step 1: Initially Conveyor 1 Streamline 1 Pallet Stopper Cylinder Up, If not liftup need to be Lift up
                                    if (!ConfigGlobalClass.DI[(int)EInput.C1_S3_Pall_Stp_Cyl_Up])
                                    {
                                        if (!Cylinder_config.Cylinders_List[(int)Cylinders.C1_S3_Stp_Cyl].Cylinder_Extend())//C1_S3_Pall_Stp_Cyl_Up
                                        {
                                            return;
                                        }
                                        await Logger.WriteLogasTask(Logger.LogType.Running, OperationMode.DryRun.ToString(), "Conv1 Strm3 Sequence", " Case 10 - Conv1 Strm3 Stopper Cyclinder Goes up ", " Conv1 Strm3 Stopper Cyclinder Goes up ");
                                    }
                                    #endregion
                                    #region Goto Next Step
                                    SeqGlobalClass.conv1Strm3Step = 20;
                                    #endregion
                                    #endregion
                                    break;
                                case 20:
                                    #region Conveyor-1 Streamline-3 Pallet Entry Presence Sensor detects the pallet
                                    #region InterLocks
                                    #endregion
                                    #region Action
                                    if (ConfigGlobalClass.DI[(int)EInput.C1_S3_Pall_Ent_Pres_Sen] && GlobalClass.g_bMachineMode == OperationMode.Production)
                                    {
                                        //Time Delay for Sensor
                                        await Task.Delay(SeqGlobalClass.Sensor_DelayTime);
                                        #region Next Step
                                        SeqGlobalClass.conv1Strm3Step = 30;
                                        #endregion
                                    }
                                    else if (GlobalClass.g_bMachineMode == OperationMode.DryRun)
                                    {
                                        await Logger.WriteLogasTask(Logger.LogType.Running, OperationMode.DryRun.ToString(), "Conv1 Strm3 Sequence", " Case 20 - Conv1 Strm3 Dry Run Started ", "Conv1 Strm3 Sequence Dry Run Started");
                                        //Time Delay for Sensor
                                        await Task.Delay(SeqGlobalClass.Sensor_DelayTime);
                                        #region Next Step
                                        SeqGlobalClass.conv1Strm3Step = 20;
                                        #endregion
                                    }
                                    #endregion
                                    #region Goto Next Step
                                    SeqGlobalClass.conv1Strm3Step = 30;
                                    #endregion
                                    #endregion
                                    break;
                                case 30:
                                    #region Conveyor-1 Streamline-3 Stepper motor begins to rotate
                                    #region InterLocks
                                    #endregion
                                    #region Action
                                    //Step 1 : Conveyor1 Streamline3 Pallet Entry Presence Sensor detects the pallet
                                    if (ConfigGlobalClass.DI[(int)EInput.C1_S3_Pall_Ent_Pres_Sen])
                                    {
                                        //Conveyor1 STreamline1 motor begins to rotate when it receive the sensor feedback
                                        if (SeqGlobalClass.Conv1_Strm2.MoveForward(ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Shuttling_Servo].HomingSpeed,
                                            ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Shuttling_Servo].Acc,
                                            ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Shuttling_Servo].DeAcc))
                                        {
                                            await Logger.WriteLogasTask(Logger.LogType.Running, OperationMode.DryRun.ToString(), "Conv1 Strm3 Sequence", " Case 30 - Conveyor1 Streamline3 Motor Starts ", "Conveyor1 Streamline3 Motor Starts");
                                            #region TimeDelay for Sensor
                                            await Task.Delay(SeqGlobalClass.Sensor_DelayTime);
                                            #endregion
                                            //Conveyor1 Streamline3 Pallet Inplace Sensor detects the pallet 
                                            if (ConfigGlobalClass.DI[(int)EInput.C1_S3_Pall_Inp_Sen] && GlobalClass.g_bMachineMode == OperationMode.Production)
                                            {
                                                //Conveyor1 Streamline3 motor stops.
                                                SeqGlobalClass.Conv1_Strm3.Stop();
                                                if (SeqGlobalClass.Conv1_Strm3.Stop())
                                                {
                                                    await Logger.WriteLogasTask(Logger.LogType.Running, OperationMode.DryRun.ToString(), "Conv1 Strm3 Sequence", " Case 30 - Conveyor1 Streamline3 Motor Stops ", " Conveyor1 Streamline3 Motor Stops");
                                                    await Task.Delay(SeqGlobalClass.Sensor_DelayTime);

                                                    #region Next Step
                                                    SeqGlobalClass.conv1Strm3Step = 30;
                                                    #endregion
                                                }
                                            }
                                            else if (GlobalClass.g_bMachineMode == OperationMode.DryRun)
                                            {
                                                await Task.Delay(SeqGlobalClass.Conv_DelayTime);

                                                #region Next Step
                                                SeqGlobalClass.conv1Strm3Step = 40;
                                                #endregion
                                            }
                                        }
                                    }

                                    #endregion
                                    #region Goto Next Step
                                    SeqGlobalClass.conv1Strm3Step = 40;
                                    #endregion
                                    #endregion
                                    break;
                                case 40:
                                    #region Conveyor - 1 streamline - 3 Pallet Lift Cylinder Up &Conveyor - 1 streamline - 3 Pallet Gripping Cylinder Clamp the pallet
                                    #region InterLocks
                                    #endregion
                                    #region Action
                                    //Pallet Lift Cyclinder up
                                    if (!Cylinder_config.Cylinders_List[(int)Cylinders.C1_S3_Pall_Lift_Cyl].Cylinder_Extend())//C1_S3_Pall_Lift_Cyl_Up
                                    {
                                        return;
                                    }
                                    await Logger.WriteLogasTask(Logger.LogType.Running, OperationMode.DryRun.ToString(), "Conv1 Strm3 Sequence", " Case 40 - Conv1 Strm3 Pallet Lift Cylinder up ", " Conv1 Strm3 Pallet Lift Cyclinder up ");

                                    //Pallet Grip Cylinder Clamp
                                    if (!Cylinder_config.Cylinders_List[(int)Cylinders.C1_S3_Pall_Grip_Cyl].Cylinder_Extend())//C1_S3_Pall_Grip_Cyl_Clamp
                                    {
                                        return;
                                    }
                                    await Logger.WriteLogasTask(Logger.LogType.Running, OperationMode.DryRun.ToString(), "Conv1 Strm3 Sequence", " Case 40 - Conv1 Strm3 Pallet Grip Cyclinder Clamp ", " Conv1 Strm3 Pallet Grip Cyclinder Clamp ");
                                    #endregion
                                    #region Goto Next Step
                                    SeqGlobalClass.conv1Strm3Step = 50;
                                    #endregion
                                    #endregion
                                    break;
                                case 50:
                                    #region Conveyor 1 Streamline 3 Guide cylinder clamps the HSG at one side and Compact lock cylinder clamps HSG at operator side
                                    #region InterLocks
                                    #endregion
                                    #region Action
                                    //Conveyor-1 Streamline-3 Guide cylinder clamp the HSG at one side
                                    if (!Cylinder_config.Cylinders_List[(int)Cylinders.C1_S3_Pall_Gde_Cyl].Cylinder_Extend())//C1_S3_Pall_Gde_Cyl_Wrk
                                    {
                                        return;
                                    }
                                    await Logger.WriteLogasTask(Logger.LogType.Running, OperationMode.DryRun.ToString(), "Conv1 Strm3 Sequence", " Case 50 - Conv1 Strm3 Pallet Guide Cylinder Clamp ", " Conv1 Strm3 Pallet Guide Cylinder Clamp ");

                                    //Streamline-3 Compact lock clamping cylinder clamp the HSG at operator loading side
                                    if (!Cylinder_config.Cylinders_List[(int)Cylinders.C1_S3_Lck_Cmt_Sld_Cyl].Cylinder_Extend())//C1_S3_Pall_Gde_Cyl_Wrk
                                    {
                                        return;
                                    }
                                    await Logger.WriteLogasTask(Logger.LogType.Running, OperationMode.DryRun.ToString(), "Conv1 Strm3 Sequence", " Case 50 - Conv1 Strm3 Locking compact Cyclinder Clamp ", " Conv1 Strm3 Locking compact Cyclinder Clamp ");

                                    #endregion
                                    #region Goto Next Step
                                    SeqGlobalClass.conv1Strm3Step = 60;
                                    #endregion
                                    #endregion
                                    break;
                                case 60:
                                    #region CCD 6 moves to HSG position with the help of Gantry system(X&Y Axis servo)
                                    #region InterLocks
                                    #endregion
                                    #region Action
                                    #region CCD 6 moves to HSG position  & check HSG 8 point of gaps
                                    //Final inspection CCD 8 check HSG 8 point of gaps(4 edges and mid gaps)(detecting the gap value after the film is applied),
                                    #region Moves to HSG Position
                                    SeqGlobalClass.XTH_Inspection_Xaxis_Servo.Move_Abs(
                                    10,
                                    GlobalClass.g_lstAxisConfig[(int)EAxis.XTH_Inspection_Xaxis_Servo].Speed,
                                    GlobalClass.g_lstAxisConfig[(int)EAxis.XTH_Inspection_Xaxis_Servo].Acc,
                                    GlobalClass.g_lstAxisConfig[(int)EAxis.XTH_Inspection_Xaxis_Servo].DeAcc,
                                    5000);
                                    #endregion
                                    int index = 1;
                                    bool moved = false;

                                    foreach (var pos in SeqGlobalClass.Receipe_XTH_Final_Inspection)
                                    {
                                        if (index == 4 || index == 5 || index == 8)
                                        {
                                            moved = SeqGlobalClass.XTH_Inspection_Yaxis_Servo.Move_Abs(
                                                    pos,
                                                    GlobalClass.g_lstAxisConfig[(int)EAxis.XTH_Inspection_Yaxis_Servo].Speed,
                                                    GlobalClass.g_lstAxisConfig[(int)EAxis.XTH_Inspection_Yaxis_Servo].Acc,
                                                    GlobalClass.g_lstAxisConfig[(int)EAxis.XTH_Inspection_Yaxis_Servo].DeAcc,
                                                    5000);
                                        }
                                        else
                                        {
                                            moved = SeqGlobalClass.XTH_Inspection_Xaxis_Servo.Move_Abs(
                                                    pos,
                                                    GlobalClass.g_lstAxisConfig[(int)EAxis.XTH_Inspection_Xaxis_Servo].Speed,
                                                    GlobalClass.g_lstAxisConfig[(int)EAxis.XTH_Inspection_Xaxis_Servo].Acc,
                                                    GlobalClass.g_lstAxisConfig[(int)EAxis.XTH_Inspection_Xaxis_Servo].DeAcc,
                                                    5000);
                                        }
                                        if (moved)
                                        {
                                            await Vision.VisionSequence("T83");
                                            //CCD Inspection
                                            #region Vision Results

                                            if (!string.IsNullOrEmpty(SeqGlobalClass.g_VisionResult))
                                            {
                                                if (SeqGlobalClass.g_VisionResult == "1")
                                                {
                                                    //await GlobalVariable.Sequence("Working Conveyor", "Step 400", "CCD 3 & 4 Inspection with LightMask");
                                                    SeqGlobalClass.g_VisionResult = string.Empty;
                                                    //Pass the result to PDCA result in GlobalVariable.g_VisionObservation***
                                                    SeqGlobalClass.Final_Inspection_VisionResult[index] = GlobalClass.g_VisionObservation[index];

                                                    #region Next Step
                                                    SeqGlobalClass.conv1Strm1Step = 90;
                                                    #endregion
                                                }
                                                else
                                                {
                                                    //Tossing Sequence
                                                    //await TossingSequence.TossingSeq("T41&T43");
                                                    SeqGlobalClass.conv1Strm1Step = 70;
                                                }
                                            }
                                            #endregion
                                        }
                                        else
                                        {
                                            //Alarm Handling for CCD Inspection
                                        }
                                        index++;
                                    }
                                    #endregion
                                    #region Next Step
                                    SeqGlobalClass.conv1Strm3Step = 60;

                                    #endregion
                                    #endregion
                                    #endregion
                                    break;
                                case 80:
                                    #region CCD data uploaded to the customer PDCA terminal through the host computer for judgment
                                    #region InterLocks
                                    #endregion
                                    #region Action
                                    #endregion
                                    #region Goto Next Step
                                    SeqGlobalClass.conv1Strm3Step = 90;
                                    #endregion
                                    #endregion
                                    break;
                                case 90:
                                    #region CCD6 with gantry system moves to home position, All the data Send to PDCA to check according to the AE Limits, if its pass PDCA send the command has ok success.
                                    #region InterLocks
                                    #endregion
                                    #region Action
                                    if (!SeqGlobalClass.XTH_Inspection_Yaxis_Servo.Homing(HomeDir.NegDir))
                                    {
                                        if (SeqGlobalClass.XTH_Inspection_Yaxis_Servo.Set_Home_Vel(
                                        GlobalClass.g_lstAxisConfig[(int)EAxis.XTH_Inspection_Yaxis_Servo].Speed,
                                        GlobalClass.g_lstAxisConfig[(int)EAxis.XTH_Inspection_Yaxis_Servo].Acc,
                                        GlobalClass.g_lstAxisConfig[(int)EAxis.XTH_Inspection_Yaxis_Servo].DeAcc))
                                        {
                                            if (!SeqGlobalClass.XTH_Inspection_Yaxis_Servo.Homing(HomeDir.NegDir))
                                            {
                                                //Alarm
                                                break;
                                            }
                                            await Logger.WriteLogasTask(Logger.LogType.Running, OperationMode.DryRun.ToString(), "Conv1 Strm3 Sequence", " Case 90 - XTH Inspection Y-Axis Gantry Servo Home Position Reached ", "XTH Inspection Y-Axis Gantry Servo Home Position Reached");

                                        }
                                    }

                                    if (!SeqGlobalClass.XTH_Inspection_Xaxis_Servo.Homing(HomeDir.NegDir))
                                    {
                                        if (SeqGlobalClass.XTH_Inspection_Xaxis_Servo.Set_Home_Vel(
                                        GlobalClass.g_lstAxisConfig[(int)EAxis.XTH_Inspection_Xaxis_Servo].Speed,
                                        GlobalClass.g_lstAxisConfig[(int)EAxis.XTH_Inspection_Xaxis_Servo].Acc,
                                        GlobalClass.g_lstAxisConfig[(int)EAxis.XTH_Inspection_Xaxis_Servo].DeAcc))
                                        {
                                            if (!SeqGlobalClass.XTH_Inspection_Xaxis_Servo.Homing(HomeDir.NegDir))
                                            {
                                                //Alarm
                                                break;
                                            }
                                            await Logger.WriteLogasTask(Logger.LogType.Running, OperationMode.DryRun.ToString(), "Conv1 Strm3 Sequence", " Case 90 - XTH Inspection X-Axis Gantry Servo Home Position Reached ", "XTH Inspection X-Axis Gantry Servo Home Position Reached");

                                        }
                                    }
                                    #endregion
                                    #region Goto Next Step
                                    SeqGlobalClass.conv1Strm3Step = 100;
                                    #endregion
                                    #endregion
                                    break;
                                case 100:
                                    #region The Conveyor-1 Streamline - 3 Guide cylinder unclamp the HSG & Streamline - 3 Compact lock clamping cylinder unclamp the HSG
                                    #region InterLocks
                                    #endregion
                                    #region Action
                                    //Conveyor-1 Streamline-3 Guide cylinder Unclamp the HSG at one side
                                    if (!Cylinder_config.Cylinders_List[(int)Cylinders.C1_S3_Pall_Gde_Cyl].Cylinder_Retract())//C1_S3_Pall_Gde_Cyl_Home
                                    {
                                        return;
                                    }
                                    await Logger.WriteLogasTask(Logger.LogType.Running, OperationMode.DryRun.ToString(), "Conv1 Strm3 Sequence", " Case 100 - Conv1 Strm3 Pallet Guide Cylinder Unclamp ", " Conv1 Strm3 Pallet Guide Cylinder Unclamp ");

                                    //Streamline-3 Compact lock clamping cylinder Unclamp the HSG at operator loading side
                                    if (!Cylinder_config.Cylinders_List[(int)Cylinders.C1_S3_Lck_Cmt_Sld_Cyl].Cylinder_Retract())//C1_S3_Lck_Cmt_Sld_Cyl_Clamp
                                    {
                                        return;
                                    }
                                    await Logger.WriteLogasTask(Logger.LogType.Running, OperationMode.DryRun.ToString(), "Conv1 Strm3 Sequence", " Case 100 - Conv1 Strm3 Locking compact Cyclinder Unclamp ", " Conv1 Strm3 Locking compact Cyclinder Unclamp ");

                                    #endregion
                                    #region Goto Next Step
                                    SeqGlobalClass.conv1Strm3Step = 120;
                                    #endregion
                                    #endregion
                                    break;
                                case 120:
                                    #region Conveyor 1 Streamline 3 Pallet Lift Cylinder down& Gripping cylinder unclamp the pallet
                                    #region InterLocks
                                    #endregion
                                    #region Action
                                    //Pallet Lift Cyclinder Down
                                    if (!Cylinder_config.Cylinders_List[(int)Cylinders.C1_S3_Pall_Lift_Cyl].Cylinder_Extend())//C1_S3_Pall_Lift_Cyl_Up
                                    {
                                        return;
                                    }
                                    await Logger.WriteLogasTask(Logger.LogType.Running, OperationMode.DryRun.ToString(), "Conv1 Strm3 Sequence", " Case 120 - Conv1 Strm3 Pallet Lift Cylinder UP ", " Conv1 Strm3 Pallet Lift Cyclinder UP ");

                                    //Pallet Grip Cylinder UnClamp
                                    if (!Cylinder_config.Cylinders_List[(int)Cylinders.C1_S3_Pall_Grip_Cyl].Cylinder_Extend())//C1_S3_Pall_Grip_Cyl_Clamp
                                    {
                                        return;
                                    }
                                    await Logger.WriteLogasTask(Logger.LogType.Running, OperationMode.DryRun.ToString(), "Conv1 Strm3 Sequence", " Case 120 - Conv1 Strm3 Pallet Grip Cyclinder Clamp ", " Conv1 Strm3 Pallet Grip Cyclinder Clamp ");
                                    #endregion
                                    #region Goto Next Step
                                    SeqGlobalClass.conv1Strm3Step = 130;
                                    #endregion
                                    #endregion
                                    break;
                                case 130:
                                    #region Conveyor-1 Streamline-3 Pallet Inplace Sensor detects the pallet
                                    //Conveyor-1 Streamline-3 Stopper Cylinder goes down
                                    //Conveyor-1 Streamline-3 Stepper motor begins to rotate
                                    #region InterLocks
                                    #endregion
                                    #region Action
                                    if (ConfigGlobalClass.DI[(int)EInput.C1_S3_Pall_Inp_Sen])
                                    {
                                        //Conveyor-1 Streamline-3 Stopper Cylinder goes down
                                        if (!Cylinder_config.Cylinders_List[(int)Cylinders.C1_S3_Stp_Cyl].Cylinder_Retract())//C1_S3_Pall_Stp_Cyl_Down
                                        {
                                            return;
                                        }
                                        await Logger.WriteLogasTask(Logger.LogType.Running, OperationMode.DryRun.ToString(), "Conv1 Strm3 Sequence", " Case 130 - Conv1 Strm3 Stopper Cyclinder Goes Down ", " Conv1 Strm3 Stopper Cyclinder Goes Down ");
                                        //Conveyor-1 Streamline-2 Stepper motor begins to rotate
                                        SeqGlobalClass.Conv1_Strm3.MoveForward(ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Shuttling_Servo].HomingSpeed,
                                            ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Shuttling_Servo].Acc,
                                            ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Shuttling_Servo].DeAcc);
                                        await Logger.WriteLogasTask(Logger.LogType.Running, OperationMode.DryRun.ToString(), "Conv1 Strm3 Sequence", " Case 130 - Conveyor1 Streamline3 Motor Starts ", "Conveyor1 Streamline3 Motor Starts");
                                    }
                                    #endregion
                                    #region Goto Next Step
                                    SeqGlobalClass.conv1Strm3Step = 140;
                                    #endregion
                                    #endregion
                                    break;
                                case 140:
                                    #region Conveyor-1 streamline-3 Exit Sensor detects the pallet & Pallet moves to next machine
                                    //Conveyor-1 streamline-3 stop rotating & lift up the stopper cylinder
                                    //Check the Indication Dome Light for Okay Or NG signal
                                    #region InterLocks
                                    #endregion
                                    #region Action
                                    if (ConfigGlobalClass.DI[(int)EInput.C1_Ext_Sen])//Exit sensor check or Unloading Chute sensor
                                    {
                                        //Conveyor 1 Streamline 2 Stepper motor stops.
                                        //SeqGlobalClass.Conv1_Strm3.Stop();
                                        if (SeqGlobalClass.Conv1_Strm3.Stop())
                                        {
                                            await Logger.WriteLogasTask(Logger.LogType.Running, OperationMode.DryRun.ToString(), "Conv1 Strm3 Sequence", " Case 140 - Conveyor1 Streamline3 Motor Stops ", " Conveyor1 Streamline3 Motor Stops");
                                            await Task.Delay(SeqGlobalClass.Sensor_DelayTime);

                                            //#region Next Step
                                            //conv1Strm3Step = 30;
                                            //#endregion
                                        }
                                        //Conveyor 1 Streamline 3 Stopper cylinder lift up

                                        if (!Cylinder_config.Cylinders_List[(int)Cylinders.C1_S3_Stp_Cyl].Cylinder_Extend())//C1_S3_Pall_Stp_Cyl_Up
                                        {
                                            return;
                                        }
                                        await Logger.WriteLogasTask(Logger.LogType.Running, OperationMode.DryRun.ToString(), "Conv1 Strm3 Sequence", " Case 140 - Conv1 Strm3 Stopper Cyclinder Goes up ", " Conv1 Strm3 Stopper Cyclinder Goes up ");
                                    }
                                    #endregion                                  
                                    #region Goto Next Step
                                    SeqGlobalClass.conv1Strm3Step = 150;
                                    #endregion      
                                    #endregion
                                    break;
                                case 150:
                                    #region Check the Indication Dome Light for Okay Or NG signal
                                    #region InterLocks
                                    #endregion
                                    #region Action
                                    if (GlobalClass.IsSFCPassed && GlobalClass.FinalInspectionOk)
                                    {
                                        await Logger.WriteLogasTask(Logger.LogType.Running, OperationMode.DryRun.ToString(), "Conv1 Strm3 Sequence", " Case 150 - Final Inspection OK ", " Tower Lamp Green ");
                                        ConfigGlobalClass.DIDO.WriteOPS(true, (int)EOutput.Tower_Lmp_Grn);
                                        ConfigGlobalClass.DIDO.WriteOPS(false, (int)EOutput.Tower_Lmp_Rd);
                                        ConfigGlobalClass.DIDO.WriteOPS(false, (int)EOutput.Tower_Lmp_YW);

                                        GlobalClass.g_PassCount++;
                                    }
                                    else
                                    {
                                        await Logger.WriteLogasTask(Logger.LogType.Running, OperationMode.DryRun.ToString(), "Conv1 Strm3 Sequence", " Case 150 - Final Inspection Not OK ", " Tower Lamp Red ");
                                        ConfigGlobalClass.DIDO.WriteOPS(false, (int)EOutput.Tower_Lmp_Grn);
                                        ConfigGlobalClass.DIDO.WriteOPS(true, (int)EOutput.Tower_Lmp_Rd);
                                        ConfigGlobalClass.DIDO.WriteOPS(false, (int)EOutput.Tower_Lmp_YW);

                                        GlobalClass.g_FailCount++;
                                    }
                                    SeqGlobalClass.Conv1Strm3Cycle_time.Stop();

                                    TimeSpan ts = SeqGlobalClass.Conv1Strm3Cycle_time.Elapsed;
                                    // GlobalClass.g_TotalCycleTime = Math.Round(ts.TotalSeconds, 2) + SeqGlobalClass.Conv1Strm3Cycle_time;

                                    #region Time Delay for Sensor
                                    await Task.Delay(SeqGlobalClass.Sensor_DelayTime);
                                    #endregion
                                    #endregion
                                    #region Goto Next Step
                                    SeqGlobalClass.conv1Strm3Step = 10;
                                    #endregion
                                    #endregion
                                    break;
                                default:
                                    break;
                            }
                        }
                    }
                }

            }
            catch (Exception ex)
            {

            }
        }
    }
}