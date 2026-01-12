using Master.AutoSequences;
using Master.Configuration;
using Master.SharedUtilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Master.Sequences.Sequences
{
    public class XTHInspectionSequence
    {
        public static int _Step = 0;
        private static bool retry = false;

        static XTHInspectionSequence()
        {

        }


        public static async Task XTHInspectionProcess(CancellationToken token)
        {
            try
            {
                while (GlobalClass.b_gHomingDone && !token.IsCancellationRequested)
                {
                    switch (_Step)
                    {
                        case 0:
                            #region XTH Lock Vaccum Suction On &  CCD 1 & 2 Inspection & Barcode Scanning
                            if (ConfigGlobalClass.DI[(int)EInput.Vcm_Gen_XTH_Lock_Suc_Fb])
                            {
                                if (!ConfigGlobalClass.DIDO.WriteOPS(true, (int)EOutput.Vcm_Gen_XTH_Lock_Vacc_Suc_On))
                                {
                                    //timeout alarm
                                    break;
                                }

                                if (ConfigGlobalClass.DI[(int)EInput.Vcm_Gen_XTH_Lock_Suc_Fb])
                                {
                                    //GlobalVariable.LogSequence("XTH Inspection", "Step 0", "XTH Inspection Vacuum Feedback On");

                                    //CCD 1 & 2 Inspection
                                    if (GlobalClass.g_bMachineMode == OperationMode.Production)
                                    {
                                        // await Vision.VisionSequence("T21");

                                        #region Vision Results

                                        if (!string.IsNullOrEmpty(SeqGlobalClass.g_VisionResult))
                                        {
                                            if (SeqGlobalClass.g_VisionResult == "1")
                                            {
                                                //GlobalVariable.LogSequence("XTH Inspection", "Step 0", "CCD 1 & 2 Inspection");

                                                SeqGlobalClass.g_VisionResult = string.Empty;

                                                //Scanning Barcode needs to be done here***

                                                //SFC Need to be Checked here***
                                                if (SeqGlobalClass.IsXTHSFCPassed)
                                                {
                                                    // GlobalVariable.LogSequence("XTH Inspection", "Step 0", "Camera 1 & 2 First Inspection SFC Passed");

                                                    #region Next Step
                                                    _Step = 10;
                                                    #endregion
                                                }
                                                else
                                                {
                                                    //Move to Tossing Sequence
                                                    Robot.RobotTossingSeq();

                                                    await Task.Delay(SeqGlobalClass.TCPIP_DelayTime);

                                                    if (SeqGlobalClass.g_RobotResult == "1")
                                                    {
                                                        SeqGlobalClass.g_RobotResult = string.Empty;
                                                        SeqGlobalClass.g_RobotSeqCmd = string.Empty;

                                                        //GlobalVariable.LogSequence("XTH Inspection", "Step 0", "Tossing Sequence initiated");

                                                        SeqGlobalClass.IsXTHLoadingFeeder_Run = true;
                                                        SeqGlobalClass.IsXTHInspection_Run = false;
                                                        _Step = 0;
                                                        //lock (SequenceFlags.lockObj)
                                                        //{
                                                        //    SequenceFlags.IsRbtPeelDone = false;
                                                        //    SequenceFlags.HasInspectionCompleted = false;
                                                        //    SequenceFlags.IsRbtProcessDone = false;
                                                        //}
                                                    }
                                                    else
                                                    {
                                                        //robot timeout error
                                                        break;
                                                    }
                                                }
                                            }
                                            else
                                            {
                                                //Vision Timeout error
                                                break;
                                            }
                                        }

                                        #endregion
                                    }
                                    else
                                    {
                                        //DryRun
                                        SeqGlobalClass.IsXTHSFCPassed = true;
                                        #region Next Step
                                        _Step = 10;
                                        #endregion
                                    }
                                }

                            }
                            else
                            {
                                //DryRun
                                SeqGlobalClass.IsXTHSFCPassed = true;
                                #region Next Step
                                _Step = 10;
                                #endregion
                            }
                            //lock (SequenceFlags.lockObj)
                            //{
                            //    SequenceFlags.IsRbtPeelDone = false;
                            //    SequenceFlags.HasInspectionCompleted = false;
                            //}
                            #endregion
                            break;
                        case 10:
                            #region Robot Moves to Position P2
                            #region Interlock
                            if (!SeqGlobalClass.g_RobotSeqRun)
                            {
                                #endregion
                                #region Action
                                if (SeqGlobalClass.g_RoboSafePos)
                                {
                                    //lock (SequenceFlags.lockObj)
                                    //{
                                    //    SequenceFlags.IsRbtPeelDone = false;
                                    //}

                                    await RobotSequence.RoboSequence("SEQ_1");

                                    #region Get Robot Result
                                    if (!string.IsNullOrEmpty(SeqGlobalClass.g_RobotErrCmd))
                                    {
                                        //Robot Receive cmd error
                                        break;
                                    }
                                    if (!string.IsNullOrEmpty(SeqGlobalClass.g_RobotResult))
                                    {
                                        if (SeqGlobalClass.g_RobotResult == "1")
                                        {
                                            //GlobalVariable.LogSequence("XTH Inspection", "Step 10", "SEQ_1 Executed");

                                            if (SeqGlobalClass.g_RobotSeqCmd.ToUpper() == "SEQ_1")
                                            {
                                                SeqGlobalClass.g_RobotResult = string.Empty;
                                                SeqGlobalClass.g_RobotSeqCmd = string.Empty;

                                                #region Next Case
                                                _Step = 20;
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

                                }

                            }
                            else
                            {
                                #region Next Case
                                _Step = 10;
                                #endregion
                            }
                            #endregion
                            #endregion
                            break;
                        case 20:
                            #region CCD 1 & 2 provide Position details to Robot for Picking Position

                            #region Interlock
                            #endregion
                            #region Action

                            if (GlobalClass.g_bMachineMode == OperationMode.Production)
                            {
                                //Camera 1 & 2 re-Inspection to get destination Robot Positions

                                //await Vision.VisionSequence("T22");

                                #region Vision Result

                                if (!string.IsNullOrEmpty(SeqGlobalClass.g_VisionResult))
                                {
                                    if (SeqGlobalClass.g_VisionResult == "1")
                                    {
                                        //GlobalVariable.LogSequence("XTH Inspection", "Step 20",
                                        //    "Camera 1 & 2 Re-Inspection to get Robot Position for Picking XTH");

                                        SeqGlobalClass.g_VisionResult = string.Empty;

                                        #region Next Step
                                        _Step = 30;
                                        #endregion
                                    }
                                    else
                                    {
                                        //Vision Receive Timeout error
                                        break;
                                    }
                                }
                                #endregion
                            }
                            else
                            {
                                //DryRun
                                #region Next Step
                                _Step = 30;
                                #endregion
                            }
                            #endregion
                            #endregion
                            break;
                        case 30:
                            #region Robot Adjusts it's Position per CCD 1 & 2 Output

                            #region Action

                            //await RobotSequence.RoboSequence("SEQ_2");


                            //lock (SequenceFlags.lockObj)
                            //{
                            //    SequenceFlags.StartPeelDone = false;
                            //}

                            #region Robot Results
                            if (!string.IsNullOrEmpty(SeqGlobalClass.g_RobotErrCmd))
                            {
                                //Robot Reveive commant error
                                break;
                            }
                            if (!string.IsNullOrEmpty(SeqGlobalClass.g_RobotResult))
                            {
                                if (SeqGlobalClass.g_RobotResult == "1")
                                {
                                    //GlobalVariable.LogSequence("XTH Inspection", "Step 30", "SEQ_2 Executed");

                                    if (SeqGlobalClass.g_RobotSeqCmd.ToUpper() == "SEQ_2")
                                    {
                                        SeqGlobalClass.g_RobotResult = string.Empty;
                                        SeqGlobalClass.g_RobotSeqCmd = string.Empty;

                                        #region Next Step
                                        _Step = 35;
                                        #endregion
                                    }
                                }
                                else
                                {
                                    //Robot Receive timeout error
                                    break;
                                }
                            }
                            #endregion

                            #endregion
                            break;
                        case 35:

                            break;
                        case 40:
                            #region CCD5 Inspection & Tossing based on Result

                            #region Interlock
                            #endregion
                            #region Action

                            if (GlobalClass.g_bMachineMode == OperationMode.Production)
                            {
                                //await Vision.VisionSequence("T51");

                                #region Vision Results

                                if (!string.IsNullOrEmpty(SeqGlobalClass.g_VisionResult))
                                {
                                    if (SeqGlobalClass.g_VisionResult == "1")
                                    {
                                        // GlobalVariable.LogSequence("XTH Inspection", "Step 40", "Bottom CCD5 Inspection");

                                        SeqGlobalClass.g_VisionResult = string.Empty;
                                        //Check if SFC is passed by passing GlobalVariable.g_VisionObservation

                                        if (SeqGlobalClass.IsXTHSFCPassed)
                                        {
                                            #region Next Step
                                            _Step = 50;
                                            #endregion
                                        }
                                        else
                                        {
                                            //Tossing Sequence T51,T23&T24
                                            Robot.RobotTossingSeq();

                                            await Task.Delay(SeqGlobalClass.TCPIP_DelayTime);

                                            while (string.IsNullOrEmpty(SeqGlobalClass.g_RobotResult))
                                            {

                                            }

                                            if (SeqGlobalClass.g_RobotResult == "1")
                                            {
                                                SeqGlobalClass.g_RobotResult = string.Empty;
                                                SeqGlobalClass.g_RobotSeqCmd = string.Empty;

                                                //GlobalVariable.LogSequence("XTH Inspection", "Step 40", "Tossing Sequence initiated");

                                                SeqGlobalClass.IsXTHLoadingFeeder_Run = true;
                                                SeqGlobalClass.IsXTHInspection_Run = false;
                                                //lock (SequenceFlags.lockObj)
                                                //{
                                                //    SequenceFlags.IsRbtPeelDone = false;
                                                //    SequenceFlags.HasInspectionCompleted = false;
                                                //    SequenceFlags.IsRbtProcessDone = false;
                                                //}
                                                _Step = 0;
                                                break;
                                            }
                                            else
                                            {
                                                // GlobalVariable.AlarmTrigger(DIDO.ECode.Robot_Receive_TimeOut_Error, true, 1);
                                                break;
                                            }
                                        }
                                    }
                                    else
                                    {
                                        //Vision Receive timeout error
                                        break;
                                    }
                                }
                                #endregion
                            }
                            else
                            {       //DryRun
                                #region Next Step
                                SeqGlobalClass.IsXTHSFCPassed = true;
                                if (SeqGlobalClass.IsXTHSFCPassed)
                                {
                                    _Step = 50;
                                }
                                else
                                {
                                    _Step = 45;
                                }
                                #endregion
                            }
                            #endregion
                            #endregion
                            break;
                        case 50:
                            //await RobotSequence.RoboSequence("SEQ_3");

                            #region Robot Results
                            if (!string.IsNullOrEmpty(SeqGlobalClass.g_RobotErrCmd))
                            {
                                //Robot Receive cmd error
                                break;
                            }
                            if (!string.IsNullOrEmpty(SeqGlobalClass.g_RobotResult))
                            {
                                if (SeqGlobalClass.g_RobotResult == "1")
                                {
                                    //GlobalVariable.LogSequence("XTH Inspection", "Step 50", "SEQ_3 Executed");

                                    if (SeqGlobalClass.g_RobotSeqCmd.ToUpper() == "SEQ_3")
                                    {
                                        SeqGlobalClass.g_RobotResult = string.Empty;
                                        SeqGlobalClass.g_RobotSeqCmd = string.Empty;

                                        #region Next Step
                                        _Step = 60;
                                        #endregion
                                    }
                                }
                                else
                                {
                                    //Robot Receive tiemout error
                                    break;
                                }
                            }
                            #endregion
                            break;
                        case 60:
                            if (GlobalClass.g_bMachineMode == OperationMode.Production)
                            {
                                //await Vision.VisionSequence("T24");

                                #region Vision Results

                                if (!string.IsNullOrEmpty(SeqGlobalClass.g_VisionResult))
                                {
                                    if (SeqGlobalClass.g_VisionResult == "1")
                                    {
                                        // GlobalVariable.LogSequence("XTH Inspection", "Step 60", "CCD 1 & 2  Re-Inspection");

                                        SeqGlobalClass.g_VisionResult = string.Empty;
                                        //Check if SFC is passed by passing GlobalVariable.g_VisionObservation***

                                        if (SeqGlobalClass.IsXTHSFCPassed)
                                        {
                                            #region Next Step
                                            _Step = 70;
                                            #endregion
                                        }
                                        else
                                        {
                                            //Tossing Sequence T51,T23&T24
                                            Robot.RobotTossingSeq();

                                            await Task.Delay(SeqGlobalClass.TCPIP_DelayTime);

                                            while (!string.IsNullOrEmpty(SeqGlobalClass.g_RobotResult))
                                            {

                                            }

                                            if (SeqGlobalClass.g_RobotResult == "1")
                                            {
                                                SeqGlobalClass.g_RobotResult = string.Empty;
                                                SeqGlobalClass.g_RobotSeqCmd = string.Empty;

                                                // GlobalVariable.LogSequence("XTH Inspection", "Step 60", "Tossing Sequence initiated");

                                                SeqGlobalClass.IsXTHLoadingFeeder_Run = true;
                                                SeqGlobalClass.IsXTHInspection_Run = false;
                                                //lock (SequenceFlags.lockObj)
                                                //{
                                                //    SequenceFlags.IsRbtPeelDone = false;
                                                //    SequenceFlags.HasInspectionCompleted = false;
                                                //    SequenceFlags.IsRbtProcessDone = false;
                                                //}
                                                _Step = 0;
                                            }
                                            else
                                            {
                                                //Robot Receive timeout error
                                                break;
                                            }
                                        }
                                    }
                                    else
                                    {
                                        //Vision Receive timeout error
                                        break;
                                    }
                                }
                                #endregion
                            }
                            else
                            {
                                //DryRun
                                SeqGlobalClass.IsXTHSFCPassed = true;
                                _Step = 70;
                            }
                            break;
                        case 70:
                            // await RobotSequence.RoboSequence("SEQ_4");

                            if (!string.IsNullOrEmpty(SeqGlobalClass.g_RobotErrCmd))
                            {
                                //Robot Receive cmd error
                                break;
                            }
                            if (!string.IsNullOrEmpty(SeqGlobalClass.g_RobotResult))
                            {
                                if (SeqGlobalClass.g_RobotResult == "1")
                                {
                                    //GlobalVariable.LogSequence("XTH Inspection", "Step 70", "Robot Moves to Initial Position (P4/P1)");

                                    if (SeqGlobalClass.g_RobotSeqCmd.ToUpper() == "SEQ_4")
                                    {
                                        SeqGlobalClass.g_RobotResult = string.Empty;
                                        SeqGlobalClass.g_RobotSeqCmd = string.Empty;

                                        SeqGlobalClass.IsXTHLoadingFeeder_Run = true;
                                        //lock (SequenceFlags.lockObj)
                                        //{
                                        //    SequenceFlags.IsRbtPeelDone = true;
                                        //    SequenceFlags.HasInspectionCompleted = true;
                                        //    SequenceFlags.IsRbtProcessDone = false;
                                        //}

                                        #region Next Step
                                        _Step = 80;
                                        #endregion
                                    }
                                }
                                else
                                {
                                    //Robot Receive Timeout error
                                    break;
                                }
                            }
                            break;
                        case 80:
                            if (SeqGlobalClass.IsRbtProcessDone)
                            {
                                #endregion
                                #region Action

                                #region Next Step
                                _Step = 0;
                                #endregion
                            }
                            else
                            {
                                goto case 80;
                            }
                            #endregion
                            break;
                        default:
                            break;
                    }
                }
            }
            catch (Exception ex)
            {
                // Logger.WriteLog(Logger.LogType.Error, "XTHInspection", "", ex.Message, ex.ToString());
            }
        }



    }
}
