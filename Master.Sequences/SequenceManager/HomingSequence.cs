using Advantech.Motion;
using CardDLL;
using ExceptionLib;
using Master.Configuration;
using Master.SharedUtilities;
using Program;
using ServoFunctions.Interface;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Master.AutoSequences
{
    public class HomingSequence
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
                    //if(!ConfigGlobalClass.DI[(int)EInput.C1_Ext_Sen])
                    //{

                    //}
                    GlobalClass.PauseHomingEvent.WaitOne();
                    switch (HomeStep)
                    {
                        case 5:
                            #region Convy1 Streamline 3

                            SeqGlobalClass.Shuttling_Stepper.MoveForward(
                                  ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Shuttling_Stepper].AutoSpeed,
                                  ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Shuttling_Stepper].Acc,
                                  ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Shuttling_Stepper].DeAcc);

                            SeqGlobalClass.Shuttling_Stepper.Stop();

                            SeqGlobalClass.Shuttling_Servo.ManulHoming(HomeDir.PosiDir);

                            SeqGlobalClass.Shuttling_Servo.Stop();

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
                                SeqGlobalClass.Conv1_Strm3.MoveForward(
                                  ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Conv1_Strm3].AutoSpeed,
                                  ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Conv1_Strm3].Acc,
                                  ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Conv1_Strm3].DeAcc);
                                //HomeStep = 5;
                                //break;
                            }
                            #region Next Case
                            HomeStep = 10;
                            #endregion
                           
                            #endregion
                            break;
                        case 10:
                            #region Convy1 Streamline 2
                           // if (!Cylinder_config.Cylinders_List[(int)Cylinders.C1_S2_Pall_Lift_Cyl].Cylinder_Retract())//C1_S2_Pall_Lift_Cyl_Down
                            //{
                            //    return;
                            //}
                            // await Logger.WriteLogasTask(Logger.LogType.Running, "HomingSequence", "Case 10", " Conveyor 1 Streamline 3 Pallet Stopper Cylinder Down", " Conveyor 1 Streamline 3 Pallet Stopper Cylinder Down");

                            if (!Cylinder_config.Cylinders_List[(int)Cylinders.C1_S2_Pall_Grip_Cyl].Cylinder_Retract())//C1_S3_Pall_Grip_Cyl_Unclamp
                            {
                                return;
                            }
                            await Logger.WriteLogasTask(Logger.LogType.Running, "HomingSequence", "Case 10", "Conveyor 1 Streamline 3 Pallet Grip Cylinder Unclamp", "Conveyor 1 Streamline 3 Pallet Grip Cylinder Unclamp");
                            if (!Cylinder_config.Cylinders_List[(int)Cylinders.C1_S2_Pall_Gde_Cyl].Cylinder_Retract())//C1_S2_Pall_Stp_Cyl_Down
                            {
                                return;
                            }
                            await Logger.WriteLogasTask(Logger.LogType.Running, "HomingSequence", "Case 10", " Conveyor 1 Streamline 2 Pallet Stopper Cylinder Down", " Conveyor 1 Streamline 2 Pallet Stopper Cylinder Down");
                            if (!Cylinder_config.Cylinders_List[(int)Cylinders.C1_S2_Lck_Cmt_Sld_Cyl].Cylinder_Retract())//C1_S2_Pall_Grip_Cyl_Unclamp
                            {
                                return;
                            }
                            await Logger.WriteLogasTask(Logger.LogType.Running, "HomingSequence", "Case 10", "Conveyor 1 Streamline 2 Pallet Grip Cylinder Unclamp", "Conveyor 1 Streamline 2 Pallet Grip Cylinder Unclamp");
                            if (!Cylinder_config.Cylinders_List[(int)Cylinders.C1_S2_Pall_Stp_Cyl].Cylinder_Retract())//C1_S3_Pall_Stp_Cyl_Down
                            {
                                return;
                            }
                            await Logger.WriteLogasTask(Logger.LogType.Running, "HomingSequence", "Case 10", " Conveyor 1 Streamline 3 Pallet Stopper Cylinder Down", " Conveyor 1 Streamline 3 Pallet Stopper Cylinder Down");

                            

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
                                SeqGlobalClass.Conv1_Strm2.MoveForward(
                                  ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Conv1_Strm2].AutoSpeed
                                  , ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Conv1_Strm2].Acc,
                                  ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Conv1_Strm2].DeAcc);

                                //HomeStep = 10;
                                //break;
                            }

                            #region Next Case
                            HomeStep = 15;
                            #endregion
                           
                            #endregion
                            break;
                        case 15:
                            #region Convy1 Streamline 1

                            //if (!Cylinder_config.Cylinders_List[(int)Cylinders.C1_S1_Lgt_Prc_Sld_Tbl_Cyl].Cylinder_Retract())//C1_S3_Pall_Grip_Cyl_Unclamp
                            //{
                            //    return;
                            //}
                            //await Logger.WriteLogasTask(Logger.LogType.Running, "HomingSequence", "Case 15", "Conveyor 1 Streamline 3 Pallet Grip Cylinder UnClamp", "Conveyor 1 Streamline 3 Pallet Grip Cylinder UnClamp");
                            //if (!Cylinder_config.Cylinders_List[(int)Cylinders.C1_S1_Pall_Lift_Cyl].Cylinder_Retract())//C1_S3_Pall_Grip_Cyl_Unclamp
                            //{
                            //    return;
                            //}
                            //await Logger.WriteLogasTask(Logger.LogType.Running, "HomingSequence", "Case 15", "Conveyor 1 Streamline 3 Pallet Grip Cylinder UnClamp", "Conveyor 1 Streamline 3 Pallet Grip Cylinder UnClamp");

                            if (!Cylinder_config.Cylinders_List[(int)Cylinders.C1_S1_Pne_Sld_Tbl_Cyl].Cylinder_Retract())//C1_S2_Pall_Stp_Cyl_Down
                            {
                                //return;
                            }
                            await Logger.WriteLogasTask(Logger.LogType.Running, "HomingSequence", "Case 15", " Conveyor 1 Streamline 2 Pallet Stopper Cylinder Down", " Conveyor 1 Streamline 2 Pallet Stopper Cylinder Down");
                            if (!Cylinder_config.Cylinders_List[(int)Cylinders.C1_S1_Pall_Grip_Cyl].Cylinder_Retract())//C1_S2_Pall_Grip_Cyl_Unclamp
                            {
                                return;
                            }
                            await Logger.WriteLogasTask(Logger.LogType.Running, "HomingSequence", "Case 15", "Conveyor 1 Streamline 2 Pallet Grip Cylinder Unclamp", "Conveyor 1 Streamline 2 Pallet Grip Cylinder Unclamp");
                            if (!Cylinder_config.Cylinders_List[(int)Cylinders.C1_S1_Pall_Gde_Cyl].Cylinder_Retract())//C1_S2_Pall_Grip_Cyl_Unclamp
                            {
                                return;
                            }
                            await Logger.WriteLogasTask(Logger.LogType.Running, "HomingSequence", "Case 15", "Conveyor 1 Streamline 2 Pallet Grip Cylinder Unclamp", "Conveyor 1 Streamline 2 Pallet Grip Cylinder Unclamp");

                            if (!Cylinder_config.Cylinders_List[(int)Cylinders.C1_S1_Lck_Cmt_Sld_Cyl].Cylinder_Retract())//C1_S1_Stp_Cyl_Down
                            {
                                return;
                            }
                            await Logger.WriteLogasTask(Logger.LogType.Running, "HomingSequence", "Case 15", "Conveyor 1 Streamline 1 Pallet Stopper Cylinder Down", "Conveyor 1 Streamline 1 Pallet Stopper Cylinder Down");
                          
                            if (!Cylinder_config.Cylinders_List[(int)Cylinders.C1_S1_Stp_Cyl].Cylinder_Retract())//C1_S3_Pall_Stp_Cyl_Down
                            {

                                return;
                            }
                            await Logger.WriteLogasTask(Logger.LogType.Running, "HomingSequence", "Case 15", " Conveyor 1 Streamline 3 Pallet Stopper Cylinder Down", " Conveyor 1 Streamline 3 Pallet Stopper Cylinder Down");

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
                                SeqGlobalClass.Conv1_Strm1.MoveForward(
                             ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Conv1_Strm1].AutoSpeed
                             , ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Conv1_Strm1].Acc,
                             ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Conv1_Strm1].DeAcc);
                               // HomeStep = 15;
                                //break;
                            }

                            #region Next Case
                            HomeStep = 20;
                            #endregion
                            #endregion

                            Task.Delay(5000);
                            SeqGlobalClass.Conv1_Strm3.Stop();
                            SeqGlobalClass.Conv1_Strm2.Stop();
                            SeqGlobalClass.Conv1_Strm1.Stop();
                            //GlobalClass.b_gHomingDone = true;
                            break;

                        case 20:
                            #region Convy2 Streamline 3

                            if (!Cylinder_config.Cylinders_List[(int)Cylinders.C2_S3_Pall_Lift_Cyl].Cylinder_Retract()) //C1_S3_Pall_Lift_Cyl_Down
                            {
                                return;
                            }
                            await Logger.WriteLogasTask(Logger.LogType.Running, "HomingSequence", "Case 5", "Conveyor 1 Streamline 3 Pallet Lift Cylinder Down", "Conveyor 1 Streamline 3 Pallet Lift Cylinder Down");
                            if (!Cylinder_config.Cylinders_List[(int)Cylinders.C2_S3_Pall_Grip_Cyl].Cylinder_Retract())//C1_S3_Pall_Grip_Cyl_Unclamp
                            {
                                return;
                            }
                            await Logger.WriteLogasTask(Logger.LogType.Running, "HomingSequence", "Case 5", "Conveyor 1 Streamline 3 Grip Cylinder Unclamp", "Conveyor 1 Streamline 3 Grip Cylinder Unclamp");
                            if (!Cylinder_config.Cylinders_List[(int)Cylinders.C2_S3_Pall_Gde_Cyl].Cylinder_Retract())//C1_S3_Pall_Gde_Cyl_Home
                            {
                                return;
                            }
                            await Logger.WriteLogasTask(Logger.LogType.Running, "HomingSequence", "Case 5", "Conveyor 1 Streamline 3 Pallet Guide Cylinder Unclamp", "Conveyor 1 Streamline 3 Pallet Guide Cylinder Unclamp");
                            if (!Cylinder_config.Cylinders_List[(int)Cylinders.C2_S3_Lck_Cmt_Sld_Cyl].Cylinder_Retract())//C1_S3_Lck_Cmt_Sld_Cyl_Unclamp
                            {
                                return;
                            }
                            await Logger.WriteLogasTask(Logger.LogType.Running, "HomingSequence", "Case 5", "Conveyor 1 Streamline 3 Locking Compact Slide Cylinder Unclamp", "Conveyor 1 Streamline 3 Locking Compact Slide Cylinder Unclamp");
                            if (!Cylinder_config.Cylinders_List[(int)Cylinders.C2_S3_Pall_Stp_Cyl].Cylinder_Retract())//C1_S3_Pall_Stp_Cyl_Down
                            {
                                return;
                            }
                            await Logger.WriteLogasTask(Logger.LogType.Running, "HomingSequence", "Case 5", "Conveyor 1 Streamline 3 Pallet Stopper Cylinder Down", "Conveyor 1 Streamline 3 Pallet Stopper Cylinder Down");

                            if (!ConfigGlobalClass.DI[(int)EInput.C2_Ext_Sen])
                            {
                                SeqGlobalClass.Conv2_Strm3.MoveForward(
                                   ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Conv2_Strm3].AutoSpeed,
                                   ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Conv2_Strm3].Acc,
                                   ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Conv2_Strm3].DeAcc);

                                await Logger.WriteLogasTask(Logger.LogType.Running, "HomingSequence", "Case 5", "Conveyor 1 Streamline 3 Motor Starts", "Conveyor 1 Streamline 3 Motor Starts");

                            }
                            else
                            {
                                SeqGlobalClass.Conv2_Strm3.MoveForward(
                                  ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Conv2_Strm3].AutoSpeed,
                                  ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Conv2_Strm3].Acc,
                                  ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Conv2_Strm3].DeAcc);
                                //HomeStep = 5;
                                //break;
                            }
                            #region Next Case
                            HomeStep = 25;
                            #endregion

                            #endregion
                            break;
                        case 25:
                            #region Convy2 Streamline 2
                            // if (!Cylinder_config.Cylinders_List[(int)Cylinders.C2_S2_Pall_Lift_Cyl].Cylinder_Retract())//C1_S2_Pall_Lift_Cyl_Down
                            //{
                            //    return;
                            //}
                            // await Logger.WriteLogasTask(Logger.LogType.Running, "HomingSequence", "Case 10", " Conveyor 1 Streamline 3 Pallet Stopper Cylinder Down", " Conveyor 1 Streamline 3 Pallet Stopper Cylinder Down");

                            if (!Cylinder_config.Cylinders_List[(int)Cylinders.C2_S2_Pall_Grip_Cyl].Cylinder_Retract())//C1_S3_Pall_Grip_Cyl_Unclamp
                            {
                                return;
                            }
                            await Logger.WriteLogasTask(Logger.LogType.Running, "HomingSequence", "Case 10", "Conveyor 1 Streamline 3 Pallet Grip Cylinder Unclamp", "Conveyor 1 Streamline 3 Pallet Grip Cylinder Unclamp");
                            if (!Cylinder_config.Cylinders_List[(int)Cylinders.C2_S2_Pall_Gde_Cyl].Cylinder_Retract())//C1_S2_Pall_Stp_Cyl_Down
                            {
                                return;
                            }
                            await Logger.WriteLogasTask(Logger.LogType.Running, "HomingSequence", "Case 10", " Conveyor 1 Streamline 2 Pallet Stopper Cylinder Down", " Conveyor 1 Streamline 2 Pallet Stopper Cylinder Down");
                            if (!Cylinder_config.Cylinders_List[(int)Cylinders.C2_S2_Lck_Cmt_Sld_Cyl].Cylinder_Retract())//C1_S2_Pall_Grip_Cyl_Unclamp
                            {
                                return;
                            }
                            await Logger.WriteLogasTask(Logger.LogType.Running, "HomingSequence", "Case 10", "Conveyor 1 Streamline 2 Pallet Grip Cylinder Unclamp", "Conveyor 1 Streamline 2 Pallet Grip Cylinder Unclamp");
                            if (!Cylinder_config.Cylinders_List[(int)Cylinders.C2_S2_Pall_Stp_Cyl].Cylinder_Retract())//C1_S3_Pall_Stp_Cyl_Down
                            {
                                return;
                            }
                            await Logger.WriteLogasTask(Logger.LogType.Running, "HomingSequence", "Case 10", " Conveyor 1 Streamline 3 Pallet Stopper Cylinder Down", " Conveyor 1 Streamline 3 Pallet Stopper Cylinder Down");



                            if (!ConfigGlobalClass.DI[(int)EInput.C2_Ext_Sen]
                                && !ConfigGlobalClass.DI[(int)EInput.C2_S3_Pall_Inp_Sen]
                                && !ConfigGlobalClass.DI[(int)EInput.C2_S3_Pall_Ent_Pres_Sen])
                            {
                                SeqGlobalClass.Conv1_Strm2.MoveForward(
                                  ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Conv2_Strm2].AutoSpeed
                                  , ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Conv2_Strm2].Acc,
                                  ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Conv2_Strm2].DeAcc);

                                await Logger.WriteLogasTask(Logger.LogType.Running, "HomingSequence", "Case 10", "Conveyor 1 Streamline 2 Motor Starts", "Conveyor 1 Streamline 2 Motor Starts");
                            }
                            else
                            {
                                SeqGlobalClass.Conv2_Strm2.MoveForward(
                                  ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Conv2_Strm2].AutoSpeed
                                  , ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Conv2_Strm2].Acc,
                                  ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Conv2_Strm2].DeAcc);

                                //HomeStep = 10;
                                //break;
                            }

                            #region Next Case
                            HomeStep = 30;
                            #endregion

                            #endregion
                            break;
                        case 30:
                            #region Convy2 Streamline 1

                            //if (!Cylinder_config.Cylinders_List[(int)Cylinders.C2_S1_Lgt_Prc_Sld_Tbl_Cyl].Cylinder_Retract())//C1_S3_Pall_Grip_Cyl_Unclamp
                            //{
                            //    return;
                            //}
                            //await Logger.WriteLogasTask(Logger.LogType.Running, "HomingSequence", "Case 15", "Conveyor 1 Streamline 3 Pallet Grip Cylinder UnClamp", "Conveyor 1 Streamline 3 Pallet Grip Cylinder UnClamp");
                            //if (!Cylinder_config.Cylinders_List[(int)Cylinders.C2_S1_Pall_Lift_Cyl].Cylinder_Retract())//C1_S3_Pall_Grip_Cyl_Unclamp
                            //{
                            //    return;
                            //}
                            //await Logger.WriteLogasTask(Logger.LogType.Running, "HomingSequence", "Case 15", "Conveyor 1 Streamline 3 Pallet Grip Cylinder UnClamp", "Conveyor 1 Streamline 3 Pallet Grip Cylinder UnClamp");

                            if (!Cylinder_config.Cylinders_List[(int)Cylinders.C2_S1_Pne_Sld_Tbl_Cyl].Cylinder_Retract())//C1_S2_Pall_Stp_Cyl_Down
                            {
                                //return;
                            }
                            await Logger.WriteLogasTask(Logger.LogType.Running, "HomingSequence", "Case 15", " Conveyor 1 Streamline 2 Pallet Stopper Cylinder Down", " Conveyor 1 Streamline 2 Pallet Stopper Cylinder Down");
                            if (!Cylinder_config.Cylinders_List[(int)Cylinders.C2_S1_Pall_Grip_Cyl].Cylinder_Retract())//C1_S2_Pall_Grip_Cyl_Unclamp
                            {
                                return;
                            }
                            await Logger.WriteLogasTask(Logger.LogType.Running, "HomingSequence", "Case 15", "Conveyor 1 Streamline 2 Pallet Grip Cylinder Unclamp", "Conveyor 1 Streamline 2 Pallet Grip Cylinder Unclamp");
                            if (!Cylinder_config.Cylinders_List[(int)Cylinders.C2_S1_Pall_Gde_Cyl].Cylinder_Retract())//C1_S2_Pall_Grip_Cyl_Unclamp
                            {
                                return;
                            }
                            await Logger.WriteLogasTask(Logger.LogType.Running, "HomingSequence", "Case 15", "Conveyor 1 Streamline 2 Pallet Grip Cylinder Unclamp", "Conveyor 1 Streamline 2 Pallet Grip Cylinder Unclamp");

                            if (!Cylinder_config.Cylinders_List[(int)Cylinders.C2_S1_Lck_Cmt_Sld_Cyl].Cylinder_Retract())//C1_S1_Stp_Cyl_Down
                            {
                                return;
                            }
                            await Logger.WriteLogasTask(Logger.LogType.Running, "HomingSequence", "Case 15", "Conveyor 1 Streamline 1 Pallet Stopper Cylinder Down", "Conveyor 1 Streamline 1 Pallet Stopper Cylinder Down");

                            if (!Cylinder_config.Cylinders_List[(int)Cylinders.C2_S1_Stp_Cyl].Cylinder_Retract())//C1_S3_Pall_Stp_Cyl_Down
                            {

                                return;
                            }
                            await Logger.WriteLogasTask(Logger.LogType.Running, "HomingSequence", "Case 15", " Conveyor 1 Streamline 3 Pallet Stopper Cylinder Down", " Conveyor 1 Streamline 3 Pallet Stopper Cylinder Down");

                            if (!ConfigGlobalClass.DI[(int)EInput.C2_Ext_Sen]
                            && !ConfigGlobalClass.DI[(int)EInput.C2_S3_Pall_Inp_Sen]
                            && !ConfigGlobalClass.DI[(int)EInput.C2_S3_Pall_Ent_Pres_Sen]
                            && !ConfigGlobalClass.DI[(int)EInput.C2_S2_Pall_Inp_Sen]
                            && !ConfigGlobalClass.DI[(int)EInput.C2_S2_Pall_Ent_Pres_Sen])
                            {
                                SeqGlobalClass.Conv2_Strm1.MoveForward(
                                ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Conv2_Strm1].AutoSpeed
                                , ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Conv2_Strm1].Acc,
                                ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Conv2_Strm1].DeAcc);

                                await Logger.WriteLogasTask(Logger.LogType.Running, "HomingSequence", "Case 15", "Conveyor 1 Streamline 1 Motor Starts", "Conveyor 1 Streamline 1 Motor Starts");
                            }
                            else
                            {
                                SeqGlobalClass.Conv2_Strm1.MoveForward(
                             ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Conv2_Strm1].AutoSpeed
                             , ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Conv2_Strm1].Acc,
                             ConfigGlobalClass.g_lstAxisConfig[(int)EAxis.Conv2_Strm1].DeAcc);
                                // HomeStep = 15;
                                //break;
                            }

                            #region Next Case
                            HomeStep = 35;
                            #endregion
                            #endregion

                            Task.Delay(5000);
                            SeqGlobalClass.Conv2_Strm3.Stop();
                            SeqGlobalClass.Conv2_Strm2.Stop();
                            SeqGlobalClass.Conv2_Strm1.Stop();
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

                            GlobalClass.b_gHomingDone = true;
                            #region Next Case
                            HomeStep = 45;
                            #endregion

                            #endregion
                            break;


                        case 50:
                            #region Convy2 Cylinders Up
                            if (!Cylinder_config.Cylinders_List[(int)Cylinders.C1_S3_Stp_Cyl].Cylinder_Extend())//C2_S3_Pall_Stp_Cyl_Up
                            {
                                return;
                            }
                            await Logger.WriteLogasTask(Logger.LogType.Running, "HomingSequence", "Case 50", " Conveyor 2 Streamline 3 Pallet Stopper Cylinder Up", " Conveyor 2 Streamline 3 Pallet Stopper Cylinder Up");
                            if (!Cylinder_config.Cylinders_List[(int)Cylinders.C1_S2_Pall_Stp_Cyl].Cylinder_Extend())//C2_S3_Pall_Stp_Cyl_Up
                            {
                                return;
                            }
                            if (!Cylinder_config.Cylinders_List[(int)Cylinders.C1_S1_Stp_Cyl].Cylinder_Extend())//C2_S2_Pall_Stp_Cyl_Up
                            {
                                return;
                            }
                            await Logger.WriteLogasTask(Logger.LogType.Running, "HomingSequence", "Case 50", " Conveyor 2 Streamline 2 Pallet Stopper Cylinder Up", " Conveyor 2 Streamline 2 Pallet Stopper Cylinder Up");
                            if (!Cylinder_config.Cylinders_List[(int)Cylinders.C2_S3_Pall_Stp_Cyl].Cylinder_Extend())//C2_S3_Pall_Stp_Cyl_Up
                            {
                                return;
                            }
                            if (!Cylinder_config.Cylinders_List[(int)Cylinders.C2_S2_Pall_Stp_Cyl].Cylinder_Extend())//C2_S1_Stp_Cyl_Up
                            {
                                return;
                            }
                            await Logger.WriteLogasTask(Logger.LogType.Running, "HomingSequence", "Case 50", " Conveyor 2 Streamline 1 Pallet Stopper Cylinder Up", " Conveyor 2 Streamline 1s Pallet Stopper Cylinder Up");
                            if (!Cylinder_config.Cylinders_List[(int)Cylinders.C2_S1_Stp_Cyl].Cylinder_Extend())//C2_S3_Pall_Stp_Cyl_Up
                            {
                                return;
                            }

                            #region Next Case
                            HomeStep = 55;
                            #endregion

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
