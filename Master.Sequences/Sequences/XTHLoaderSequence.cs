using Master.AutoSequences;
using Master.Configuration;
using Master.SharedUtilities;
using System;
using System.Collections.Concurrent;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;


namespace Master.Sequences.Sequences
{
    public class XTHLoaderSequence
    {
        public static int _Step = 100;
        private static double XTHMovePosition = 0;
        private static double XTHPlacePosition = 0;
        public static bool RightPBPressed = false;
        public static bool LeftPBPressed = false;
        private static bool TopSensorReached = false;
        private static ConcurrentQueue<PriorityTray> PressedPB = new ConcurrentQueue<PriorityTray>();
        private static PriorityTray currentSide = new PriorityTray();
        private static PriorityTray cur = new PriorityTray();
        private static int DryRunXTH1 = 1;
        private static int DryRunXTH2 = 1;
        private static int DryRunXTH3 = 1;
        private static int DryRunXTH4 = 1;
        private static bool TrayEmpty = true;
        private static bool curProcess = false;
        private static bool robotRunning = false;
        private static bool PushButtonLock = false;

        private enum PriorityTray
        {
            None,
            Left,
            Right
        }


        public static async Task XTHLoadPB(CancellationToken token)
        {
            try
            {
                while (GlobalClass.b_gHomingDone && !token.IsCancellationRequested)
                {

                    //GlobalAutoSequenceExecutor._pauseEvent.WaitOne();

                    if (GlobalClass.current_MCStatus == MachineStatus.Running && !PushButtonLock)
                    {
                        PushButtonLock = true;
                        if (SeqGlobalClass.LHSPBPressed && !SeqGlobalClass.LastLHSPBPressed)
                        {
                            //await Task.Run(() => GlobalVariable.LogSequence("XTH Loading Feeder", "Push Button", "XTH Left Indication Push Button Pressed"));

                            HandleLHSPB();

                        }

                        if (SeqGlobalClass.RHSPBPressed && !SeqGlobalClass.LastRHSPBPressed)
                        {
                            //await Task.Run(() => GlobalVariable.LogSequence("XTH Loading Feeder", "Push Button", "XTH Right Indication Push Button Pressed"));

                            HandleRHSPB();


                        }
                        PushButtonLock = false;
                    }
                }
            }
            catch (Exception ex)
            {
                //Logger.WriteLog(Logger.LogType.Error, "XTHLoaderSequence", "", ex.Message, ex.ToString());
            }
        }


        public static void HandleLHSPB()
        {
            ConfigGlobalClass.DIDO.WriteOPS(false, (int)EOutput.XTH_Load_PB_Left_Indication);

            PressedPB.TryPeek(out PriorityTray prevButton);

            if (prevButton != PriorityTray.Left)
            {
                PressedPB.Enqueue(PriorityTray.Left);
            }

            if (!Cylinder_config.Cylinders_List[(int)Cylinders.XTH_Lck_Cyl_1].Cylinder_Extend())
            {
                if (!ConfigGlobalClass.DI[(int)EInput.XTH_Lck_Cyl_1_Clamp])
                {
                    //timeout alarm
                    return;
                }
            }

            //Task.Run(() => GlobalVariable.LogSequence("XTH Loading Feeder", "Push Button", "XTH Left Locking Cylinder Up"));

            LeftPBPressed = true;

            if (GlobalClass.g_bMachineMode == OperationMode.DryRun)
            {
                DryRunXTH1 = 20;
                DryRunXTH2 = 20;
            }
            SeqGlobalClass.LHSPBPressed = false;
        }

        public static void HandleRHSPB()
        {

            ConfigGlobalClass.DIDO.WriteOPS(false, (int)EOutput.XTH_Load_PB_Right_Indication);

            PressedPB.TryPeek(out PriorityTray prevButton);

            if (prevButton != PriorityTray.Right)
            {
                PressedPB.Enqueue(PriorityTray.Right);
            }

            if (!Cylinder_config.Cylinders_List[(int)Cylinders.XTH_Lck_Cyl_2].Cylinder_Extend())
            {
                if (!ConfigGlobalClass.DI[(int)EInput.XTH_Lck_Cyl_2_Clamp])
                {
                    //timeout alarm
                    return;
                }
            }

            //Task.Run(() => GlobalVariable.LogSequence("XTH Loading Feeder", "Push Button", "XTH Right Locking Cylinder Up"));

            RightPBPressed = true;

            if (GlobalClass.g_bMachineMode == OperationMode.DryRun)
            {
                DryRunXTH3 = 20;
                DryRunXTH4 = 20;
            }
            SeqGlobalClass.RHSPBPressed = false;
        }


        public static async Task XTHLoadingFeeder(CancellationToken token)
        {
            try
            {
                while (GlobalClass.b_gHomingDone && !token.IsCancellationRequested)
                {
                    //GlobalAutoSequenceExecutor._pauseEvent.WaitOne();

                    if (GlobalClass.current_MCStatus == MachineStatus.Running)
                    {
                        if (PressedPB.Count > 0 || curProcess)
                        {
                            switch (_Step)
                            {
                                case 100:
                                    #region Action
                                    curProcess = true;
                                    //SequenceFlags.HasInspectionCompleted = false;

                                    if (ConfigGlobalClass.DI[(int)EInput.XTH_Lft_1_Cmp_Pres] ||
                                        ConfigGlobalClass.DI[(int)EInput.XTH_Lft_2_Cmp_Pres])
                                    {
                                        #region Time Delay for Sensor
                                        await Task.Delay(10);

                                        #region Next Step
                                        _Step = 200;
                                        break;
                                        #endregion
                                        #endregion
                                    }

                                    //No BTH presence in LH Check for RH side
                                    if (ConfigGlobalClass.DI[(int)EInput.XTH_Lft_3_Cmp_Pres] ||
                                        ConfigGlobalClass.DI[(int)EInput.XTH_Lft_4_Cmp_Pres])
                                    {
                                        #region Time Delay for Sensor
                                        await Task.Delay(10);

                                        #region Next Step
                                        _Step = 200;
                                        break;
                                        #endregion
                                        #endregion
                                    }

                                    if (GlobalClass.g_bMachineMode != OperationMode.DryRun)
                                    {
                                        _Step = 100;
                                    }
                                    else
                                    {
                                        _Step = 200;
                                    }

                                    #endregion
                                    break;
                                case 200:
                                    #region Action

                                    if (LeftPBPressed || RightPBPressed)
                                    {
                                        #region Next Step
                                        _Step = 300;
                                        #endregion
                                    }
                                    else
                                    {
                                        goto case 200;
                                    }
                                    #endregion
                                    break;
                                case 300:
                                    #region Lifting Stepper Up Condition
                                    #region Interlock
                                    #endregion
                                    #region Action

                                    PressedPB.TryPeek(out PriorityTray cur);
                                    //Left Push Button Pressed
                                    if (LeftPBPressed && cur == PriorityTray.Left)
                                    {
                                        SeqGlobalClass.Lifter_Stepper1.AlarmReset();
                                        SeqGlobalClass.Lifter_Stepper2.AlarmReset();

                                        while (!ConfigGlobalClass.DI[(int)EInput.Load_Feed_1_Top_Sen] &&
                                            GlobalClass.g_bMachineMode == OperationMode.Production)
                                        {
                                            if (ConfigGlobalClass.DI[(int)EInput.XTH_Lft_1_Cmp_Pres])
                                            {
                                                SeqGlobalClass.Lifter_Stepper1.MoveForward(
                                                    ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Lifter_Stepper1].AutoSpeed,
                                                    ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Lifter_Stepper1].Acc,
                                                    ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Lifter_Stepper1].DeAcc);

                                                await Task.Delay(SeqGlobalClass.Sensor_DelayTime);
                                            }
                                            else if (ConfigGlobalClass.DI[(int)EInput.XTH_Lft_2_Cmp_Pres])
                                            {
                                                SeqGlobalClass.Lifter_Stepper2.MoveForward(
                                                    ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Lifter_Stepper2].AutoSpeed,
                                                    ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Lifter_Stepper2].Acc,
                                                    ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Lifter_Stepper2].DeAcc);

                                                await Task.Delay(SeqGlobalClass.Sensor_DelayTime);
                                            }

                                        }
                                        if (GlobalClass.g_bMachineMode == OperationMode.DryRun)
                                        {   //DryRun
                                            if (DryRunXTH1 > 0)
                                            {
                                                SeqGlobalClass.Lifter_Stepper1.MoveForward(
                                                    ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Lifter_Stepper1].AutoSpeed,
                                                    ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Lifter_Stepper1].Acc,
                                                    ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Lifter_Stepper1].DeAcc);
                                            }
                                            else if (DryRunXTH2 > 0)
                                            {
                                                SeqGlobalClass.Lifter_Stepper2.MoveForward(
                                                    ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Lifter_Stepper2].AutoSpeed,
                                                    ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Lifter_Stepper2].Acc,
                                                    ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Lifter_Stepper2].DeAcc);
                                            }

                                            await Task.Delay(1000);
                                        }
                                        //await Task.Run(() => GlobalVariable.LogSequence("XTH Loading Feeder", "Step 300", "Lifting Stepper 0 & 1 Up"));

                                        //await Task.Run(() => GlobalVariable.LogSequence("XTH Loading Feeder", "Step 800", "XTH Left Feeder Top Sensor Senses"));

                                        SeqGlobalClass.Lifter_Stepper1.Stop();

                                        //await Task.Run(() => GlobalVariable.LogSequence("XTH Loading Feeder", "Step 800", "XTH Left Stepper 0 Motor Stops Jogging"));

                                        SeqGlobalClass.Lifter_Stepper2.Stop();

                                        // await Task.Run(() => GlobalVariable.LogSequence("XTH Loading Feeder", "Step 800", "XTH Left Stepper 1 Motor Stops Jogging"));

                                    }
                                    else if (RightPBPressed && cur == PriorityTray.Right)
                                    {
                                        SeqGlobalClass.Lifter_Stepper3.AlarmReset();
                                        SeqGlobalClass.Lifter_Stepper4.AlarmReset();

                                        while (!ConfigGlobalClass.DI[(int)EInput.Load_Feed_2_Top_Sen] &&
                                            GlobalClass.g_bMachineMode == OperationMode.Production)
                                        {
                                            if (ConfigGlobalClass.DI[(int)EInput.XTH_Lft_3_Cmp_Pres])
                                            {
                                                SeqGlobalClass.Lifter_Stepper3.MoveForward(
                                                    ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Lifter_Stepper3].AutoSpeed,
                                                    ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Lifter_Stepper3].Acc,
                                                    ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Lifter_Stepper3].DeAcc);
                                            }
                                            else if (ConfigGlobalClass.DI[(int)EInput.XTH_Lft_4_Cmp_Pres])
                                            {
                                                SeqGlobalClass.Lifter_Stepper4.MoveForward(
                                                    ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Lifter_Stepper4].AutoSpeed,
                                                    ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Lifter_Stepper4].Acc,
                                                    ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Lifter_Stepper4].DeAcc);
                                            }

                                        }
                                        if (GlobalClass.g_bMachineMode == OperationMode.DryRun)
                                        {   //DryRun
                                            if (DryRunXTH3 > 0)
                                            {
                                                SeqGlobalClass.Lifter_Stepper3.MoveForward(
                                                    ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Lifter_Stepper3].AutoSpeed,
                                                    ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Lifter_Stepper3].Acc,
                                                    ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Lifter_Stepper3].DeAcc);
                                            }
                                            else if (DryRunXTH4 > 0)
                                            {
                                                SeqGlobalClass.Lifter_Stepper4.MoveForward(
                                                    ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Lifter_Stepper4].AutoSpeed,
                                                    ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Lifter_Stepper4].Acc,
                                                    ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Lifter_Stepper4].DeAcc);
                                            }

                                            await Task.Delay(1000);
                                        }
                                        // await Task.Run(() => GlobalVariable.LogSequence("XTH Loading Feeder", "Step 300", "Lifting Stepper 2 & 3 Up"));

                                        //await Task.Run(() => GlobalVariable.LogSequence("XTH Loading Feeder", "Step 800", "XTH Right Feeder Top Sensor Senses"));

                                        SeqGlobalClass.Lifter_Stepper3.Stop();

                                        //await Task.Run(() => GlobalVariable.LogSequence("XTH Loading Feeder", "Step 800", "XTH Right Stepper 3 Motor Stops Jogging"));

                                        SeqGlobalClass.Lifter_Stepper4.Stop();

                                        //await Task.Run(() => GlobalVariable.LogSequence("XTH Loading Feeder", "Step 800", "XTH Right Stepper 4 Motor Stops Jogging"));
                                    }
                                    #region Time Delay for Sensor

                                    #endregion
                                    #region Next Step
                                    _Step = 500;
                                    #endregion
                                    #endregion

                                    #endregion
                                    break;
                                case 500:
                                    #region Logic to Pick from Left or Right Tray
                                    #region Interlock
                                    #endregion
                                    #region Action
                                    if (PressedPB != null)
                                    {
                                        if (TrayEmpty)
                                        {
                                            PressedPB.TryDequeue(out currentSide);
                                        }

                                        if (GlobalClass.g_bMachineMode == OperationMode.Production)
                                        {
                                            if (currentSide == PriorityTray.Left &&
                                                ConfigGlobalClass.DI[(int)EInput.Load_Feed_1_Inp])
                                            {
                                                if (ConfigGlobalClass.DI[(int)EInput.XTH_Lft_1_Cmp_Pres])
                                                {
                                                    XTHMovePosition = Convert.ToDouble(SeqGlobalClass.Receipe_XTH[4]);
                                                }
                                                else if (ConfigGlobalClass.DI[(int)EInput.XTH_Lft_2_Cmp_Pres])
                                                {
                                                    XTHMovePosition = Convert.ToDouble(SeqGlobalClass.Receipe_XTH[3]);
                                                }
                                                if (!ConfigGlobalClass.DI[(int)EInput.XTH_Lft_1_Cmp_Pres] &&
                                                    !ConfigGlobalClass.DI[(int)EInput.XTH_Lft_2_Cmp_Pres])
                                                {
                                                    TrayEmpty = true;
                                                }
                                                else
                                                {
                                                    TrayEmpty = false;
                                                }
                                            }

                                            else if (currentSide == PriorityTray.Right &&
                                                ConfigGlobalClass.DI[(int)EInput.Load_Feed_2_Inp])
                                            {
                                                if (ConfigGlobalClass.DI[(int)EInput.XTH_Lft_3_Cmp_Pres])
                                                {
                                                    XTHMovePosition = Convert.ToDouble(SeqGlobalClass.Receipe_XTH[2]);
                                                }
                                                else if (ConfigGlobalClass.DI[(int)EInput.XTH_Lft_4_Cmp_Pres])
                                                {
                                                    XTHMovePosition = Convert.ToDouble(SeqGlobalClass.Receipe_XTH[1]);
                                                }
                                                if (!ConfigGlobalClass.DI[(int)EInput.XTH_Lft_3_Cmp_Pres] &&
                                                    !ConfigGlobalClass.DI[(int)EInput.XTH_Lft_4_Cmp_Pres])
                                                {
                                                    TrayEmpty = true;
                                                }
                                                else
                                                {
                                                    TrayEmpty = false;
                                                }
                                            }
                                        }
                                        else
                                        {       //DryRun
                                            if (currentSide == PriorityTray.Left &&
                                                ConfigGlobalClass.DI[(int)EInput.Load_Feed_1_Inp])
                                            {
                                                if (DryRunXTH1 != 0)
                                                {
                                                    XTHMovePosition = Convert.ToDouble(SeqGlobalClass.Receipe_XTH[4]);
                                                }
                                                else if (DryRunXTH2 != 0)
                                                {
                                                    XTHMovePosition = Convert.ToDouble(SeqGlobalClass.Receipe_XTH[3]);
                                                }
                                                if (DryRunXTH1 == 0 && DryRunXTH2 == 0)
                                                {
                                                    TrayEmpty = true;
                                                }
                                                else
                                                {
                                                    TrayEmpty = false;
                                                }
                                            }
                                            else if (currentSide == PriorityTray.Right &&
                                                ConfigGlobalClass.DI[(int)EInput.Load_Feed_2_Inp])
                                            {
                                                if (DryRunXTH3 != 0)
                                                {
                                                    XTHMovePosition = Convert.ToDouble(SeqGlobalClass.Receipe_XTH[2]);
                                                }
                                                else if (DryRunXTH4 != 0)
                                                {
                                                    XTHMovePosition = Convert.ToDouble(SeqGlobalClass.Receipe_XTH[1]);
                                                }
                                                if (DryRunXTH3 == 0 && DryRunXTH4 == 0)
                                                {
                                                    TrayEmpty = true;
                                                }
                                                else
                                                {
                                                    TrayEmpty = false;
                                                }
                                            }
                                        }
                                    }
                                    #region Time Delay for Sensor
                                    await Task.Delay(10);
                                    #endregion
                                    #region Next Step
                                    _Step = 600;
                                    #endregion
                                    #endregion
                                    #endregion
                                    break;
                                case 600:

                                    #region Pick & Place XTH if Present

                                    Stopwatch sw = new Stopwatch();
                                    #region Interlock
                                    if (currentSide != PriorityTray.None)
                                    {
                                        #endregion
                                        #region Action
                                        if ((ConfigGlobalClass.DI[(int)EInput.XTH_Lft_1_Cmp_Pres] ||
                                            ConfigGlobalClass.DI[(int)EInput.XTH_Lft_2_Cmp_Pres] ||
                                            ConfigGlobalClass.DI[(int)EInput.XTH_Lft_3_Cmp_Pres] ||
                                            ConfigGlobalClass.DI[(int)EInput.XTH_Lft_4_Cmp_Pres] &&
                                            GlobalClass.g_bMachineMode == OperationMode.Production)
                                                || GlobalClass.g_bMachineMode == OperationMode.DryRun)
                                        {
                                            if (SeqGlobalClass.XTH_P_P_Xaxis_Servo.Move_Abs(XTHMovePosition,
                                                ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.XTH_P_P_Xaxis_Servo].AutoSpeed,
                                                ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.XTH_P_P_Xaxis_Servo].Acc,
                                                ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.XTH_P_P_Xaxis_Servo].DeAcc, 5000))
                                            {

                                            }
                                        }

                                        #region Time Delay for Sensor
                                        await Task.Delay(10);
                                        #endregion
                                        #region Next Step
                                        _Step = 700;
                                        #endregion
                                        #endregion
                                    }
                                    else
                                    {
                                        _Step = 200;
                                    }
                                    #endregion

                                    break;
                                case 700:
                                    #region XTH Pick & Place Z-Axis Down & Vacuum On

                                    #region Interlock
                                    #endregion
                                    #region Action

                                    if (!Cylinder_config.Cylinders_List[(int)Cylinders.XTH_Pick_Place_Y_Axis_Cyl].Cylinder_Extend())
                                    {
                                        if (!ConfigGlobalClass.DI[(int)EInput.XTH_Pick_Place_Y_Axis_Cyl_Fwd])
                                        {
                                            //timeout alarm
                                            break;
                                        }
                                    }


                                    if (!Cylinder_config.Cylinders_List[(int)Cylinders.XTH_Lft_Cyl].Cylinder_Retract())
                                    {
                                        if (!ConfigGlobalClass.DI[(int)EInput.XTH_Lft_Cyl_Down])
                                        {
                                            //timeout alarm
                                            break;
                                        }
                                    }

                                    //await Task.Run(() => GlobalVariable.LogSequence("XTH Loading Feeder", "Step 1100", "XTH Pick & Place Z-Axis Cylinder Down"));

                                    if (ConfigGlobalClass.DIDO.WriteOPS(true, (int)EOutput.Vcm_Gen_XTH_Pick_Vacc_Suc_On))
                                    {
                                        //await Task.Run(() => GlobalVariable.LogSequence("XTH Loading Feeder", "Step 1100", "XTH Pick & Place Vacuum On"));
                                    }

                                    if (!Cylinder_config.Cylinders_List[(int)Cylinders.XTH_Lft_Cyl].Cylinder_Extend())
                                    {
                                        if (!ConfigGlobalClass.DI[(int)EInput.XTH_Lft_Cyl_Up])
                                        {
                                            //timeout alarm
                                            break;
                                        }
                                    }

                                    //await Task.Run(() => GlobalVariable.LogSequence("XTH Loading Feeder", "Step 1100", "XTH Pick & Place Z-Axis Cylinder Up"));

                                    if (!Cylinder_config.Cylinders_List[(int)Cylinders.XTH_Pick_Place_Y_Axis_Cyl].Cylinder_Retract())
                                    {
                                        if (!ConfigGlobalClass.DI[(int)EInput.XTH_Pick_Place_Y_Axis_Cyl_Rev])
                                        {
                                            //timeout alarm
                                            break;
                                        }
                                    }

                                    
                                    #region Time Delay for Sensor
                                    #endregion
                                    #region Next Step
                                    _Step = 750;
                                    #endregion
                                    #endregion
                                    #endregion
                                    break;
                                case 750:
                                    #region Pick and place X axis Servo moves to the Peel off Area
                                    if (SeqGlobalClass.XTH_P_P_Xaxis_Servo.Move_Abs(SeqGlobalClass.Receipe_XTH[5],
                                            ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.XTH_P_P_Xaxis_Servo].AutoSpeed,
                                            ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.XTH_P_P_Xaxis_Servo].Acc,
                                            ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.XTH_P_P_Xaxis_Servo].DeAcc, 5000))
                                    {
                                        if (!Cylinder_config.Cylinders_List[(int)Cylinders.XTH_Rot_Cyl].Cylinder_Extend())
                                        {
                                            if (!ConfigGlobalClass.DI[(int)EInput.XTH_Rot_Cyl_Fwd])
                                            {
                                                //timeout alarm
                                                break;
                                            }
                                        }

                                        if (!Cylinder_config.Cylinders_List[(int)Cylinders.Peel_Off_Cyl].Cylinder_Extend())
                                        {
                                            if (!ConfigGlobalClass.DI[(int)EInput.Peel_Off_Cyl_Clamp])
                                            {
                                                //timeout alarm
                                                break;
                                            }
                                        }
                                    }
                                    #endregion
                                    #region Next Step
                                    _Step = 780;
                                    #endregion
                                    break;
                                case 780:
                                    #region Peel off module moves down
                                    var PeelOff = Task.Run(() => SeqGlobalClass.PeelOff_Servo.Move_Abs(SeqGlobalClass.Receipe_Peel_Off[1],
                                            ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.PeelOff_Servo].AutoSpeed,
                                            ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.PeelOff_Servo].Acc,
                                            ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.PeelOff_Servo].DeAcc, 5000));

                                    var XTH_P_P_Xaxis = Task.Run(() => SeqGlobalClass.XTH_P_P_Xaxis_Servo.Move_Abs(20,
                                           ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.XTH_P_P_Xaxis_Servo].AutoSpeed,
                                           ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.XTH_P_P_Xaxis_Servo].Acc,
                                           ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.XTH_P_P_Xaxis_Servo].DeAcc, 5000));

                                    await Task.WhenAll(PeelOff, XTH_P_P_Xaxis);

                                    await Task.Delay(100);


                                    if (!Cylinder_config.Cylinders_List[(int)Cylinders.Peel_Off_Cyl].Cylinder_Retract())
                                    {
                                        if (!ConfigGlobalClass.DI[(int)EInput.Peel_Off_Cyl_Unclamp])
                                        {
                                            //timeout alarm
                                            break;
                                        }
                                    }

                                    #region Peef of servo move to home 
                                    SeqGlobalClass.PeelOff_Servo.Move_Abs(SeqGlobalClass.Receipe_Peel_Off[0],
                                            ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.PeelOff_Servo].AutoSpeed,
                                            ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.PeelOff_Servo].Acc,
                                            ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.PeelOff_Servo].DeAcc, 5000);

                                    #endregion

                                    #endregion
                                    break;
                                case 800:

                                    if (!Cylinder_config.Cylinders_List[(int)Cylinders.XTH_Rot_Cyl].Cylinder_Retract())
                                    {
                                        if (!ConfigGlobalClass.DI[(int)EInput.XTH_Rot_Cyl_Rev])
                                        {
                                            //timeout alarm
                                            break;
                                        }
                                    }


                                    #region XTH Pick & Place X-Axis Moves to XTH Inspection Fixture

                                   
                                    //#region Interlock
                                    //if (GlobalVariable.g_RoboSafePos)
                                    //#endregion
                                    //#region Action
                                    //{
                                    XTHPlacePosition = Convert.ToDouble(SeqGlobalClass.Receipe_XTH[6]);

                                    if (SeqGlobalClass.XTH_P_P_Xaxis_Servo.Move_Abs(XTHPlacePosition,
                                        ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.XTH_P_P_Xaxis_Servo].AutoSpeed,
                                        ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.XTH_P_P_Xaxis_Servo].Acc,
                                        ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.XTH_P_P_Xaxis_Servo].DeAcc, 5000))
                                    {
                                        //await Task.Run(() => GlobalVariable.LogSequence("XTH Loading Feeder", "", "Step 800", "XTH Pick & Place X-Axis " +
                                        //    "moves to " + XTHPlacePosition));

                                        if (!Cylinder_config.Cylinders_List[(int)Cylinders.XTH_Pick_Place_Y_Axis_Cyl].Cylinder_Extend())
                                        {
                                            if (!ConfigGlobalClass.DI[(int)EInput.XTH_Pick_Place_Y_Axis_Cyl_Fwd])
                                            {
                                                //timeout alarm
                                                break;
                                            }
                                        }

                                        if (!Cylinder_config.Cylinders_List[(int)Cylinders.XTH_Lft_Cyl].Cylinder_Retract())
                                        {
                                            if (!ConfigGlobalClass.DI[(int)EInput.XTH_Lft_Cyl_Down])
                                            {
                                                //timeout alarm
                                                break;
                                            }
                                        }
                                        //await Task.Run(() => GlobalVariable.LogSequence("XTH Loading Feeder", "Step 800", "XTH Pick & Place Z-Axis Down"));

                                        #region Time Delay for Sensor
                                        await Task.Delay(10);
                                        #endregion
                                        #region Next Step
                                        _Step = 900;
                                        #endregion
                                    }
                                    //}
                                    //#endregion

                                    #endregion
                                    break;
                                case 900:
                                    #region XTH Pick & Place Vacuum Off & Z-Axis Cylinder Retract

                                    #region Interlock
                                    #endregion
                                    #region Action
                                    if(ConfigGlobalClass.DIDO.WriteOPS(false, (int)EOutput.Vcm_Gen_Rbt_XTH_Pick_Vacc_Suc_On))
                                    {
                                        if (ConfigGlobalClass.DIDO.WriteOPS(true, (int)EOutput.Vcm_Gen_XTH_Pick_Vacc_Blow_On))
                                        {
                                            //await Task.Run(() => GlobalVariable.LogSequence("XTH Loading Feeder", "Step 900", "XTH Pick & Place Vacuum Off"));

                                            if (!Cylinder_config.Cylinders_List[(int)Cylinders.XTH_Lft_Cyl].Cylinder_Extend())
                                            {
                                                if (!ConfigGlobalClass.DI[(int)EInput.XTH_Lft_Cyl_Up])
                                                {
                                                    //timeout alarm
                                                    break;
                                                }
                                            }
                                            // await Task.Run(() => GlobalVariable.LogSequence("XTH Loading Feeder", "Step 900", "XTH Pick & Place Z-Axis Cylinder Down"));

                                            if (!Cylinder_config.Cylinders_List[(int)Cylinders.XTH_Pick_Place_Y_Axis_Cyl].Cylinder_Retract())
                                            {
                                                if (!ConfigGlobalClass.DI[(int)EInput.XTH_Pick_Place_Y_Axis_Cyl_Rev])
                                                {
                                                    //timeout alarm
                                                    break;
                                                }
                                            }

                                           
                                            #region Time Delay for Sensor
                                            await Task.Delay(10);
                                            #endregion
                                            #region Next Step
                                            _Step = 1000;
                                            #endregion
                                            #endregion
                                        }

                                    }

                                    #endregion
                                    break;
                                //Stepper need to move Up
                                case 1000:

                                    #region XTH Pick & Place X-Axis Moves to Home Position

                                    #region Interlock
                                    #endregion
                                    #region Action
                                    //if (!robotRunning)
                                    //{

                                    //    {
                                    if (!SeqGlobalClass.XTH_P_P_Xaxis_Servo.Move_Abs(Convert.ToDouble(SeqGlobalClass.Receipe_XTH[0]),
                                        ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.XTH_P_P_Xaxis_Servo].AutoSpeed,
                                        ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.XTH_P_P_Xaxis_Servo].Acc,
                                        ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.XTH_P_P_Xaxis_Servo].DeAcc, 10000))
                                    {
                                        break;
                                    }
                                    // await Task.Run(() => GlobalVariable.LogSequence("XTH Loading Feeder", "Step 1000", "XTH Pick & Place X-Axis Moves to Home Position"));
                                    //}


                                    //        }
                                    #region Time Delay for Sensor
                                    await Task.Delay(10);
                                    #endregion
                                    #region Next Step

                                    SeqGlobalClass.IsXTHLoadingFeeder_Run = false;
                                    SeqGlobalClass.IsXTHInspection_Run = true;
                                    _Step = 1050;
                                    // robotRunning = true;

                                    #endregion
                                    #endregion

                                    #endregion

                                    break;
                                case 1050:

                                    #region Interlock
                                    #endregion
                                    #region Action
                                    if (SeqGlobalClass.IsXTHLoadingFeeder_Run)
                                    {
                                        SeqGlobalClass.IsXTHInspection_Run = false;
                                        //robotRunning = false;
                                        _Step = 1100;
                                    }
                                    #endregion
                                    break;
                                case 1100:

                                    #region After XTH Pick move Stepper Up

                                    #region Interlock
                                    #endregion
                                    #region Action
                                    if (XTHMovePosition == Convert.ToDouble(SeqGlobalClass.Receipe_XTH[4]))
                                    {
                                        SeqGlobalClass.Lifter_Stepper1.AlarmReset();

                                        while ((!ConfigGlobalClass.DI[(int)EInput.Load_Feed_1_Top_Sen] &&
                                            GlobalClass.g_bMachineMode == OperationMode.Production) ||
                                            GlobalClass.g_bMachineMode == OperationMode.DryRun)
                                        {
                                            SeqGlobalClass.Lifter_Stepper1.MoveForward(ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Lifter_Stepper1].AutoSpeed,
                                                      ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Lifter_Stepper1].Acc,
                                                      ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Lifter_Stepper1].DeAcc);

                                            if (GlobalClass.g_bMachineMode == OperationMode.DryRun)
                                            {
                                                await Task.Delay(100);
                                                if (DryRunXTH1 != 0)
                                                {
                                                    --DryRunXTH1;
                                                }
                                                break;
                                            }
                                        }
                                        SeqGlobalClass.Lifter_Stepper1.Stop();
                                    }
                                    else if (XTHMovePosition == Convert.ToDouble(SeqGlobalClass.Receipe_XTH[3]))
                                    {
                                        SeqGlobalClass.Lifter_Stepper2.AlarmReset();

                                        while ((!ConfigGlobalClass.DI[(int)EInput.Load_Feed_1_Top_Sen] &&
                                            GlobalClass.g_bMachineMode == OperationMode.Production) ||
                                            GlobalClass.g_bMachineMode == OperationMode.DryRun)
                                        {
                                            SeqGlobalClass.Lifter_Stepper2.MoveForward(ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Lifter_Stepper2].AutoSpeed,
                                                      ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Lifter_Stepper2].Acc,
                                                      ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Lifter_Stepper2].DeAcc);

                                            if (GlobalClass.g_bMachineMode == OperationMode.DryRun)
                                            {
                                                await Task.Delay(300);
                                                if (DryRunXTH2 != 0)
                                                {
                                                    --DryRunXTH2;
                                                }
                                                break;
                                            }
                                        }
                                        SeqGlobalClass.Lifter_Stepper2.Stop();
                                    }
                                    if (XTHMovePosition == Convert.ToDouble(SeqGlobalClass.Receipe_XTH[2]))
                                    {
                                        SeqGlobalClass.Lifter_Stepper3.AlarmReset();

                                        while ((!ConfigGlobalClass.DI[(int)EInput.Load_Feed_2_Top_Sen] &&
                                            GlobalClass.g_bMachineMode == OperationMode.Production) ||
                                            GlobalClass.g_bMachineMode == OperationMode.DryRun)
                                        {
                                            SeqGlobalClass.Lifter_Stepper3.MoveForward(ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Lifter_Stepper3].AutoSpeed,
                                                     ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Lifter_Stepper3].Acc,
                                                     ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Lifter_Stepper3].DeAcc);

                                            if (GlobalClass.g_bMachineMode == OperationMode.DryRun)
                                            {
                                                await Task.Delay(300);
                                                if (DryRunXTH3 != 0)
                                                {
                                                    --DryRunXTH3;
                                                }
                                                break;
                                            }
                                        }
                                        SeqGlobalClass.Lifter_Stepper3.Stop();
                                    }
                                    if (XTHMovePosition == Convert.ToDouble(SeqGlobalClass.Receipe_XTH[1]))
                                    {
                                        SeqGlobalClass.Lifter_Stepper4.AlarmReset();

                                        while ((!ConfigGlobalClass.DI[(int)EInput.Load_Feed_1_Top_Sen] &&
                                            GlobalClass.g_bMachineMode == OperationMode.Production) ||
                                            GlobalClass.g_bMachineMode == OperationMode.DryRun)
                                        {
                                            SeqGlobalClass.Lifter_Stepper4.MoveForward(ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Lifter_Stepper4].AutoSpeed,
                                                    ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Lifter_Stepper4].Acc,
                                                    ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Lifter_Stepper4].DeAcc);

                                            if (GlobalClass.g_bMachineMode == OperationMode.DryRun)
                                            {
                                                await Task.Delay(300);
                                                if (DryRunXTH4 != 0)
                                                {
                                                    --DryRunXTH4;
                                                }
                                                break;
                                            }
                                        }
                                        SeqGlobalClass.Lifter_Stepper4.Stop();
                                    }

                                    #region Time Delay
                                    await Task.Delay(10);
                                    #endregion
                                    #region Next Step
                                    _Step = 1200;
                                    #endregion
                                    #endregion
                                    #endregion

                                    break;
                                case 1200:

                                    #region XTH Tray Empty

                                    #region Interlock
                                    #endregion
                                    #region Action

                                    //Down Cylinder only when both LH tray are empty
                                    if ((!ConfigGlobalClass.DI[(int)EInput.XTH_Lft_1_Cmp_Pres] &&
                                        !ConfigGlobalClass.DI[(int)EInput.XTH_Lft_2_Cmp_Pres] &&
                                        currentSide == PriorityTray.Left &&
                                        GlobalClass.g_bMachineMode == OperationMode.Production) ||
                                        (GlobalClass.g_bMachineMode == OperationMode.DryRun && DryRunXTH1 == 0 &&
                                        DryRunXTH2 == 0 && currentSide == PriorityTray.Left))
                                    {
                                        _ = Task.Run(async () =>
                                        {
                                            try
                                            {
                                                await TrayEmptyFunction("left");
                                            }
                                            catch (Exception ex)
                                            {
                                                //Logger.WriteLog(Logger.LogType.Error, "XTHLoaderSequence", "", ex.Message, ex.ToString());
                                            }
                                        });

                                        // await Task.Run(() => GlobalVariable.LogSequence("XTH Loading Feeder", "Step 1200", "XTH Left Locking Cylinder Down"));

                                        TrayEmpty = true;
                                        LeftPBPressed = false;
                                    }

                                    //Down Cylinder only when both RH tray are empty
                                    if ((!ConfigGlobalClass.DI[(int)EInput.XTH_Lft_3_Cmp_Pres] &&
                                        !ConfigGlobalClass.DI[(int)EInput.XTH_Lft_4_Cmp_Pres] &&
                                        currentSide == PriorityTray.Right &&
                                        GlobalClass.g_bMachineMode == OperationMode.Production) ||
                                        (GlobalClass.g_bMachineMode == OperationMode.DryRun && DryRunXTH3 == 0 &&
                                        DryRunXTH4 == 0 && currentSide == PriorityTray.Right))
                                    {
                                        _ = Task.Run(async () =>
                                        {
                                            try
                                            {
                                                await TrayEmptyFunction("right");
                                            }
                                            catch (Exception ex)
                                            {
                                                //Logger.WriteLog(Logger.LogType.Error, "XTHLoaderSequence", "", ex.Message, ex.ToString());
                                            }
                                        });

                                        //await Task.Run(() => GlobalVariable.LogSequence("XTH Loading Feeder", "Step 1200", "XTH Right Locking Cylinder Down"));

                                        TrayEmpty = true;
                                        RightPBPressed = false;
                                    }

                                    if (!LeftPBPressed && !RightPBPressed)
                                    {
                                        //lock (SequenceFlags.lockObj)
                                        //{
                                        //    SequenceFlags.IsRbtPeelDone = false;
                                        //    SequenceFlags.HasInspectionCompleted = false;
                                        //    SequenceFlags.IsRbtProcessDone = false;
                                        //    BTHInspection._Step = 0;
                                        //}
                                    }
                                    #region Time Delay for Sensor

                                    #endregion
                                    #region Next Step
                                    if (TrayEmpty)
                                    {
                                        _Step = 200;
                                    }
                                    else
                                    {
                                        _Step = 500;
                                    }
                                    #endregion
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
                //Logger.WriteLog(Logger.LogType.Error, "XTHLoadingFeeder", "", ex.Message, ex.ToString());
            }
        }


        public static async Task TrayEmptyFunction(string curSide)
        {
            try
            {
                if (curSide.ToLower() == "left")
                {
                    SeqGlobalClass.Lifter_Stepper1.AlarmReset();
                    SeqGlobalClass.Lifter_Stepper2.AlarmReset();

                    while (!SeqGlobalClass.Lifter_Stepper1.NegativeLimitReached)
                    {
                        if (SeqGlobalClass.Lifter_Stepper1.MoveForward(ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Lifter_Stepper1].AutoSpeed,
                        ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Lifter_Stepper1].Acc,
                        ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Lifter_Stepper1].DeAcc))
                        {
                            // await Task.Run(() => GlobalVariable.LogSequence("XTH Loading Feeder", "Step 1200", "XTH Lifting Stepper 0 Moves Down"));

                            if (SeqGlobalClass.Lifter_Stepper1.NegativeLimitReached)
                            {
                                SeqGlobalClass.Lifter_Stepper1.Stop();
                            }
                        }
                    }

                    while (!SeqGlobalClass.Lifter_Stepper2.NegativeLimitReached)
                    {
                        if (SeqGlobalClass.Lifter_Stepper2.MoveForward(ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Lifter_Stepper2].AutoSpeed,
                        ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Lifter_Stepper2].Acc,
                        ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Lifter_Stepper2].DeAcc))
                        {
                            if (SeqGlobalClass.Lifter_Stepper2.NegativeLimitReached)
                            {
                                SeqGlobalClass.Lifter_Stepper2.Stop();

                                //await Task.Run(() => GlobalVariable.LogSequence("XTH Loading Feeder", "Step 1200", "XTH Lifting Stepper 1 Moves Down"));
                            }
                        }
                    }

                    ConfigGlobalClass.DIDO.WriteOPS(true, (int)EOutput.XTH_Load_PB_Left_Indication);

                    if (!Cylinder_config.Cylinders_List[(int)Cylinders.XTH_Lck_Cyl_1].Cylinder_Retract())
                    {
                        if (!ConfigGlobalClass.DI[(int)EInput.XTH_Lck_Cyl_1_Unclamp])
                        {
                            //timeout alarm
                        }
                    }

                }
                else if (curSide.ToLower() == "right")
                {
                    SeqGlobalClass.Lifter_Stepper3.AlarmReset();
                    SeqGlobalClass.Lifter_Stepper4.AlarmReset();

                    while (!SeqGlobalClass.Lifter_Stepper4.NegativeLimitReached)
                    {
                        if (SeqGlobalClass.Lifter_Stepper3.MoveForward(ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Lifter_Stepper3].AutoSpeed,
                        ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Lifter_Stepper3].Acc,
                        ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Lifter_Stepper3].DeAcc))
                        {
                            if (SeqGlobalClass.Lifter_Stepper4.NegativeLimitReached)
                            {
                                SeqGlobalClass.Lifter_Stepper3.Stop();

                                //await Task.Run(() => GlobalVariable.LogSequence("XTH Loading Feeder", "Step 1200", "XTH Lifting Stepper 2 Moves Down"));
                            }
                        }
                    }

                    while (!SeqGlobalClass.Lifter_Stepper4.NegativeLimitReached)
                    {
                        if (SeqGlobalClass.Lifter_Stepper4.MoveForward(ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Lifter_Stepper4].AutoSpeed,
                        ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Lifter_Stepper4].Acc,
                        ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Lifter_Stepper4].DeAcc))
                        {
                            if (SeqGlobalClass.Lifter_Stepper4.NegativeLimitReached)
                            {
                                SeqGlobalClass.Lifter_Stepper4.Stop();

                                //await Task.Run(() => GlobalVariable.LogSequence("XTH Loading Feeder", "Step 1200", "XTH Lifting Stepper 3 Moves Down"));
                            }
                        }
                    }

                    ConfigGlobalClass.DIDO.WriteOPS(true, (int)EOutput.XTH_Load_PB_Right_Indication);

                    if (!Cylinder_config.Cylinders_List[(int)Cylinders.XTH_Lck_Cyl_2].Cylinder_Retract())
                    {
                        if (!ConfigGlobalClass.DI[(int)EInput.XTH_Lck_Cyl_2_Unclamp])
                        {
                            //alarm
                        }
                    }

                }
            }
            catch (Exception ex)
            {
                //Logger.WriteLog(Logger.LogType.Error, "XTHLoadingFeeder", "", ex.Message, ex.ToString());
            }
        }

    }
}
