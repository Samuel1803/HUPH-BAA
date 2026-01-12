using ExceptionLib;
using Master.AutoSequences;
using Master.Configuration;
using Master.SharedUtilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Master.Sequences.Sequences
{
    public class TossingSequence
    {
        private static bool retry = false;
        private static double BTHMovePosition = 0;
        static TossingSequence()
        {

        }
        /// <summary>
        /// Function for Tossing Sequence
        /// </summary>
        public static async Task TossingSeq(string strTossing)
        {
            try
            {
                int errorcnt = 1;
                if (GlobalClass.current_MCStatus == MachineStatus.Running)
                {
                    if (!retry)
                    {
                        errorcnt = 1;
                    }
                    switch (strTossing)
                    {
                        case "T21&T22":
                            #region Rejection from Vaccum fixture CCD 1 & 2 Results
                            #region InterLocks
                            #endregion
                            #region Action
                            //await Logger.WriteLogasTask(Logger.LogType.Running, GlobalVariable.OperationMode.DryRun.ToString(), "Tossing Sequence", " T21&T22 - Rejection Sequence Started ", " T21&T22 - Rejection Sequence Started ");
                            //CCD 1 & 2 transfer the NOK feedback after inspection of XTH
                            //XTH P&P gantry will move towards vaccum station, vertical cylinder down, vaccum generator - ON, vaccum suction
                            //BTHMovePosition = Convert.ToDouble(GlobalVariable.Receipe_BTH[4]);//Vaccum Fixture
                            
                            if(SeqGlobalClass.XTH_P_P_Xaxis_Servo.Move_Abs(BTHMovePosition,
                            GlobalClass.g_BTHXAxisConfig[1].Speed,
                            GlobalClass.g_BTHXAxisConfig[1].Acc,
                            GlobalClass.g_BTHXAxisConfig[1].DeAcc, 5000))
                            {
                                //Vertical cyclinder down
                                if (!Cylinder_config.Cylinders_List[(int)Cylinders.XTH_Lft_Cyl].Cylinder_Retract())
                                {
                                    if (!ConfigGlobalClass.DI[(int)EInput.XTH_Lft_Cyl_Down])
                                    {
                                        break;
                                    }
                                }
                                //await Logger.WriteLogasTask(Logger.LogType.Running, GlobalVariable.OperationMode.DryRun.ToString(), "TossingSequence", " BTH Pick and Place Cylinder Down ", " BTH Pick and Place Cylinder Down ");
                                //Vaccum Suction
                                if (ConfigGlobalClass.DIDO.WriteOPS(true, (int)EOutput.Vcm_Gen_XTH_Pick_Vacc_Suc_On))
                                {
                                    //await Logger.WriteLogasTask(Logger.LogType.Running, GlobalVariable.OperationMode.DryRun.ToString(), "TossingSequence", " BTH Pick and Place Vaccum On ", " BTH Pick and Place Vaccum On ");

                                    //After XTH suction, vertical cylinder UP, moves towards Peel - off bin, blow - off the XTH
                                    if (!Cylinder_config.Cylinders_List[(int)Cylinders.XTH_Lft_Cyl].Cylinder_Extend())
                                    {
                                        if (!ConfigGlobalClass.DI[(int)EInput.XTH_Lft_Cyl_Up])
                                        {
                                            break;
                                        }
                                    }
                                    //await Logger.WriteLogasTask(Logger.LogType.Running, GlobalVariable.OperationMode.DryRun.ToString(), "BTH Module Sequence", " BTH Pick and Place Cylinder Up ", " BTH Pick and Place Cylinder Up ");
                                }


                                #region Time Delay for Sensor
                                #endregion
                            }

                            //moves towards Peel - off bin, blow - off the BTH
                            BTHMovePosition = Convert.ToDouble(GlobalClass.g_BTHXAxisConfig[5]);//Peel of bin
                            if (SeqGlobalClass.XTH_P_P_Xaxis_Servo.Move_Abs(BTHMovePosition,
                                           GlobalClass.g_BTHXAxisConfig[1].Speed,
                                           GlobalClass.g_BTHXAxisConfig[1].Acc,
                                           GlobalClass.g_BTHXAxisConfig[1].DeAcc, 5000))
                            {
                                //Vaccum Blow Off
                                if (ConfigGlobalClass.DIDO.WriteOPS(true, (int)EOutput.Vcm_Gen_XTH_Pick_Vacc_Blow_On))
                                {
                                    //await Logger.WriteLogasTask(Logger.LogType.Running, GlobalVariable.OperationMode.DryRun.ToString(), "TossingSequence", " BTH Pick and Place Vaccum Off ", " BTH Pick and Place Vaccum Off ");
                                }
                                #region Time Delay for Sensor
                                #endregion
                            }

                            //Then XTH P & P gantry moves to home position
                            BTHMovePosition = Convert.ToDouble(GlobalClass.g_BTHXAxisConfig[5]);//Home Position
                            if (SeqGlobalClass.XTH_P_P_Xaxis_Servo.Move_Abs(BTHMovePosition,
                                          GlobalClass.g_BTHXAxisConfig[1].Speed,
                                          GlobalClass.g_BTHXAxisConfig[1].Acc,
                                          GlobalClass.g_BTHXAxisConfig[1].DeAcc, 5000))
                            {
                               // await Logger.WriteLogasTask(Logger.LogType.Running, GlobalVariable.OperationMode.DryRun.ToString(), "TossingSequence", " BTH Pick and Place Gantry moves to Home Position", " BTH Pick and Place Gantry moves to Home Position ");
                                #region Time Delay for Sensor
                                #endregion
                            }
                            #endregion
                            #region Goto Next Step
                            #endregion
                            #endregion
                            break;
                        case "T51":
                            #region Rejection after Vaccum Fixture inspection are ok the Bottom CCD 5 Inspection NOK
                            #region InterLocks
                            #endregion
                            #region Action
                            //Peeling off is done with help of peeling servo down and parallel work of XTH P & P Gantry
                            //Gantry then places the XTH in the vaccum station
                            //after CCD1 & 2 Inspection are OK, Robo lifts the XTH to a height so that full FOV of XTH covers the bottom CCD5
                            //CCD5 inspection is NOK


                            //Robo move to XTH Peeling off station
                            //Robo end effector move down to collection box
                            //Robo end effector throw the XTH using vacumm discharge
                            //Robo move to home position

                            await RobotSequence.RoboSequence("SEQ_TOSS"); // Sequence for Robo Tossing
                            #endregion
                            #region Goto Next Step
                            #endregion
                            #endregion
                            break;
                        case "T41&T43":
                            #region Rejection from Working Conveyor CCD 3 & 4 Results

                            #region Interlock
                            #endregion
                            #region Action

                            //CCD 3 & 4 transfer the NOK feedback to System




                            //await Logger.WriteLogasTask(Logger.LogType.Running, GlobalVariable.OperationMode.DryRun.ToString(), "Tossing Sequence", " T41&T43 - Rejection Sequence Started ", " T41&T43 - Rejection Sequence Started ");
                            //Lifted cylinder lift down to conveyor position
                            if (Cylinder_config.Cylinders_List[(int)Cylinders.C1_S2_Pall_Lift_Cyl].Cylinder_Retract())
                            {
                                if (!ConfigGlobalClass.DI[(int)EInput.C1_S2_Pall_Lift_Cyl_Down])
                                {
                                    break;
                                }
                            }
                            //await Logger.WriteLogasTask(Logger.LogType.Running, GlobalVariable.OperationMode.DryRun.ToString(), "Tossing Sequence", " T41&T43 - Conveyor1 Streamline2 Pallet Lift Cylinder Down ", " T41&T43 - Conveyor1 Streamline2 Pallet Lift Cylinder Down ");

                            if (!Cylinder_config.Cylinders_List[(int)Cylinders.C1_S2_Lift_Lock_Cyl].Cylinder_Retract())
                            {
                                if (!ConfigGlobalClass.DI[(int)EInput.C1_S2_Lift_Lock_Cyl_Home])
                                {
                                    break;
                                }
                            }
                            //await Logger.WriteLogasTask(Logger.LogType.Running, GlobalVariable.OperationMode.DryRun.ToString(), "Tossing Sequence", " T41&T43 - Conveyor1 Streamline2 Lift lock Cylinder Unclamp ", " T41&T43 - Conveyor1 Streamline2 Lift lock Cylinder Unclamp ");

                            if (!Cylinder_config.Cylinders_List[(int)Cylinders.C1_S2_Pall_Gde_Cyl].Cylinder_Retract())
                            {
                                if (!ConfigGlobalClass.DI[(int)EInput.C1_S2_Pall_Gde_Cyl_Home])
                                {
                                    break;
                                }
                            }
                           // await Logger.WriteLogasTask(Logger.LogType.Running, GlobalVariable.OperationMode.DryRun.ToString(), "Tossing Sequence", " T41&T43 - Conveyor1 Streamline2 Pallet Guide Cylinder Home ", " T41&T43 - Conveyor1 Streamline2 Pallet Guide Cylinder Home ");


                            //stopper cylinder lift down
                            if (!Cylinder_config.Cylinders_List[(int)Cylinders.C1_S2_Pall_Stp_Cyl].Cylinder_Retract())
                            {
                                if (!ConfigGlobalClass.DI[(int)EInput.C1_S2_Pall_Stp_Cyl_Down])
                                {
                                    //GlobalVariable.AlarmTrigger(DIDO.ECode.Conv1_strm2_Stopper_Cyl_Down_TimeOut_Error, true, 1);
                                    break;
                                }
                            }
                            //await Logger.WriteLogasTask(Logger.LogType.Running, GlobalVariable.OperationMode.DryRun.ToString(), "Tossing Sequence", " T41&T43 - Conveyor1 Streamline2 Pallet Stopper Cylinder Down ", " T41&T43 - Conveyor1 Streamline2 Pallet Stopper Cylinder Down ");

                            //Conveyor - 1 streamline - 2 starts rotates
                            if (SeqGlobalClass.XTH_P_P_Xaxis_Servo.Move_Abs(10,
                                             GlobalClass.g_lstAxisConfig[(int)EAxis.Conv1_Strm2].Speed,
                                             GlobalClass.g_lstAxisConfig[(int)EAxis.Conv1_Strm2].Acc,
                                             GlobalClass.g_lstAxisConfig[(int)EAxis.Conv1_Strm2].DeAcc,100))
                            {
                               // await Logger.WriteLogasTask(Logger.LogType.Running, GlobalVariable.OperationMode.DryRun.ToString(), "Tossing Sequence", " T41&T43 - Conveyor1 Streamline2 Motor Starts ", "Conveyor1 Streamline2 Motor Starts");
                                #region TimeDelay for Sensor
                               // await Task.Delay(GlobalClass.Sensor_DelayTime);
                                #endregion
                                //Conveyor1 Streamline3 Pallet Inplace Sensor detects the pallet 
                                if (ConfigGlobalClass.DI[(int)EInput.C1_S3_Pall_Inp_Sen] && GlobalClass.g_bMachineMode == OperationMode.Production)
                                {
                                    //Conveyor1 Streamline2 motor stops.
                                    SeqGlobalClass.Conv1_Strm2.Stop();
                                    if (SeqGlobalClass.Conv1_Strm2.Stop())
                                    {
                                       // await Logger.WriteLogasTask(Logger.LogType.Running, GlobalVariable.OperationMode.DryRun.ToString(), "Tossing Sequence", " T41&T43 - Conveyor1 Streamline2 Motor Stops ", " Conveyor1 Streamline2 Motor Stops");
                                        //await Task.Delay(GlobalVariable.Sensor_DelayTime);
                                    }
                                    else
                                    {
                                        #region Sensor Feedback Retry
                                        if (errorcnt <= 3)
                                        {
                                            errorcnt = errorcnt + 1;
                                        }
                                        else
                                        {
                                            errorcnt = 1;
                                        }
                                        #endregion
                                    }
                                }
                                else if (GlobalClass.g_bMachineMode == OperationMode.DryRun)
                                {
                                  //  await Task.Delay(GlobalVariable.Conv_DelayTime);
                                }
                            }
                            else
                            {
                                #region Sensor Feedback Retry
                                if (errorcnt <= 3)
                                {
                                    errorcnt = errorcnt + 1;
                                }
                                else
                                {
                                    errorcnt = 1;
                                }
                                #endregion
                            }

                            //Pallet with HSG moves to Conveyor-1 streamline - 3

                            //Conveyor - 1 streamline - 3 starts & stopper cylinder moves down

                            //NG HSG + pallet moves to unload position

                            #endregion
                            #endregion
                            break;
                        case "SC_Tossing":
                            break;
                        default:
                            break;
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "TossingSequence", "", ex.Message, ex.ToString());
            }
        }

    }
}
