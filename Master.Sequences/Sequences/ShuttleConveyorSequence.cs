using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Master.Sequences.Sequences
{
    using CardDLL;
    using ExceptionLib;
    using global::Master.AutoSequences;
    using global::Master.Configuration;
    using global::Master.SharedUtilities;
    using Program;
    using ServoFunctions.Interface;
    using System;
    using System.Collections.Generic;
    using System.Diagnostics;
    using System.Linq;
    using System.Text;
    using System.Threading;
    using System.Threading.Tasks;

    namespace Master.Sequences.Sequences
    {
        public class ShuttleConveyorSequence
        {
            private static int _Step = 0;
            private static bool isSFCOK = false;
            private static bool Shuttlingretry = false;
            private static Stopwatch Shuttling_convy_cyletime = new Stopwatch();
            public static int conveyor_availability = 0;
            public static async Task shuttleConveyor(CancellationToken token)
            {
                try
                {
                    SeqGlobalClass.Shuttle_Convy_Wrk = true;
                    while (GlobalClass.b_gHomingDone && !token.IsCancellationRequested)
                    {
                        if (GlobalClass.current_MCStatus == MachineStatus.Running)
                        {
                            if (SeqGlobalClass.Shuttle_Convy_Wrk)
                            {
                                switch(_Step)
                                {
                                    case 0:
                                        #region Shuttling conveyor motor at Home position , If not homing needs to be done (Shuttling conveyor Home Sensor)	
                                        if (!SeqGlobalClass.Shuttling_Servo.Homing(Advantech.Motion.HomeDir.NegDir))
                                        {
                                            if (SeqGlobalClass.Shuttling_Servo.Set_Home_Vel(ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Shuttling_Servo].HomingSpeed,
                                            ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Shuttling_Servo].Acc,
                                            ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Shuttling_Servo].DeAcc))
                                            {
                                                if (!SeqGlobalClass.Shuttling_Servo.Homing(Advantech.Motion.HomeDir.NegDir))
                                                {
                                                    break;
                                                }
                                                //GlobalVariable.LogSequence("Shuttling Conveyor", "Step 10", "Shuttling Conveyor Servo Home Position Reached");
                                            }
                                        }
                                        #endregion

                                        #region Next Case
                                        _Step = 10;
                                        _Step = 10;
                                        #endregion
                                        break;
                                    case 10:
                                        #region Initially Shuttling Conveyor 1 Pallet Stopper Cylinder Up, If not liftup homing need to be done	

                                        if (!Cylinder_config.Cylinders_List[(int)Cylinders.SC_Pall_Stp_Cyl].Cylinder_Extend())
                                        {
                                            if (!ConfigGlobalClass.DI[(int)EInput.SC_Stp_Cyl_Up])
                                            {
                                                break;
                                            }
                                        }
                                        #endregion

                                        #region Next Case
                                        _Step = 20;
                                        #endregion
                                        break;
                                    case 20:
                                        if (GlobalClass.g_bMachineMode == OperationMode.DryRun)
                                        {
                                            await Logger.WriteLogasTask(Logger.LogType.Running, "Shuttle Conveyor Sequence", _Step.ToString(), "Shuttling Conveyor Started", "");
                                        }
                                        else if (GlobalClass.g_bMachineMode == OperationMode.Production &&
                                                ConfigGlobalClass.DI[(int)EInput.Pall_Ent_Pres_Sen_Load_Chute])
                                        {
                                            //await Logger.WriteLogasTask(Logger.LogType.Running, GlobalVariable.OperationMode.Production.ToString(), "ShuttleConveyorSequence", " Case 20 - Shuttling Conveyor Sequence Production Started ", "Shuttling Conveyor Sequence Production Started");
                                        }
                                        #region Next Case
                                        _Step = 30;
                                        #endregion
                                        break;
                                    case 30:
                                        Shuttling_convy_cyletime.Restart();

                                        #region Shuttling Conveyor Motor Starts
                                        //if (SeqGlobalClass.Shuttling_Stepper.Jog(0,
                                        //    ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Shuttling_Stepper].AutoSpeed,
                                        //    ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Shuttling_Stepper].Acc,
                                        //    ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Shuttling_Stepper].DeAcc))

                                        if (ConfigGlobalClass.DI[(int)EInput.SC_Pall_Pres_Sen]
                                               && GlobalClass.g_bMachineMode == OperationMode.Production)
                                        {
                                            // GlobalVariable.LogSequence("Shuttling Conveyor", GlobalVariable.OperationMode.Production.ToString(), "Step 10",
                                            // "Shuttling Conveyor Entry Sensor - True");

                                            if (SeqGlobalClass.Shuttling_Stepper.MoveForward(ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Shuttling_Stepper].HomingSpeed,
                                            ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Shuttling_Stepper].Acc,
                                            ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Shuttling_Stepper].DeAcc))
                                            {
                                                #endregion
                                                //GlobalVariable.LogSequence("Shuttling Conveyor", "Step 30", "Shuttling Conveyor Motor Starts");

                                                #region TimeDelay for Sensor
                                                await Task.Delay(SeqGlobalClass.Sensor_DelayTime);
                                                #endregion
                                            }

                                            #region Next Step
                                            _Step = 40;
                                            #endregion
                                        }
                                        else if (GlobalClass.g_bMachineMode == OperationMode.DryRun)
                                        {
                                            if (SeqGlobalClass.Shuttling_Stepper.MoveForward(ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Shuttling_Stepper].HomingSpeed,
                                           ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Shuttling_Stepper].Acc,
                                           ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Shuttling_Stepper].DeAcc))
                                            {
                                                //GlobalVariable.LogSequence("Shuttling Conveyor", "Step 30", "Shuttling Conveyor Motor Starts");
                                            }
                                            #region Next Step
                                            _Step = 40;
                                            #endregion
                                        }
                                        break;
                                    case 40:
                                        if (GlobalClass.g_bMachineMode == OperationMode.Production)
                                        {
                                            while (ConfigGlobalClass.DI[(int)EInput.SC_Pall_Inp_Sen])
                                            {
                                                SeqGlobalClass.Shuttling_Stepper.Stop();
                                                //GlobalVariable.LogSequence("Shuttling Conveyor", "Step 40", "Shuttling Conveyor Motor Stops");
                                            }
                                        }
                                        else
                                        {
                                            await Task.Delay(SeqGlobalClass.Conv_DelayTime);
                                            SeqGlobalClass.Shuttling_Stepper.Stop();
                                        }

                                        #region Next Step
                                        _Step = 50;
                                        #endregion

                                        break;

                                    case 50:
                                        #region Barcode scanner-1 is scan the HSG 

                                        if (GlobalClass.g_bMachineMode == OperationMode.Production)
                                        {
                                            //GlobalVariable.LogSequence("Shuttling Conveyor", "Step 50", "Scanner Check to initiate Process");
                                            ObjectList.HSG_BarcodeScanner.Send("+");
                                            string HSG_Result = ObjectList.HSG_BarcodeScanner.Receive(600001);
                                        }
                                        else
                                        {
                                            #region Next Step
                                            _Step = 60;
                                            #endregion

                                        }
                                        #endregion
                                        break;

                                    case 60:
                                        #region Barcode scanner-2 scan the Pallet 

                                        if (GlobalClass.g_bMachineMode == OperationMode.Production)
                                        {
                                            //  GlobalVariable.LogSequence("Shuttling Conveyor", "Step 60", "Scanner Check to initiate Process");
                                            ObjectList.Pallet_BarcodeScanner.Send("+");
                                            string Pallet_Result = ObjectList.Pallet_BarcodeScanner.Receive(600001);
                                        }
                                        else
                                        {
                                            #region Next Step
                                            _Step = 70;
                                            #endregion
                                        }
                                        #endregion
                                        break;

                                    case 70:
                                        #region SFC to Check UOP Condition
                                        //OK - Next Step
                                        //NOK - Next Step

                                        if(SeqGlobalClass.IsSFCPassed)
                                        {
                                            #region Next Step
                                            _Step = 90;
                                            #endregion
                                        }
                                        else
                                        {
                                            TossingSequence.TossingSeq("SC_Tossing");
                                            //Alarm
                                            break;
                                        }
                                        #endregion
                                        break;
                                    //case 80:
                                    //    #region Shuttling Conv Stopper Down

                                    //    if (!Cylinder_config.Cylinders_List[(int)Cylinders.SC_Pall_Stp_Cyl].Cylinder_Retract())
                                    //    {
                                    //        if (!ConfigGlobalClass.DI[(int)EInput.SC_Stp_Cyl_Down])
                                    //        {
                                    //            //Alarm
                                    //            break;
                                    //        }
                                    //    }
                                    //    #endregion

                                    //    #region Next Step
                                    //    _Step = 90;
                                    //    #endregion

                                    //    break;

                                    case 90:
                                        #region Check Convy Availability

                                        conveyor_availability = 0;

                                        if (!ConfigGlobalClass.DI[(int)EInput.C1_S1_Pall_Inp_Sen] &&
                                            !ConfigGlobalClass.DI[(int)EInput.C2_S1_Pall_Inp_Sen])
                                        {
                                            //GlobalVariable.LogSequence("Shuttling Conveyor", "Step 90", "Both Conveyor's are available,Shuttle moved to conveyor 1.");
                                            conveyor_availability = 1;


                                        }
                                        else if (!ConfigGlobalClass.DI[(int)EInput.C1_S1_Pall_Inp_Sen] &&
                                            ConfigGlobalClass.DI[(int)EInput.C2_S1_Pall_Inp_Sen])
                                        {
                                            //GlobalVariable.LogSequence("Shuttling Conveyor", "Step 90", "Conveyor 1 is available,Shuttle moved to conveyor 1.");
                                            conveyor_availability = 1;
                                        }
                                        else if (ConfigGlobalClass.DI[(int)EInput.C1_S1_Pall_Inp_Sen] &&
                                           !ConfigGlobalClass.DI[(int)EInput.C2_S1_Pall_Inp_Sen])
                                        {
                                            //GlobalVariable.LogSequence("Shuttling Conveyor", "Step 90", "Conveyor 2 is available,Shuttle moved to conveyor 2.");
                                            conveyor_availability = 2;
                                        }

                                        #endregion

                                        #region Next Step
                                        _Step = 100;
                                        #endregion


                                        break;

                                    case 100:
                                        #region Shuttling Conveyor Moved based on Conveyor Availability
                                        if (conveyor_availability == 1)
                                        {
                                            SeqGlobalClass.Shuttling_Servo.Move_Abs(SeqGlobalClass.Receipe_Shuttle[1],
                                            ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Shuttling_Servo].AutoSpeed
                                            , ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Shuttling_Servo].Acc,
                                            ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Shuttling_Servo].DeAcc, 5000);

                                            //GlobalVariable.LogSequence("Shuttling Conveyor", "Step 100", "Shuttle Conveyor Moved to Conveyor 1 Streamline 1");

                                        }
                                        else if (conveyor_availability == 2)
                                        {
                                            SeqGlobalClass.Shuttling_Servo.Move_Abs(SeqGlobalClass.Receipe_Shuttle[2],
                                            ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Shuttling_Servo].AutoSpeed
                                            , ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Shuttling_Servo].Acc,
                                            ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Shuttling_Servo].DeAcc, 5000);

                                            //GlobalVariable.LogSequence("Shuttling Conveyor", "Step 100", "Shuttle Conveyor Moved to Conveyor 2 Streamline 1");
                                        }

                                        if (!Cylinder_config.Cylinders_List[(int)Cylinders.SC_Pall_Stp_Cyl].Cylinder_Retract())
                                        {
                                            if (!ConfigGlobalClass.DI[(int)EInput.SC_Stp_Cyl_Down])
                                            {
                                                break;
                                            }
                                        }

                                        SeqGlobalClass.Shuttling_Stepper.MoveForward(
                                            ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Shuttling_Stepper].AutoSpeed
                                            , ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Shuttling_Stepper].Acc,
                                            ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Shuttling_Stepper].DeAcc);

                                        #endregion

                                        #region Next Step
                                        _Step = 120;
                                        #endregion

                                        break;

                                    //case 110:
                                    //    #region Conveyor Stepper Motor rotates based on availability
                                    //    if (conveyor_availability == 1)
                                    //    {
                                    //        if ((GlobalVariable.DI[(int)DIDO.EInput.C1_S1_Pall_Inp_Sen] &&
                                    //            GlobalVariable.g_bMachineMode == GlobalVariable.OperationMode.Production) ||
                                    //            GlobalVariable.g_bMachineMode == GlobalVariable.OperationMode.DryRun)

                                    //        {
                                    //            //ObjectList.Convy1_Streamline1_Stepper.Jog(0,
                                    //            //GlobalVariable.g_lstAxisConfig[(int)DIDO.EAxis.Convy1_Streamline1_Stepper].AutoSpeed
                                    //            //, GlobalVariable.g_lstAxisConfig[(int)DIDO.EAxis.Convy1_Streamline1_Stepper].Acc,
                                    //            //GlobalVariable.g_lstAxisConfig[(int)DIDO.EAxis.Convy1_Streamline1_Stepper].DeAcc);

                                    //        }

                                    //    }
                                    //    else if (conveyor_availability == 2)
                                    //    {
                                    //        if ((GlobalVariable.DI[(int)DIDO.EInput.C2_S1_Pall_Ent_Pres_Sen] && GlobalVariable.g_bMachineMode == GlobalVariable.OperationMode.Production) ||
                                    //            GlobalVariable.g_bMachineMode == GlobalVariable.OperationMode.DryRun)
                                    //        {
                                    //        //    ObjectList.Convy1_Streamline1_Stepper.Jog(0,
                                    //        //GlobalVariable.g_lstAxisConfig[(int)DIDO.EAxis.Convy1_Streamline1_Stepper].AutoSpeed
                                    //        //, GlobalVariable.g_lstAxisConfig[(int)DIDO.EAxis.Convy1_Streamline1_Stepper].Acc,
                                    //        //GlobalVariable.g_lstAxisConfig[(int)DIDO.EAxis.Convy1_Streamline1_Stepper].DeAcc);

                                    //        }
                                    //    }

                                    //    await Task.Delay(10);

                                    //    #region Next Step
                                    //    _Step = 120;
                                    //    #endregion

                                    //    #endregion
                                    //    break;

                                    case 120:
                                        #region Check Conveyor Inplace Sensor
                                        if (conveyor_availability == 1)
                                        {
                                            while ((ConfigGlobalClass.DI[(int)EInput.C1_S1_Pall_Inp_Sen] &&
                                                GlobalClass.g_bMachineMode == OperationMode.Production) ||
                                                GlobalClass.g_bMachineMode == OperationMode.DryRun)

                                            {
                                               
                                                SeqGlobalClass.Shuttling_Stepper.Stop();
                                            }

                                        }
                                        else if (conveyor_availability == 2)
                                        {
                                            while ((ConfigGlobalClass.DI[(int)EInput.C2_S1_Pall_Inp_Sen] &&
                                                GlobalClass.g_bMachineMode == OperationMode.Production) ||
                                                GlobalClass.g_bMachineMode == OperationMode.DryRun)
                                            {
                                                SeqGlobalClass.Shuttling_Stepper.Stop();
                                            }
                                        }
                                        #endregion

                                        #region Stop Shuttle Conveyor Motor & Shuttle Conveyor Moved to Home Position

                                        if (!SeqGlobalClass.Shuttling_Servo.Homing(Advantech.Motion.HomeDir.NegDir))
                                        {
                                            if (SeqGlobalClass.Shuttling_Servo.Set_Home_Vel(ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Shuttling_Servo].HomingSpeed,
                                            ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Shuttling_Servo].Acc,
                                            ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Shuttling_Servo].DeAcc))
                                            {
                                                if (!SeqGlobalClass.Shuttling_Servo.Homing(Advantech.Motion.HomeDir.NegDir))
                                                {
                                                    //Alarm
                                                    break;
                                                }
                                                // GlobalVariable.LogSequence("Shuttle Sequence", "Step 120", "Shuttling Conveyor Servo Home Position Reached");
                                            }
                                        }
                                        #endregion

                                        #region Next Step
                                        _Step = 130;
                                        #endregion


                                        break;

                                    case 130:
                                        #region Stopper Cylinder Moves up
                                        if (!Cylinder_config.Cylinders_List[(int)Cylinders.SC_Pall_Stp_Cyl].Cylinder_Extend())
                                        {
                                            if (!ConfigGlobalClass.DI[(int)EInput.C1_S3_Pall_Stp_Cyl_Up])
                                            {
                                                //Alarm
                                                break;
                                            }
                                        }
                                        #endregion
                                        #region Next Step
                                        _Step = 140;
                                        #endregion
                                        break;
                                    case 140:
                                        SeqGlobalClass.Shuttle_Convy_Wrk = false;
                                        SeqGlobalClass.Conv1_Strm1_Wrk = true;
                                        _Step = 0;
                                        Shuttling_convy_cyletime.Stop();
                                       // TimeSpan ts = Shuttling_convy_cyletime.Elapsed;
                                       // SeqGlobalClass.Shuttle_Convy_CycleTime = Math.Round(ts.TotalSeconds, 2);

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
                    Logger.WriteLog(Logger.LogType.Error, "Shuttling Conveyor", "", ex.Message, ex.ToString());
                }
            }
            //public static async Task<bool> ShuttleMovetoConveyor1()
            //{
            //    //Shuttle moves to home position

            //    SeqGlobalClass.Shuttling_Servo.Move_Abs(GlobalVariable.Receipe_Shuttle_X_C1[1],
            //                                    GlobalVariable.g_ShuttleYAxisConfig[1].Speed,
            //                                    GlobalVariable.g_ShuttleYAxisConfig[1].Acc, GlobalVariable.g_ShuttleYAxisConfig[1].DeAcc, 10000);
            //    if (SeqGlobalClass.Shuttling_Servo.GetCurrentPosition() == GlobalVariable.Receipe_Shuttle_X_C1[1])
            //    {
            //        await Logger.WriteLogasTask(Logger.LogType.Running, "HomingSequence", "Case 10", " Shuttling Conveyor Moves to Conv1 Position ", " Shuttling Conveyor Moves to Conv1 Position ");
            //        return true;
            //    }
            //    else
            //    {
            //        return false;
            //    }

            //}
            //public static async Task<bool> ShuttleMovetoConveyor2()
            //{
            //    //Shuttle moves Conv2 position

            //    SeqGlobalClass.Shuttling_Servo.Move_Abs(GlobalClass.Receipe_Shuttle_X_C2[1],
            //                                    GlobalClass.g_ShuttleYAxisConfig[1].Speed,
            //                                    GlobalClass.g_ShuttleYAxisConfig[1].Acc,
            //                                    GlobalVariable.g_ShuttleYAxisConfig[1].DeAcc, 10000);
            //    if (SeqGlobalClass.Shuttling_Servo.GetCurrentPosition() == GlobalVariable.Receipe_Shuttle_X_C2[1])
            //    {
            //        await Logger.WriteLogasTask(Logger.LogType.Running, "HomingSequence", "Case 10", " Shuttling Conveyor Moves to Conv2 Position ", " Shuttling Conveyor Moves to Conv2 Position ");
            //        return true;
            //    }
            //    else
            //    {
            //        return false;
            //    }

            //}
        }
    }


}
