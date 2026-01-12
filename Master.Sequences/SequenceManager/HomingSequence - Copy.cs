using Advantech.Motion;
using ExceptionLib;
using Master.Configuration;
using Master.SharedUtilities;
using ServoFunctions.Interface;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Master.AutoSequences
{
    public class HomingSequence1
    {
       
        public static int HomeStep { get; set; }
        public static async Task StartHomingSequence()
        {
            HomeStep = 5;
            try
            {
                while (!GlobalClass.g_HomingStopped && !GlobalClass.b_gHomingDone)
                    
                    //&& !token.IsCancellationRequested)
                {
                    GlobalClass.PauseHomingEvent.WaitOne();
                    switch (HomeStep)
                    {
                        case 5:
                            #region Check if pallet is present in the next conveyor and ensure the next section is in home position.
                            #region Convy1 Streamline 3

                            if (!Cylinder_config.Cylinders_List[(int)Cylinders.C1_S3_Pall_Lift_Cyl].Cylinder_Retract()) //C1_S3_Pall_Lift_Cyl_Down
                            {
                                

                                    return;

                                
                            }
                            await Logger.WriteLogasTask(Logger.LogType.Running, "HomingSequence", "Case 5", "Conveyor 1 Streamline 3 Pallet Lift Cylinder Down", "Conveyor 1 Streamline 3 Pallet Lift Cylinder Down");
                            if (!Cylinder_config.Cylinders_List[(int)Cylinders.C1_S3_Pall_Grip_Cyl].Cylinder_Retract())//C1_S3_Pall_Grip_Cyl_Unclamp
                            {
                                return;
                            }
                            await Logger.WriteLogasTask(Logger.LogType.Running, "HomingSequence", "Case 5", "Conveyor 1 Streamline 3 Grip Cylinder Unclamp", "Conveyor 1 Streamline 3 Grip Cylinder Unclamp");
                            if (!Cylinder_config.Cylinders_List[(int)Cylinders.C1_S3_Pall_Gde_Cyl].Cylinder_Retract())//C1_S3_Pall_Gde_Cyl_Home
                            {
                                return;
                            }
                            await Logger.WriteLogasTask(Logger.LogType.Running, "HomingSequence", "Case 5", "Conveyor 1 Streamline 3 Pallet Guide Cylinder Unclamp", "Conveyor 1 Streamline 3 Pallet Guide Cylinder Unclamp");
                            if (!Cylinder_config.Cylinders_List[(int)Cylinders.C1_S3_Lck_Cmt_Sld_Cyl].Cylinder_Retract())//C1_S3_Lck_Cmt_Sld_Cyl_Unclamp
                            {
                                return;
                            }
                            await Logger.WriteLogasTask(Logger.LogType.Running, "HomingSequence", "Case 5", "Conveyor 1 Streamline 3 Locking Compact Slide Cylinder Unclamp", "Conveyor 1 Streamline 3 Locking Compact Slide Cylinder Unclamp");

                            if (!Cylinder_config.Cylinders_List[(int)Cylinders.C1_S3_Stp_Cyl].Cylinder_Retract())//C1_S3_Pall_Stp_Cyl_Down
                            {
                                return;
                            }
                            await Logger.WriteLogasTask(Logger.LogType.Running, "HomingSequence", "Case 5", "Conveyor 1 Streamline 3 Pallet Stopper Cylinder Down", "Conveyor 1 Streamline 3 Pallet Stopper Cylinder Down");
                          

                            if (!ConfigGlobalClass.DI[(int)EInput.C1_Ext_Sen])
                            {
                                SeqGlobalClass.Conv1_Strm3.MoveForward(
                                   ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Conv1_Strm3].AutoSpeed,
                                   ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Conv1_Strm3].Acc,
                                   ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Conv1_Strm3].DeAcc);

                                await Logger.WriteLogasTask(Logger.LogType.Running, "HomingSequence", "Case 5", "Conveyor 1 Streamline 3 Motor Starts", "Conveyor 1 Streamline 3 Motor Starts");

                            }
                            else
                            {
                                HomeStep = 5;
                                break;
                            }
                            #region Next Case
                            HomeStep = 10;
                            #endregion
                            #endregion
                            #endregion
                            break;

                        case 10:
                            #region Convy1 Streamline 2
                            if (!Cylinder_config.Cylinders_List[(int)Cylinders.C1_S3_Stp_Cyl].Cylinder_Retract())//C1_S3_Pall_Stp_Cyl_Down
                            {
                                return;
                            }
                            await Logger.WriteLogasTask(Logger.LogType.Running, "HomingSequence", "Case 10", " Conveyor 1 Streamline 3 Pallet Stopper Cylinder Down", " Conveyor 1 Streamline 3 Pallet Stopper Cylinder Down");
                            if (!Cylinder_config.Cylinders_List[(int)Cylinders.C1_S3_Pall_Grip_Cyl].Cylinder_Retract())//C1_S3_Pall_Grip_Cyl_Unclamp
                            {
                                return;
                            }
                            await Logger.WriteLogasTask(Logger.LogType.Running, "HomingSequence", "Case 10", "Conveyor 1 Streamline 3 Pallet Grip Cylinder Unclamp", "Conveyor 1 Streamline 3 Pallet Grip Cylinder Unclamp");
                            if (!Cylinder_config.Cylinders_List[(int)Cylinders.C1_S2_Pall_Stp_Cyl].Cylinder_Retract())//C1_S2_Pall_Stp_Cyl_Down
                            {
                                return;
                            }
                             await Logger.WriteLogasTask(Logger.LogType.Running, "HomingSequence", "Case 10", " Conveyor 1 Streamline 2 Pallet Stopper Cylinder Down", " Conveyor 1 Streamline 2 Pallet Stopper Cylinder Down");
                            if (!Cylinder_config.Cylinders_List[(int)Cylinders.C1_S2_Pall_Grip_Cyl].Cylinder_Retract())//C1_S2_Pall_Grip_Cyl_Unclamp
                            {
                                return;
                            }
                            await Logger.WriteLogasTask(Logger.LogType.Running, "HomingSequence", "Case 10", "Conveyor 1 Streamline 2 Pallet Grip Cylinder Unclamp", "Conveyor 1 Streamline 2 Pallet Grip Cylinder Unclamp");

                            if (!ConfigGlobalClass.DI[(int)EInput.C1_Ext_Sen]
                                && !ConfigGlobalClass.DI[(int)EInput.C1_S3_Pall_Inp_Sen]
                                && !ConfigGlobalClass.DI[(int)EInput.C1_S3_Pall_Ent_Pres_Sen])
                            {
                                SeqGlobalClass.Conv1_Strm2.MoveForward(
                                  ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Conv1_Strm2].AutoSpeed
                                  , ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Conv1_Strm2].Acc,
                                  ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Conv1_Strm2].DeAcc);

                                await Logger.WriteLogasTask(Logger.LogType.Running, "HomingSequence", "Case 10", "Conveyor 1 Streamline 2 Motor Starts", "Conveyor 1 Streamline 2 Motor Starts");
                            }
                            else
                            {
                                HomeStep = 10;
                                break;
                            }

                            #region Next Case
                            HomeStep = 15;
                            #endregion


                            #endregion
                            break;

                        case 15:
                            #region Convy1 Streamline 1
                           
                                if (!Cylinder_config.Cylinders_List[(int)Cylinders.C1_S3_Stp_Cyl].Cylinder_Retract())//C1_S3_Pall_Stp_Cyl_Down
                                {

                                  return;
                                }
                                await Logger.WriteLogasTask(Logger.LogType.Running, "HomingSequence", "Case 15", " Conveyor 1 Streamline 3 Pallet Stopper Cylinder Down", " Conveyor 1 Streamline 3 Pallet Stopper Cylinder Down");
                                if (!Cylinder_config.Cylinders_List[(int)Cylinders.C1_S3_Pall_Grip_Cyl].Cylinder_Retract())//C1_S3_Pall_Grip_Cyl_Unclamp
                                {
                                 return;
                                }
                                await Logger.WriteLogasTask(Logger.LogType.Running, "HomingSequence", "Case 15", "Conveyor 1 Streamline 3 Pallet Grip Cylinder UnClamp", "Conveyor 1 Streamline 3 Pallet Grip Cylinder UnClamp");
                                if (!Cylinder_config.Cylinders_List[(int)Cylinders.C1_S2_Pall_Stp_Cyl].Cylinder_Retract())//C1_S2_Pall_Stp_Cyl_Down
                                {
                                return;
                                
                                }
                                await Logger.WriteLogasTask(Logger.LogType.Running, "HomingSequence","Case 15", " Conveyor 1 Streamline 2 Pallet Stopper Cylinder Down", " Conveyor 1 Streamline 2 Pallet Stopper Cylinder Down");
                                if (!Cylinder_config.Cylinders_List[(int)Cylinders.C1_S2_Pall_Grip_Cyl].Cylinder_Retract())//C1_S2_Pall_Grip_Cyl_Unclamp
                                {
                                return; 
                                }
                                await Logger.WriteLogasTask(Logger.LogType.Running, "HomingSequence", "Case 15", "Conveyor 1 Streamline 2 Pallet Grip Cylinder Unclamp", "Conveyor 1 Streamline 2 Pallet Grip Cylinder Unclamp");
                                if (!Cylinder_config.Cylinders_List[(int)Cylinders.C1_S1_Stp_Cyl].Cylinder_Retract())//C1_S1_Stp_Cyl_Down
                                {
                                return;
                                }
                                await Logger.WriteLogasTask(Logger.LogType.Running, "HomingSequence", "Case 15", "Conveyor 1 Streamline 1 Pallet Stopper Cylinder Down", "Conveyor 1 Streamline 1 Pallet Stopper Cylinder Down");
                                if (!Cylinder_config.Cylinders_List[(int)Cylinders.C1_S1_Pall_Grip_Cyl].Cylinder_Retract())//C1_S1_Pall_Grip_Cyl_Unclamp
                                {
                                return;
                                }
                                await Logger.WriteLogasTask(Logger.LogType.Running, "HomingSequence", "Case 15", "Conveyor 1 Streamline 1 Pallet Grip Cylinder Unclamp", "Conveyor 1 Streamline 1 Pallet Grip Cylinder Unclamp");

                                if (!ConfigGlobalClass.DI[(int)EInput.C1_Ext_Sen]
                                && !ConfigGlobalClass.DI[(int)EInput.C1_S3_Pall_Inp_Sen]
                                && !ConfigGlobalClass.DI[(int)EInput.C1_S3_Pall_Ent_Pres_Sen]
                                && !ConfigGlobalClass.DI[(int)EInput.C1_S2_Pall_Inp_Sen]
                                && !ConfigGlobalClass.DI[(int)EInput.C1_S2_Pall_Ent_Pres_Sen])
                                {
                                    SeqGlobalClass.Conv1_Strm1.MoveForward(
                                    ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Conv1_Strm1].AutoSpeed
                                    , ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Conv1_Strm1].Acc,
                                    ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Conv1_Strm1].DeAcc);

                                    await Logger.WriteLogasTask(Logger.LogType.Running, "HomingSequence", "Case 15", "Conveyor 1 Streamline 1 Motor Starts", "Conveyor 1 Streamline 1 Motor Starts");
                                }
                                else
                                {
                                    HomeStep = 15;
                                    break;
                                }

                                #region Next Case
                                HomeStep = 20;
                            #endregion
                            #endregion
                            break;

                        case 20:
                            #region Convy2 Streamline 3
                            if (!Cylinder_config.Cylinders_List[(int)Cylinders.C2_S3_Pall_Lift_Cyl].Cylinder_Retract())//C2_S3_Pall_Lift_Cyl_Down
                            {
                                return;
                            }
                            await Logger.WriteLogasTask(Logger.LogType.Running, "HomingSequence", "Case 20", "Conveyor 2 Streamline 3 Pallet Lift Cylinder Down", "Conveyor 2 Streamline 3 Pallet Lift Cylinder Down");
                            if (!Cylinder_config.Cylinders_List[(int)Cylinders.C2_S3_Pall_Grip_Cyl].Cylinder_Retract())//C2_S3_Pall_Grip_Cyl_Unclamp
                            {
                                return;
                            }
                            await Logger.WriteLogasTask(Logger.LogType.Running, "HomingSequence", "Case 20", "Conveyor 2 Streamline 3 Grip Cylinder Unclamp", "Conveyor 2 Streamline 3 Grip Cylinder Unclamp");
                            if (!Cylinder_config.Cylinders_List[(int)Cylinders.C2_S3_Pall_Gde_Cyl].Cylinder_Retract())//C2_S3_Pall_Gde_Cyl_Home
                            {
                                return;
                            }
                            await Logger.WriteLogasTask(Logger.LogType.Running, "HomingSequence", "Case 20", "Conveyor 2 Streamline 3 Pallet Guide Cylinder Unclamp", "Conveyor 2 Streamline 3 Pallet Guide Cylinder Unclamp");
                            if (!Cylinder_config.Cylinders_List[(int)Cylinders.C2_S3_Lck_Cmt_Sld_Cyl].Cylinder_Retract())//C2_S3_Lck_Cmt_Sld_Cyl_Unclamp
                            {
                                return;
                            }
                            await Logger.WriteLogasTask(Logger.LogType.Running, "HomingSequence", "Case 20", "Conveyor 2 Streamline 3 Locking Compact Slide Cylinder Unclamp", "Conveyor 2 Streamline 3 Locking Compact Slide Cylinder Unclamp");

                            if (!Cylinder_config.Cylinders_List[(int)Cylinders.C2_S3_Pall_Stp_Cyl].Cylinder_Retract())//C2_S3_Pall_Stp_Cyl_Down
                            {
                                return;
                            }
                            await Logger.WriteLogasTask(Logger.LogType.Running, "HomingSequence", "Case 20", "Conveyor 2 Streamline 3 Stopper Cylinder Down", "Conveyor 2 Streamline 3 Stopper Cylinder Down");


                            if (!ConfigGlobalClass.DI[(int)EInput.C2_Ext_Sen])
                            {
                                SeqGlobalClass.Conv2_Strm3.MoveForward(
                                   ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Conv2_Strm3].AutoSpeed,
                                   ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Conv2_Strm3].Acc,
                                   ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Conv2_Strm3].DeAcc);

                                await Logger.WriteLogasTask(Logger.LogType.Running, "HomingSequence", "Case 20", "Conveyor 2 Streamline 3 Motor Starts", "Conveyor 2 Streamline 3 Motor Starts");
                            }
                            else
                            {
                                HomeStep = 20;
                                break;
                            }
                            #region Next Case
                            HomeStep = 25;
                            #endregion

                            #endregion
                            break;

                        case 25:
                            #region Convy2 Streamline 2
                            

                                if (!Cylinder_config.Cylinders_List[(int)Cylinders.C2_S3_Pall_Stp_Cyl].Cylinder_Retract())//C2_S3_Pall_Stp_Cyl_Down
                                {
                                return;
                                }
                                await Logger.WriteLogasTask(Logger.LogType.Running, "HomingSequence", "Case 25", " Conveyor 2 Streamline 3 Pallet Stopper Cylinder Down", " Conveyor 2 Streamline 3 Pallet Stopper Cylinder Down");
                                if (!Cylinder_config.Cylinders_List[(int)Cylinders.C2_S3_Pall_Grip_Cyl].Cylinder_Retract())//C2_S3_Pall_Grip_Cyl_Unclamp
                                {
                                return;
                                }
                                await Logger.WriteLogasTask(Logger.LogType.Running, "HomingSequence", "Case 25", "Conveyor 2 Streamline 3 Pallet Grip Cylinder UnClamp", "Conveyor 2 Streamline 3 Pallet Grip Cylinder UnClamp");
                                if (!Cylinder_config.Cylinders_List[(int)Cylinders.C2_S2_Pall_Stp_Cyl].Cylinder_Retract())//C2_S2_Pall_Stp_Cyl_Down
                                {
                                return;
                                }
                                await Logger.WriteLogasTask(Logger.LogType.Running, "HomingSequence", "Case 25", " Conveyor 2 Streamline 2 Pallet Stopper Cylinder Down", " Conveyor 2 Streamline 2 Pallet Stopper Cylinder Down");
                                if (!Cylinder_config.Cylinders_List[(int)Cylinders.C2_S2_Pall_Grip_Cyl].Cylinder_Retract())//C2_S2_Pall_Grip_Cyl_Unclamp
                                {

                                      return;

                                }
                                await Logger.WriteLogasTask(Logger.LogType.Running, "HomingSequence", "Case 25", "Conveyor 2 Streamline 2 Pallet Grip Cylinder Unclamp", "Conveyor 2 Streamline 2 Pallet Grip Cylinder Unclamp");

                            if (!ConfigGlobalClass.DI[(int)EInput.C2_Ext_Sen]
                                && !ConfigGlobalClass.DI[(int)EInput.C2_S3_Pall_Inp_Sen]
                                && !ConfigGlobalClass.DI[(int)EInput.C2_S3_Pall_Ent_Pres_Sen])
                            {
                                SeqGlobalClass.Conv2_Strm3.MoveForward(
                                ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Conv2_Strm3].AutoSpeed
                                , ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Conv2_Strm3].Acc,
                                ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Conv2_Strm3].DeAcc);
                              
                                await Logger.WriteLogasTask(Logger.LogType.Running, "HomingSequence", "Case 25", "Conveyor 2 Streamline 3 Motor Starts", "Conveyor 2 Streamline 3 Motor Starts");
                               
                            }
                            else
                            {
                                HomeStep = 25;
                                break;
                            }
                            #region Next Case
                            HomeStep = 30;
                            #endregion

                            #endregion
                            break;

                        case 30:
                            #region Convy2 Streamline 1
                            
                                if (!Cylinder_config.Cylinders_List[(int)Cylinders.C2_S3_Pall_Stp_Cyl].Cylinder_Retract())//C2_S3_Pall_Stp_Cyl_Down
                                {
                                return;
                                }
                                await Logger.WriteLogasTask(Logger.LogType.Running, "HomingSequence", "Case 30", " Conveyor 2 Streamline 3 Pallet Stopper Cylinder Down", " Conveyor 2 Streamline 3 Pallet Stopper Cylinder Down");
                                if (!Cylinder_config.Cylinders_List[(int)Cylinders.C2_S3_Pall_Grip_Cyl].Cylinder_Retract())//C2_S3_Pall_Grip_Cyl_Unclamp
                                {
                                return;
                                }
                                await Logger.WriteLogasTask(Logger.LogType.Running, "HomingSequence", "Case 30", "Conveyor 2 Streamline 3 Pallet Grip Cylinder Unclamp", "Conveyor 2 Streamline 3 Pallet Grip Cylinder Unclamp");
                                if (!Cylinder_config.Cylinders_List[(int)Cylinders.C2_S2_Pall_Stp_Cyl].Cylinder_Retract())//C2_S2_Pall_Stp_Cyl_Down
                                {
                                return;
                                }
                                await Logger.WriteLogasTask(Logger.LogType.Running, "HomingSequence", "Case 30", " Conveyor 2 Streamline 2 Pallet Stopper Cylinder Down", " Conveyor 2 Streamline 2 Pallet Stopper Cylinder Down");
                                if (!Cylinder_config.Cylinders_List[(int)Cylinders.C2_S2_Pall_Grip_Cyl].Cylinder_Retract())//C2_S2_Pall_Grip_Cyl_Unclamp
                                {
                                return;
                                }
                                await Logger.WriteLogasTask(Logger.LogType.Running, "HomingSequence", "Case 30", "Conveyor 2 Streamline 2 Pallet Grip Cylinder Unclamp", "Conveyor 2 Streamline 2 Pallet Grip Cylinder Unclamp");
                            if (!Cylinder_config.Cylinders_List[(int)Cylinders.C2_S1_Stp_Cyl].Cylinder_Retract())//C2_S1_Stp_Cyl_Down
                            {
                                return;
                            }
                            await Logger.WriteLogasTask(Logger.LogType.Running, "HomingSequence", "Case 30", "Conveyor 2 Streamline 1 Pallet Stopper Cylinder Down", "Conveyor 2 Streamline 1 Pallet Stopper Cylinder Down");
                            if (!Cylinder_config.Cylinders_List[(int)Cylinders.C2_S1_Pall_Grip_Cyl].Cylinder_Retract())//C2_S1_Pall_Grip_Cyl_Unclamp
                            {
                                return;
                            }
                            await Logger.WriteLogasTask(Logger.LogType.Running, "HomingSequence", "Case 30", "Conveyor 2 Streamline 1 Pallet Grip Cylinder Unclamp", "Conveyor 2 Streamline 1 Pallet Grip Cylinder Unclamps");
                            //GlobalVariable.LogSequence("Homing Sequence", "Step 10", "Conveyor 2 Streamline 1 Stopper Cylinder Down", "");
                            if (!ConfigGlobalClass.DI[(int)EInput.C2_Ext_Sen]
                            && !ConfigGlobalClass.DI[(int)EInput.C2_S3_Pall_Inp_Sen]
                            && !ConfigGlobalClass.DI[(int)EInput.C2_S3_Pall_Ent_Pres_Sen]
                            && !ConfigGlobalClass.DI[(int)EInput.C2_S2_Pall_Inp_Sen]
                            && !ConfigGlobalClass.DI[(int)EInput.C2_S2_Pall_Ent_Pres_Sen])
                            {
                                SeqGlobalClass.Conv2_Strm1.MoveForward(
                                ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Conv2_Strm1].AutoSpeed,
                                ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Conv2_Strm1].Acc,
                                ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Conv2_Strm1].DeAcc);
                                await Logger.WriteLogasTask(Logger.LogType.Running, "HomingSequence", "Case 30", "Conveyor 2 Streamline 1 Motor Starts", "Conveyor 2 Streamline 1 Motor Starts");
                            }
                            else
                            {
                                HomeStep = 30;
                                break;
                            }
                            //GlobalVariable.LogSequence("Homing Sequence", "Step 10", "Conveyor 2 Streamline 1 Motor Starts", "");

                            #region Next Case
                            HomeStep = 35;
                            #endregion

                            #endregion
                            break;

                        case 35:

                            #region Shuttling Conveyor

                            

                            if (ConfigGlobalClass.DI[(int)EInput.SC_Pall_Inp_Sen])
                            {
                                SeqGlobalClass.Shuttling_Servo.Move_Abs(SeqGlobalClass.Receipe_Shuttle[1],
                                    ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Shuttling_Stepper].AutoSpeed
                                    , ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Shuttling_Stepper].Acc,
                                    ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Shuttling_Stepper].DeAcc, 5000);


                                if (!Cylinder_config.Cylinders_List[(int)Cylinders.SC_Pall_Stp_Cyl].Cylinder_Retract())
                                {
                                    break;
                                }
                                await Logger.WriteLogasTask(Logger.LogType.Running, "HomingSequence", "Case 35", "Shuttling Conveyor Pallet Stopper Cylinder Down", "Shuttling Conveyor Pallet Stopper Cylinder Down");
                                //  GlobalVariable.LogSequence("Homing Sequence", "Step 10", "Shuttling Conveyor Stopper Cylinder Down", "");

                                SeqGlobalClass.Shuttling_Stepper.MoveForward(
                                    ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Shuttling_Stepper].AutoSpeed
                                    , ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Shuttling_Stepper].Acc,
                                    ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Shuttling_Stepper].DeAcc);

                                await Logger.WriteLogasTask(Logger.LogType.Running, "HomingSequence", "Case 35", "Shuttling Conveyor Motor Starts", "Shuttling Conveyor Motor Starts");
                                //GlobalVariable.LogSequence("Homing Sequence", "Step 10", "Shuttling Conveyor Motor Starts", "");
                            }

                            if (!ConfigGlobalClass.DI[(int)EInput.SC_Pall_Inp_Sen])
                            {
                                if (!Cylinder_config.Cylinders_List[(int)Cylinders.SC_Pall_Stp_Cyl].Cylinder_Extend())
                                {
                                    break;
                                    
                                }
                                SeqGlobalClass.Shuttling_Stepper.Stop();
                            }

                            if (!SeqGlobalClass.Shuttling_Servo.Homing(HomeDir.NegDir))
                            {
                                if (SeqGlobalClass.Shuttling_Servo.Set_Home_Vel(
                                    ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Shuttling_Servo].HomingSpeed,
                                        ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Shuttling_Servo].Acc,
                                        ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Shuttling_Servo].DeAcc))
                                {
                                    if (!SeqGlobalClass.Shuttling_Servo.Homing(HomeDir.NegDir))
                                    {
                                        //Alarm
                                        break;
                                    }
                                    await Logger.WriteLogasTask(Logger.LogType.Running, "HomingSequence", "Case 35", "Shuttlling Conveyor Moving to Homing", "Shuttlling Conveyor Moving to Homing");
                                }
                            }


                            await Logger.WriteLogasTask(Logger.LogType.Running, "HomingSequence", "", "", "");

                            #region Next Case
                            HomeStep = 45;
                            #endregion

                            #endregion
                            break;

                        case 45:
                            #region Convy1 Cylinders Up

                            if (!Cylinder_config.Cylinders_List[(int)Cylinders.C1_S3_Stp_Cyl].Cylinder_Extend())//C1_S3_Pall_Stp_Cyl_Up
                            {
                                return;
                            }
                            await Logger.WriteLogasTask(Logger.LogType.Running, "HomingSequence", "Case 45", " Conveyor 1 Streamline 3 Pallet Stopper Cylinder Up", " Conveyor 1 Streamline 3 Pallet Stopper Cylinder Up");
                            
                            
                            //if (!Cylinder_config.Cylinders_List[(int)Cylinders.C1_S3_Pall_Grip_Cyl].Cylinder_Extend())
                            //{
                            //    if (!ConfigGlobalClass.DI[(int)EInput.C1_S3_Pall_Grip_Cyl_Clamp])
                            //    {
                            //        //Alarm
                            //        break;
                            //    }
                            //}
                            //await Logger.WriteLogasTask(Logger.LogType.Running, "HomingSequence", "", "", "");
                            if (!Cylinder_config.Cylinders_List[(int)Cylinders.C1_S2_Pall_Stp_Cyl].Cylinder_Extend())//C1_S3_Pall_Stp_Cyl_Up
                            {
                                return;
                            }
                            await Logger.WriteLogasTask(Logger.LogType.Running, "HomingSequence", "Case 45", " Conveyor 1 Streamline 2 Pallet Stopper Cylinder Up", " Conveyor 1 Streamline 2 Pallet Stopper Cylinder Up");
                            //if (!Cylinder_config.Cylinders_List[(int)Cylinders.C1_S2_Pall_Grip_Cyl].Cylinder_Extend())
                            //{
                            //    if (!ConfigGlobalClass.DI[(int)EInput.C1_S2_Pall_Grip_Cyl_Clamp])
                            //    {
                            //        //Alarm
                            //        break;
                            //    }
                            //}
                            if (!Cylinder_config.Cylinders_List[(int)Cylinders.C1_S1_Stp_Cyl].Cylinder_Extend())//C1_S1_Stp_Cyl_Up
                            {
                                return;
                            }
                            await Logger.WriteLogasTask(Logger.LogType.Running, "HomingSequence", "Case 45", "Conveyor1 Streamline 1 Pallet Stopper Cylinder Up", "Conveyor1 Streamline 1 Pallet Stopper Cylinder Up");
                            //if (!Cylinder_config.Cylinders_List[(int)Cylinders.C1_S1_Pall_Grip_Cyl].Cylinder_Extend())
                            //{
                            //    if (!ConfigGlobalClass.DI[(int)EInput.C1_S1_Pall_Grip_Cyl_Clamp])
                            //    {
                            //        //Alarm
                            //        break;
                            //    }
                            //}
                            //await Logger.WriteLogasTask(Logger.LogType.Running, "HomingSequence", "", "", "");

                            #region Next Case
                            HomeStep = 50;
                            #endregion

                            #endregion
                            break;

                        case 50:
                            #region Convy2 Cylinders Up
                            if (!Cylinder_config.Cylinders_List[(int)Cylinders.C2_S3_Pall_Stp_Cyl].Cylinder_Extend())//C2_S3_Pall_Stp_Cyl_Up
                            {
                                return;
                            }
                            await Logger.WriteLogasTask(Logger.LogType.Running, "HomingSequence", "Case 50", " Conveyor 2 Streamline 3 Pallet Stopper Cylinder Up", " Conveyor 2 Streamline 3 Pallet Stopper Cylinder Up");
                            //if (!Cylinder_config.Cylinders_List[(int)Cylinders.C2_S3_Pall_Grip_Cyl].Cylinder_Extend())
                            //{
                            //    if (!ConfigGlobalClass.DI[(int)EInput.C2_S3_Pall_Grip_Cyl_Clamp])
                            //    {
                            //        //Alarm
                            //        break;
                            //    }
                            //}
                            //await Logger.WriteLogasTask(Logger.LogType.Running, "HomingSequence", "", "", "");
                            if (!Cylinder_config.Cylinders_List[(int)Cylinders.C2_S2_Pall_Stp_Cyl].Cylinder_Extend())//C2_S2_Pall_Stp_Cyl_Up
                            {
                                return;
                            }
                            await Logger.WriteLogasTask(Logger.LogType.Running, "HomingSequence", "Case 50", " Conveyor 2 Streamline 2 Pallet Stopper Cylinder Up", " Conveyor 2 Streamline 2 Pallet Stopper Cylinder Up");
                            //if (!Cylinder_config.Cylinders_List[(int)Cylinders.C2_S2_Pall_Grip_Cyl].Cylinder_Extend())
                            //{
                            //    if (!ConfigGlobalClass.DI[(int)EInput.C2_S2_Pall_Grip_Cyl_Clamp])
                            //    {
                            //        //Alarm
                            //        break;
                            //    }
                            //}
                            //await Logger.WriteLogasTask(Logger.LogType.Running, "HomingSequence", "", "", "");
                            if (!Cylinder_config.Cylinders_List[(int)Cylinders.C2_S1_Stp_Cyl].Cylinder_Extend())//C2_S1_Stp_Cyl_Up
                            {
                                return;
                            }
                            await Logger.WriteLogasTask(Logger.LogType.Running, "HomingSequence", "Case 50", " Conveyor 2 Streamline 1 Pallet Stopper Cylinder Up", " Conveyor 2 Streamline 1s Pallet Stopper Cylinder Up");
                            //if (!Cylinder_config.Cylinders_List[(int)Cylinders.C2_S1_Pall_Grip_Cyl].Cylinder_Extend())
                            //{
                            //    if (!ConfigGlobalClass.DI[(int)EInput.C2_S1_Pall_Grip_Cyl_Clamp])
                            //    {
                            //        //Alarm
                            //        break;
                            //    }
                            //}
                            //await Logger.WriteLogasTask(Logger.LogType.Running, "HomingSequence", "", "", "");

                            #region Next Case
                            HomeStep = 55;
                            #endregion

                            #endregion
                            break;
                      
                        case 55:
                            await Task.Delay(5000);

                            #region Stop All the Conveyors
                            SeqGlobalClass.Conv1_Strm1.Stop();
                            SeqGlobalClass.Conv1_Strm2.Stop();
                            SeqGlobalClass.Conv1_Strm3.Stop();
                            SeqGlobalClass.Conv2_Strm1.Stop();
                            SeqGlobalClass.Conv2_Strm2.Stop();
                            SeqGlobalClass.Conv2_Strm3.Stop();
                            #endregion

                            #region Next Case
                            HomeStep = 60;
                            #endregion
                            break;
                       
                        case 60:
                            #region Conveyor 1 Streamline 1
                            if (ConfigGlobalClass.DI[(int)EInput.C1_S1_Pall_Lift_Cyl_Up])
                            {
                                if (!Cylinder_config.Cylinders_List[(int)Cylinders.C1_S1_Pall_Lift_Cyl].Cylinder_Retract())//C1_S1_Pall_Lift_Cyl_Down
                                {
                                    return;
                                }
                                await Logger.WriteLogasTask(Logger.LogType.Running, "HomingSequence", "Case 60", "Conveyor 1 Streamline 1 Pallet Lift Cylinder Down", "Conveyor 1 Streamline 1 Pallet Lift Cylinder Down");

                            }

                            if (!Cylinder_config.Cylinders_List[(int)Cylinders.C1_S1_Pall_Grip_Cyl].Cylinder_Retract())//C1_S1_Pall_Grip_Cyl_Unclamp
                            {
                                return;

                            }
                            await Logger.WriteLogasTask(Logger.LogType.Running, "HomingSequence", "Case 60", "Conveyor 1 Streamline 1 Pallet Grip Cylinder Unclamp", "Conveyor 1 Streamline 1 Pallet Grip Cylinder Unclamp");

                            if (!Cylinder_config.Cylinders_List[(int)Cylinders.C1_S1_Lgt_Prc_Sld_Tbl_Cyl].Cylinder_Retract())//C1_S1_Lgt_Prc_Sld_Tbl_Cyl_Home
                            {
                                return;
                            }
                                await Logger.WriteLogasTask(Logger.LogType.Running, "HomingSequence", "Case 60", "Conveyor 1 Streamline 1 Light Precision Slide Table Cylinder Home", "Conveyor 1 Streamline 1 Light Precision Slide Table Cylinder Home");



                            #region Next Case
                            HomeStep = 65;
                            #endregion

                            #endregion
                            break;
                       
                        case 65:
                            #region Conveyor 1 Streamline 2
                            if (ConfigGlobalClass.DI[(int)EInput.C1_S2_Pall_Lift_Cyl_Up])
                            {
                                if (!Cylinder_config.Cylinders_List[(int)Cylinders.C1_S2_Pall_Lift_Cyl].Cylinder_Retract())//C1_S2_Pall_Lift_Cyl_Down
                                {
                                    return;
                                }
                                    await Logger.WriteLogasTask(Logger.LogType.Running, "HomingSequence", "Case 65", "Conveyor 1 Streamline 2 Pallet Lift Cylinder Down", "Conveyor 1 Streamline 2 Pallet Lift Cylinder Down");
                            }

                            if (!Cylinder_config.Cylinders_List[(int)Cylinders.C1_S2_Pall_Grip_Cyl].Cylinder_Retract())//C1_S2_Pall_Grip_Cyl_Unclamp
                            {
                                return;
                            }
                                await Logger.WriteLogasTask(Logger.LogType.Running, "HomingSequence", "Case 65", "Conveyor 1 Streamline 2 Pallet Grip Cylinder Unclamp", "Conveyor 1 Streamline 2 Pallet Grip Cylinder Unclamp");

                            if (!SeqGlobalClass.Pressing_Z1axis_Servo.Homing(Advantech.Motion.HomeDir.NegDir))
                            {
                                if (SeqGlobalClass.Pressing_Z1axis_Servo.Set_Home_Vel(
                                               ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Pressing_Z1axis_Servo].HomingSpeed,
                                               ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Pressing_Z1axis_Servo].Acc,
                                               ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Pressing_Z1axis_Servo].DeAcc))
                                {
                                    if (!SeqGlobalClass.Pressing_Z1axis_Servo.Homing(Advantech.Motion.HomeDir.NegDir))
                                    {
                                        //alarm
                                        break;
                                    }
                                    await Logger.WriteLogasTask(Logger.LogType.Running, "HomingSequence", "Case 65", "Pressing Servo Z1 Axis Moved To Homing", "Pressing Servo Z1 Axis Moved To Homing");
                                    // GlobalVariable.LogSequence("Homing Sequence", "Step 30", "Conveyor 1 Pressing Module Moves up", "");
                                }
                            }

                            #region Next Case
                            HomeStep = 70;
                            #endregion

                            #endregion
                            break;
                        
                        case 70:
                            #region Conveyor 1 Streamline 3
                            if (ConfigGlobalClass.DI[(int)EInput.C1_S3_Pall_Lift_Cyl_Up])
                            {
                                if (!Cylinder_config.Cylinders_List[(int)Cylinders.C1_S3_Pall_Lift_Cyl].Cylinder_Retract())//C1_S3_Pall_Lift_Cyl_Down
                                {
                                    return;
                                }
                                    await Logger.WriteLogasTask(Logger.LogType.Running, "HomingSequence", "Case 70", " Conveyor 1 Streamline 3 Pallet Lift Cylinder Down", " Conveyor 1 Streamline 3 Pallet Lift Cylinder Down");
                                
                            }

                            if (!Cylinder_config.Cylinders_List[(int)Cylinders.C1_S3_Pall_Grip_Cyl].Cylinder_Retract())//C1_S3_Pall_Grip_Cyl_Unclamp
                            {
                                return;
                            }
                                await Logger.WriteLogasTask(Logger.LogType.Running, "HomingSequence", "Case 70", "Conveyor 1 Streamline 3 Pallet Grip Cylinder Unclamp", "Conveyor 1 Streamline 3 Pallet Grip Cylinder Unclamp");

                            if (!SeqGlobalClass.XTH_Inspection_Xaxis_Servo.Homing(HomeDir.NegDir))
                            {
                                if (SeqGlobalClass.XTH_Inspection_Xaxis_Servo.Set_Home_Vel(
                                           ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.XTH_Inspection_Xaxis_Servo].HomingSpeed,
                                           ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.XTH_Inspection_Xaxis_Servo].Acc,
                                           ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.XTH_Inspection_Xaxis_Servo].DeAcc))
                                {
                                    if (!SeqGlobalClass.XTH_Inspection_Xaxis_Servo.Homing(Advantech.Motion.HomeDir.NegDir))
                                    {
                                        //alarm
                                        break;
                                    }
                                    await Logger.WriteLogasTask(Logger.LogType.Running, "HomingSequence", "Case 70", "XTH_Inspection X_Axis Servo Moved to Homing", "XTH_Inspection X_Axis Servo Moved to Homing");
                                    // GlobalVariable.LogSequence("Homing Sequence", "Step 40", "Conveyor 1 FTH Inspection Servo X in Homing Position", "");
                                }
                            }

                            if (!SeqGlobalClass.XTH_Inspection_Yaxis_Servo.Homing(HomeDir.NegDir))
                            {
                                if (SeqGlobalClass.XTH_Inspection_Yaxis_Servo.Set_Home_Vel(
                                           ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.XTH_Inspection_Yaxis_Servo].HomingSpeed,
                                           ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.XTH_Inspection_Yaxis_Servo].Acc,
                                           ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.XTH_Inspection_Yaxis_Servo].DeAcc))
                                {
                                    if (!SeqGlobalClass.XTH_Inspection_Yaxis_Servo.Homing(HomeDir.NegDir))
                                    {
                                        //alarm
                                        break;
                                    }
                                    await Logger.WriteLogasTask(Logger.LogType.Running, "HomingSequence", "Case 70", "XTH_Inspection Y_Axis Servo Moved to Homing", "XTH_Inspection Y_Axis Servo Moved to Homing");
                                }
                            }


                            #region Next Case
                            HomeStep = 75;
                            #endregion

                            #endregion
                            break;
                        
                        case 75:
                            #region CCD Homing
                            #region Next Case
                            HomeStep = 80;
                            #endregion
                            #endregion
                            break;
                        
                        case 80:
                            #region Peel-off Module
                            if (!Cylinder_config.Cylinders_List[(int)Cylinders.Peel_Off_Cyl].Cylinder_Retract())//Peel_Off_Cyl_Unclamp
                            {
                                return;
                            }
                                await Logger.WriteLogasTask(Logger.LogType.Running, "HomingSequence", "Case 80", "Peel off Cylinder Unclamp", "Peel off Cylinder Unclamp");
                            

                            if (!SeqGlobalClass.PeelOff_Servo.Homing(HomeDir.NegDir))
                            {
                                if (SeqGlobalClass.PeelOff_Servo.Set_Home_Vel(
                                           ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.PeelOff_Servo].HomingSpeed,
                                           ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.PeelOff_Servo].Acc,
                                           ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.PeelOff_Servo].DeAcc))
                                {
                                    if (!SeqGlobalClass.PeelOff_Servo.Homing(HomeDir.NegDir))
                                    {
                                        //alarm
                                        break;
                                    }
                                    await Logger.WriteLogasTask(Logger.LogType.Running, "HomingSequence", "Case 80", "Peel off Servo Moved to Homing", "Peel off Servo Moved to Homing");
                                    // GlobalVariable.LogSequence("Homing Sequence", "Step 60", "Conveyor 1 Peel off Servo in Homing Position", "");
                                }
                            }

                            #region Next Case
                            HomeStep = 85;
                            #endregion
                            #endregion
                            break;
                      
                        case 85:
                            #region Robot Homing

                            #region Next Case
                            HomeStep = 90;
                            #endregion

                            #endregion
                            break;
                        
                        case 90:
                            #region XTH Gantry Homing

                            if (ConfigGlobalClass.DI[(int)EInput.Vcm_Gen_XTH_Pick_Suc_Fb])
                            {
                                SeqGlobalClass.XTH_P_P_Xaxis_Servo.Move_Abs(10,
                                    ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.XTH_P_P_Xaxis_Servo].HomingSpeed,
                                    ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.XTH_P_P_Xaxis_Servo].Acc,
                                    ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.XTH_P_P_Xaxis_Servo].DeAcc, 5000);
                            }

                            if (!Cylinder_config.Cylinders_List[(int)Cylinders.XTH_Lft_Cyl].Cylinder_Retract())//XTH_Lft_Cyl_Down
                            {
                                return;
                            }
                                await Logger.WriteLogasTask(Logger.LogType.Running, "HomingSequence", "Case 90", "XTH  Lifter cylinder Down", "FTH  Lifter cylinder Down");

                            if (!ConfigGlobalClass.DIDO.WriteOPS(false, (int)EOutput.Vcm_Gen_XTH_Pick_Vacc_Suc_On))//Vcm_Gen_XTH_Pick_Suc_Fb
                            {
                                return;
                            }
                            await Logger.WriteLogasTask(Logger.LogType.Running, "HomingSequence", "Case 90", "Vacuum Generator-FTH Pick Suction Feedback OFF", "Vacuum Generator-FTH Pick Suction Feedback ON");
                            if (!Cylinder_config.Cylinders_List[(int)Cylinders.XTH_Lft_Cyl].Cylinder_Extend())//XTH_Lft_Cyl_Up
                            {
                                return;
                            }
                                await Logger.WriteLogasTask(Logger.LogType.Running, "HomingSequence", "Case 90", "XTH  Lifter Cylinder UP", "XTH  Lifter Cylinder UP");
                             


                            if (!SeqGlobalClass.XTH_P_P_Xaxis_Servo.Homing(HomeDir.NegDir))
                            {
                                if (SeqGlobalClass.XTH_P_P_Xaxis_Servo.Set_Home_Vel(ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.XTH_P_P_Xaxis_Servo].HomingSpeed,
                                ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.XTH_P_P_Xaxis_Servo].Acc,
                                ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.XTH_P_P_Xaxis_Servo].DeAcc))
                                {
                                    if (!SeqGlobalClass.XTH_P_P_Xaxis_Servo.Homing(HomeDir.NegDir))
                                    {
                                        //alarm
                                        break;
                                    }
                                    await Logger.WriteLogasTask(Logger.LogType.Running, "HomingSequence", "Case 90", "XTH_P_P_X_Axis Servo Moved to Homing", "XTH_P_P_X_Axis Servo Moved to Homing");
                                }
                            }
                            #region Next Case
                            HomeStep = 95;
                            #endregion
                            #endregion
                            break;
                        case 95:
                            #region XTH Tray Lifter Homing

                            if (!Cylinder_config.Cylinders_List[(int)Cylinders.XTH_Lck_Cyl_1].Cylinder_Retract())//XTH_Lck_Cyl_1_Unclamp
                            {
                                return;
                            }
                            await Logger.WriteLogasTask(Logger.LogType.Running, "HomingSequence", "Case 95", "XTH Locking cylinder 1 Unclamp", "XTH Locking Cylinder 1 Unclamp");
                            if (!Cylinder_config.Cylinders_List[(int)Cylinders.XTH_Lck_Cyl_2].Cylinder_Retract())
                            {
                                return;
                            }
                            await Logger.WriteLogasTask(Logger.LogType.Running, "HomingSequence", "Case 95", "FTH Locking cylinder 2 Unclamp", "FTH Locking cylinder 2 Unclamp");

                            while (!SeqGlobalClass.Lifter_Stepper1.NegativeLimitReached)
                            {
                                if (SeqGlobalClass.Lifter_Stepper1.MoveForward(ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Lifter_Stepper1].AutoSpeed,
                                ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Lifter_Stepper1].Acc,
                                ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Lifter_Stepper1].DeAcc))
                                {
                                    if (SeqGlobalClass.Lifter_Stepper1.NegativeLimitReached)
                                    {
                                        SeqGlobalClass.Lifter_Stepper1.Stop();
                                        await Logger.WriteLogasTask(Logger.LogType.Running, "HomingSequence", "Case 95", "Lifter Stepper 1 Motor Starts", "Lifter Stepper 1 Motor Starts");
                                        //GlobalVariable.LogSequence("Homing Sequence", "Step 90", "FTH Lifting Stepper 1 -ve Limit Reached");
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
                                        await Logger.WriteLogasTask(Logger.LogType.Running, "HomingSequence", "Case 95", "Lifter Stepper 2 Motor Starts", "Lifter Stepper 2 Motor Starts");
                                        //  GlobalVariable.LogSequence("Homing Sequence", "Step 90", "FTH Lifting Stepper 2 -ve Limit Reached");
                                    }
                                }
                            }

                            #region Next Case
                            HomeStep = 100;
                            #endregion


                            #endregion
                            break;
                        
                        case 100:
                            #region Conveyor 2 Streamline 1
                            if (ConfigGlobalClass.DI[(int)EInput.C2_S1_Pall_Lift_Cyl_Up])
                            {
                                if (!Cylinder_config.Cylinders_List[(int)Cylinders.C2_S1_Pall_Lift_Cyl].Cylinder_Retract())//C2_S1_Pall_Lift_Cyl_Down
                                {
                                    return;
                                }
                                await Logger.WriteLogasTask(Logger.LogType.Running, "HomingSequence", "Case 100", "Conveyor 2 Streamline 1 Pallet Lift Cylinder Down", "Conveyor 2 Streamline 1 Pallet Lift Cylinder Down");
                            }

                            if (!Cylinder_config.Cylinders_List[(int)Cylinders.C2_S1_Pall_Grip_Cyl].Cylinder_Retract())//C2_S1_Pall_Grip_Cyl_Unclamp
                            {
                                return;
                            }
                            await Logger.WriteLogasTask(Logger.LogType.Running, "HomingSequence", "Case 100", "Conveyor 2 Streamline 1 Pallet Grip Cylinder Unclamp", "Conveyor 2 Streamline 1 Pallet Grip Cylinder Unclamp");
                            //Need to check cylinder name
                            //if (!Cylinder_config.Cylinders_List[(int)Cylinder_config.Cylinders.C1_S1_Lgt_Prc_Sld_Tbl_Cyl].Cylinder_Retract())
                            //{
                            //    if (!GlobalVariable.DIDO.WriteOPS(true, (int)DIDO.EInput.C1_S1_Lgt_Prc_Sld_Tbl_Cyl_Home))
                            //    {
                            //        //Alarm
                            //        break;
                            //    }
                            //    GlobalVariable.LogSequence("Homing Sequence", "Step 100", "Conveyor 2 Streamline 2 Light Masking Cylinder Down", "");
                            //}
                            #region Next Case
                            HomeStep = 110;
                            #endregion

                            #endregion
                            break;
                        
                        case 110:
                            #region Conveyor 2 Streamline 2
                            if (ConfigGlobalClass.DI[(int)EInput.C2_S2_Pall_Lift_Cyl_Up])
                            {
                                if (!Cylinder_config.Cylinders_List[(int)Cylinders.C2_S2_Pall_Lift_Cyl].Cylinder_Retract())//C2_S2_Pall_Lift_Cyl_Down
                                {
                                    return;
                                }
                                await Logger.WriteLogasTask(Logger.LogType.Running, "HomingSequence", "Case 110", "Conveyor 2 Streamline 2 Pallet Lift Cylinder Down", "Conveyor 2 Streamline 2 Pallet Lift Cylinder Down");
                            }

                            if (!Cylinder_config.Cylinders_List[(int)Cylinders.C2_S2_Pall_Grip_Cyl].Cylinder_Retract())//C2_S2_Pall_Grip_Cyl_Unclamp
                            {
                                return;
                            }
                            await Logger.WriteLogasTask(Logger.LogType.Running, "HomingSequence", "Case 110", "Conveyor 2 Streamline 2 Pallet Grip Cylinder Unclamp", "Conveyor 2 Streamline 2 Pallet Grip Cylinder Unclamp");
                            if (!SeqGlobalClass.Pressing_Z2axis_Servo.Homing(HomeDir.NegDir))
                            {
                                if (SeqGlobalClass.Pressing_Z2axis_Servo.Set_Home_Vel(
                                               ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Pressing_Z2axis_Servo].HomingSpeed,
                                               ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Pressing_Z2axis_Servo].Acc,
                                               ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Pressing_Z2axis_Servo].DeAcc))
                                {
                                    if (!SeqGlobalClass.Pressing_Z2axis_Servo.Homing(HomeDir.NegDir))
                                    {
                                        //alarm
                                        break;
                                    }
                                }
                                await Logger.WriteLogasTask(Logger.LogType.Running, "HomingSequence", "Case 110", "Conveyor 2 Pressing Module Moves to Homing", "Conveyor 2 Pressing Module Moves to Homing");
                            }

                            #region Next Case
                            HomeStep = 120;
                            #endregion

                            #endregion
                            break;
                        
                        case 120:
                            #region Conveyor 2 Streamline 3
                            if (ConfigGlobalClass.DI[(int)EInput.C2_S3_Pall_Lift_Cyl_Up])
                            {
                                if (!Cylinder_config.Cylinders_List[(int)Cylinders.C2_S3_Pall_Lift_Cyl].Cylinder_Retract())//C2_S3_Pall_Lift_Cyl_Down
                                {
                                    return;
                                }
                                await Logger.WriteLogasTask(Logger.LogType.Running, "HomingSequence", "Case 120", "Conveyor 2 Streamline 3 Lifting Cylinder Down", "Conveyor 2 Streamline 3 Lifting Cylinder Down");
                            }

                            if (!Cylinder_config.Cylinders_List[(int)Cylinders.C2_S3_Pall_Grip_Cyl].Cylinder_Retract())//C2_S3_Pall_Grip_Cyl_Unclamp
                            {
                                return;
                            }
                            await Logger.WriteLogasTask(Logger.LogType.Running, "HomingSequence", "Case 120", "Conveyor 2 Streamline 3 Pallet Grip Cylinder Unclamp", "Conveyor 2 Streamline 3 Pallet Grip Cylinder Unclamp");
                            GlobalClass.b_gHomingDone = true;

                            #endregion
                            break;
                        
                        default:
                            break;
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "HomingSequence", "TimerMethod", "Exception Error", ex.ToString());
                //throw;
            }
        }
    }
}
