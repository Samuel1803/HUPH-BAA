using ExceptionLib;
using HelperClassLib;
using Master.AlarmHandler;
using Master.Configuration;
using Master.Monitor;
using Master.SequenceHandler;
using Master.SharedUtilities;
using Master.UI.Library;
using Program;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using static Program.Advantech_PCIE;

namespace Master.UI
{
    public partial class ManualScreen : Form
    {
        public Advantech_PCIE ServoAxis;
        public ErrorHandler errorHandler;
        public string Stepper { get; set; }
        public string Servo { get; set; }
        int axisindex = 0;
        int stepperIndex = 0;
        public int PosLimit_Error = 0;
        #region TCP Connections

        //public string filePath = Environment.CurrentDirectory + @"\Data\AvailableDevices.Csv";
        //public EnumerableRowCollection<DataRow> AvblVision;
        //public EnumerableRowCollection<DataRow> AvblScanner;
        //public EnumerableRowCollection<DataRow> AvblOPT;
        public SocketClient TCPObj;
        public Serial_Communication COMPortObj;

        public string RoboResult = string.Empty;

        #endregion

        //public string[] 
        public ManualScreen()
        {
            InitializeComponent();
            UIGlobalVariable.MotorObj.Clear();
            UIHelper.AddServos();
            UIHelper.AddSteppers();
            ServoAxis = UIGlobalVariable.MotorObj[0];
            LoadMotorAxes();
            rbtInputState1.InitRoboInputs();
            rbtOutputState1.InitRoboOutputs();
            loadAvblDevices();
            LoadConveyorMotor();
            float xRatio = (float)Screen.PrimaryScreen.Bounds.Width / UIGlobalVariable.OrginalFormWidth;
            float yRatio = (float)Screen.PrimaryScreen.Bounds.Height / UIGlobalVariable.OrginalFormHeight;
            UIHelper.ResizeAllControls(this, xRatio, yRatio);
            errorHandler = new ErrorHandler();
            errorHandler.OnErrorRaised += HandleGlobalError;
            grpCCDConn.Left = (tabPageCamera.ClientSize.Width - grpCCDConn.Width) / 2;

            cmbRBTmodeselect.Left = (lblCmd.Right) + 10;
            lblConnStatus.Left = (lblrobotconnstatus.Left) - 90;
            cmbCCD.Left = (lblSelectCCD.Right) + 10;
            lblCCDConn.Left = (lblCCDConnStatus.Left) - 90;
            cmbCOMPort.Left = (label11.Right) + 10;
            label17.Left = (lblOPTConStatus.Left) - 90;
            cmbScanner.Left = (lblScannerSel.Right) + 10;
            lblScannerConn.Left = (lblScanrConStatus.Left) - 90;
            label14.Left = (lblSFCConStatus.Left) - 90;
            cmbCOMPort.Left = cmbOPTSend.Left;
            //cmbOPTSend.Left = (groupBox14.Location.X) + 5;

            if (GlobalClass.current_MCStatus == MachineStatus.Homing || GlobalClass.current_MCStatus == MachineStatus.Running)
            {
                EnableManualPageTabs(false);

            }
            else
            {
                EnableManualPageTabs(true);
            }
        }

        private void EnableManualPageTabs(bool enable)
        {
            if (enable)
            {
                //Axis
                groupBox3.Enabled = true;
                //Stepper
                groupBox40.Enabled = true;
                //robot
                panel2.Enabled = true;
                //camera
                tabPageCamera.Enabled = true;
                //Light Control
                tabPageLightControl.Enabled = true;
                //Scanner
                tabPageScanner.Enabled = true;
                //SFC
                tabPageSfcPdca.Enabled = true;
            }
            else
            {
                //Axis
                groupBox3.Enabled = false;
                //Stepper
                groupBox40.Enabled = false;
                //robot
                panel2.Enabled = false;
                //camera
                tabPageCamera.Enabled = false;
                //Light Control
                tabPageLightControl.Enabled = false;
                //Scanner
                tabPageScanner.Enabled = false;
                //SFC
                tabPageSfcPdca.Enabled = false;
            }
        }

        public bool isstoped = false;

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            errorHandler.OnErrorRaised -= HandleGlobalError;
            base.OnFormClosing(e);
        }

        private void LoadMotorAxes()
        {
            try
            {
                // Loading the Motor Object from UIGlobalVariable.MotorObj Dictionary
                var motorList = UIGlobalVariable.MotorObj
    .Select(kv => new
    {
        Key = kv.Key,
        Motor = kv.Value,
        Name = kv.Value.motor_Params.name,
        Type = kv.Value.Type.ToString()
    })
    .ToList();

                //AxisSelectCombo.DataSource = GlobalVariable.ServoRows.CopyToDataTable();
                //AxisSelectCombo.DisplayMember = "Servo";
                //AxisSelectCombo.ValueMember = "Servo";                

                AxisSelectCombo.DataSource = motorList;
                AxisSelectCombo.DisplayMember = "Name";
                AxisSelectCombo.ValueMember = "Key";

            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "Manual Screen", "LoadMotorAxes", "Exception Error", ex.ToString());

            }
        }

        private void loadAvblDevices()
        {
            try
            {
                cmbCCD.DataSource = null;
                cmbScanner.DataSource = null;
                cmbCOMPort.DataSource = null;

                // DataTable dt = new DataTable();
                // dt = HelperClassLib.GetDataFromHelper.GetDataFromCSV(filePath);
                // AvblVision = dt.AsEnumerable()
                // .Where(row => !string.IsNullOrWhiteSpace(row.Field<string>("Vision")));
                // AvblScanner = dt.AsEnumerable()
                //.Where(row => !string.IsNullOrWhiteSpace(row.Field<string>("Scanner")));
                // AvblOPT = dt.AsEnumerable()
                //     .Where(row => !string.IsNullOrWhiteSpace(row.Field<string>("OPT")));

                // cmbCCD.DataSource = AvblVision.CopyToDataTable();
                // cmbCCD.DisplayMember = "Vision";
                // cmbCCD.ValueMember = "Vision";

                // cmbScanner.DataSource = AvblScanner.CopyToDataTable();
                // cmbScanner.DisplayMember = "Scanner";
                // cmbScanner.ValueMember = "Scanner";

                // cmbCOMPort.DataSource = AvblOPT.CopyToDataTable();
                // cmbCOMPort.DisplayMember = "OPT";
                // cmbCOMPort.ValueMember = "OPT";

                // cmbScanner.SelectedIndex = 0;
                // cmbCCD.SelectedIndex = 0;
                // cmbCOMPort.SelectedIndex = 0;
                // cmbOPTSend.SelectedIndex = 0;

                // if (AvblScanner.Count() > 0)
                // {
                //     lblScannerSel.Visible = true;
                //     cmbScanner.Visible = true;

                // }
                // else
                // {
                //     lblScannerSel.Visible = false;
                //     cmbScanner.Visible = false;
                // }

                // cmbCCD.SelectedIndex = 0;
                // cmbScanner.SelectedIndex = 0;
                // cmbRBTmodeselect.SelectedIndex = 0;



                var ccdList = ObjectList.CCDObj
    .Select(kv => new
    {
        Key = kv.Key,
        CCD = kv.Value,
        Name = kv.Value.ConnectionStrName
    })
    .ToList();

                cmbCCD.DataSource = ccdList;
                cmbCCD.DisplayMember = "Name";
                cmbCCD.ValueMember = "Key";


                var scannerList = ObjectList.ScnrObj
    .Select(kv => new
    {
        Key = kv.Key,
        Scanner = kv.Value,
        Name = kv.Value.ConnectionStrName
    })
    .ToList();

                cmbScanner.DataSource = scannerList;
                cmbScanner.DisplayMember = "Name";
                cmbScanner.ValueMember = "Key";

                var optList = ObjectList.COMObj
    .Select(kv => new
    {
        Key = kv.Key,
        Scanner = kv.Value,
        Name = kv.Value.OPT_COM
    })
    .ToList();

                cmbCOMPort.DataSource = optList;
                cmbCOMPort.DisplayMember = "Name";
                cmbCOMPort.ValueMember = "Key";


                cmbScanner.SelectedIndex = 0;
                cmbCCD.SelectedIndex = 0;
                cmbCOMPort.SelectedIndex = 0;
                cmbOPTSend.SelectedIndex = 0;

                cmbRBTmodeselect.SelectedIndex = 0;


            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "Settings", "", ex.Message, ex.ToString());
            }
        }

        private void AxisSelectCombo_SelectedIndexChanged(object sender, EventArgs e)
        {

            Advantech_PCIE selectedMotor = ((dynamic)AxisSelectCombo.SelectedItem).Motor;
            ServoAxis = UIGlobalVariable.MotorObj[(int)((dynamic)AxisSelectCombo.SelectedItem).Key];

            //axisindex = AxisSelectCombo.SelectedIndex;
            //ServoAxis = UIGlobalVariable.MotorObj[axisindex];
            //EnableControls();

            if (selectedMotor.Type == MotorType.Servo)
            {
                EnableServoControls();
            }
            else if (selectedMotor.Type == MotorType.Stepper)
            {
                EnableStepperControls();
            }
            //**devchange:for refreshing the UI
            txtHome_Velocity.Text = "";
            txtServoX_Targetposition.Text = "";
            txtServoX_Targetspeed.Text = "";
            txtJogSpeed.Text = "";
            txtPTP_Start.Text = "";
            txtPTP_End.Text = "";
            txtPTP_Speed.Text = "";
            txtIteration.Text = "";
            txtWait.Text = "";
        }


        public void EnableServoControls()
        {
            if (GlobalClass.b_gHomingDone || ServoAxis.Home_Done == true)
            {
                grbPTP.Enabled = true;
                groupBox8.Enabled = true;
                groupBox11.Enabled = true;
                //groupBox10.Enabled = true;

            }
            else
            {
                grbPTP.Enabled = false;
                groupBox8.Enabled = false;
                groupBox11.Enabled = false;
                //groupBox10.Enabled = true;

            }

        }

        public void EnableStepperControls()
        {
            grbPTP.Enabled = false;
            groupBox8.Enabled = true;
            groupBox11.Enabled = false;
            groupBox10.Enabled = false;

        }



        private void button45_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtJogSpeed.Text.Trim() == "")
                {
                    MessageBox.Show("Please Enter Speed", "Manual Screen", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                //ServoAxis.Jog(0);
            }
            catch (Exception)
            {
                throw;
            }
        }

        private void button44_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtJogSpeed.Text.Trim() == "")
                {
                    MessageBox.Show("Please Enter Speed", "Manual Screen", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                //ServoAxis.Jog(1);
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "ManualScreen", "", ex.Message, ex.ToString());
            }
        }

        private void button51_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtServoX_Targetposition.Text.Trim() == "")
                {
                    MessageBox.Show("Please Enter Position", "Manual Screen", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                if (txtServoX_Targetspeed.Text.Trim() == "")
                {
                    MessageBox.Show("Please Enter Speed", "Manual Screen", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                if (ServoAxis != null)
                {
                    double dTargetPos = 0;
                    if (!string.IsNullOrEmpty(txtServoX_Targetposition.Text))
                    {
                        dTargetPos = Convert.ToDouble(txtServoX_Targetposition.Text);
                        if (double.TryParse(txtServoX_Targetspeed.Text, out double speedValue))
                        {
                            if (speedValue > 0 && speedValue <= ConfigGlobalClass.g_lstAxisConfig[axisindex].HomingSpeed)
                            {
                                btnMove.Enabled = false;
                                if (!ServoAxis.Move_Abs(dTargetPos, speedValue, ConfigGlobalClass.g_lstAxisConfig[axisindex].Acc,
                                    ConfigGlobalClass.g_lstAxisConfig[axisindex].DeAcc, 15000, false))
                                {
                                    //Logger.WriteLog("Device_Interface", "jogfrwrd()", "PCIE-1203_Interface", "Exception Error", es.ToString());
                                }
                                //lbl_Servo_TargetPosition.Text = dTargetPos.ToString(); //** replaced by servo actual speed
                                btnMove.Enabled = true;
                            }
                            else
                            {
                                MessageBox.Show("Please Enter Speed greater than 0 and less than Axis Parameter speed", "Manual Screen", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                return;
                            }
                            //btnMove.Enabled = false;
                            //if (!ServoAxis.Move_Abs(dTargetPos, speedValue, GlobalVariable.g_lstAxisConfig[axisindex].Acc,
                            //    GlobalVariable.g_lstAxisConfig[axisindex].DeAcc, 15000, false))
                            //{
                            //    //Logger.WriteLog("Device_Interface", "jogfrwrd()", "PCIE-1203_Interface", "Exception Error", es.ToString());
                            //}
                            ////lbl_Servo_TargetPosition.Text = dTargetPos.ToString(); //** replaced by servo actual speed
                            //btnMove.Enabled = true;
                        }
                    }
                    else
                    {
                        MessageBox.Show("Kindly Enter the TargetPosition ", "Movement", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "ManualScreen", "", ex.Message, ex.ToString());
            }
        }

        private void btnServoEnable_Click(object sender, EventArgs e)
        {
            try
            {
                if (ServoAxis != null)
                {
                    Task.Run(() => ServoAxis.ServoOn(true));
                    //ServoAxis.ServoOn(true);
                }
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "ManualScreen", "", ex.Message, ex.ToString());
            }
        }

        private void btnServoDisable_Click(object sender, EventArgs e)
        {
            try
            {
                if (ServoAxis != null)
                {
                    Task.Run(() => ServoAxis.ServoOFF());
                    ServoAxis.Home_Done = false;
                }
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "ManualScreen", "", ex.Message, ex.ToString());
            }
        }

        private void btnServoClear_Click(object sender, EventArgs e)
        {
            try
            {
                if (ServoAxis != null)
                {
                    Task.Run(() => ServoAxis.ResetAxis());
                }
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "ManualScreen", "", ex.Message, ex.ToString());
            }
        }

        private void btnMoveStop_Click(object sender, EventArgs e)
        {
            try
            {
                if (ServoAxis != null)
                {
                    ServoAxis.Stop();
                }
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "ManualScreen", "", ex.Message, ex.ToString());
            }
        }

        private void btnHomeStop_Click(object sender, EventArgs e)
        {
            try
            {
                if (ServoAxis != null)
                {
                    ServoAxis.Stop();
                }
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "ManualScreen", "", ex.Message, ex.ToString());
            }
        }

        private void btnHome_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtHome_Velocity.Text.Length == 0)
                {
                    MessageBox.Show("Please Enter the Velocity for Homing ", "Homing", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                if (ServoAxis != null)
                 {
                    double speed = Convert.ToDouble(txtHome_Velocity.Text);
                    if (speed > 0 && speed <= ConfigGlobalClass.g_lstAxisConfig[axisindex].HomingSpeed)
                    {
                        ServoAxis.Set_Home_Vel(speed,
                        ConfigGlobalClass.g_lstAxisConfig[axisindex].Acc, ConfigGlobalClass.g_lstAxisConfig[axisindex].DeAcc);
                        //ServoAxis.Set_Home_Vel(speed * GlobalVariable.g_lstAxisConfig[axisindex].pulse_mm, 
                        //   GlobalVariable.g_lstAxisConfig[axisindex].Acc, GlobalVariable.g_lstAxisConfig[axisindex].DeAcc);
                        Task.Run(() => ServoAxis.ManulHoming(Advantech.Motion.HomeDir.NegDir));
                        // GlobalVariable.AxisHomingStatus[axisindex] = true;
                        //EnableControls();
                    }
                    else
                    {
                        MessageBox.Show("Please Enter Speed greater than 0 and less than Axis Parameter speed", "Manual Screen", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "ManualScreen", "", ex.Message, ex.ToString());
            }
        }

        private void btnptpMove_Click(object sender, EventArgs e)
        {
            try
            {
                if (ServoAxis != null)
                {
                    double dTargetPos = 0;
                    if (!string.IsNullOrEmpty(txtServoX_Targetposition.Text))
                    {
                        dTargetPos = Convert.ToDouble(txtServoX_Targetposition.Text);
                        if (double.TryParse(txtServoX_Targetspeed.Text, out double speedValue))
                        {
                            btnMove.Enabled = false;
                            if (!ServoAxis.Move_Abs(dTargetPos, speedValue, ConfigGlobalClass.g_lstAxisConfig[axisindex].Acc, ConfigGlobalClass.g_lstAxisConfig[axisindex].DeAcc, 5000, false))
                            {
                                //Logger.WriteLog("Device_Interface", "jogfrwrd()", "PCIE-1203_Interface", "Exception Error", es.ToString());
                            }

                            //lbl_Servo_TargetPosition.Text = dTargetPos.ToString();
                            btnMove.Enabled = true;
                        }
                    }
                    else
                    {
                        MessageBox.Show("Kindly Enter the TargetPosition ", "Movement", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "ManualScreen", "", ex.Message, ex.ToString());
            }
        }
        private void timer1_Tick(object sender, EventArgs e)
        {
            try
            {
                if (ServoAxis != null)
                {
                    double ActPos = 0;
                    double ActPvel = 0;
                    string actstatus = "";
                    ServoAxis.GetCurrentPos(out ActPos, out actstatus, out ActPvel);
                    bool[] ioStatusArray = ServoAxis.ToGetMotionIOStatus();

                    lbl_Servo_Actual_Position.Text = ActPos.ToString("F2") + " (mm)";
                    lbl_Servo_Actual_Speed.Text = ActPvel.ToString("F2") + " (mm/s)";// consider this as live speed

                    //if (ServoAxis.GetSingleMotionIOBit(Advantech_PCIE.MotionIOBit.RDY))
                    //{
                    //    lblServoEnableColor.BackColor = Color.Green;
                    //    lblServoReadyColor.BackColor = Color.Green;
                    //}
                    //else
                    //{
                    //    lblServoEnableColor.BackColor = Color.Maroon;
                    //    lblServoReadyColor.BackColor = Color.Green;
                    //}
                    if (tabControl2.SelectedIndex == 0)
                    {
                        lblServoEnableColor.BackColor = ioStatusArray[(int)Advantech_PCIE.MotionIOBit.SVON] ? Color.Green : Color.Maroon;
                        //lblServoReadyColor.BackColor = ioStatusArray[(int)Advantech_PCIE.MotionIOBit.SVON] ? Color.Green : Color.Maroon;
                        lblServoHomedColor.BackColor = ServoAxis.Home_Done ? Color.Green : Color.Maroon;
                        lblServoErrorColor.BackColor = ioStatusArray[(int)Advantech_PCIE.MotionIOBit.ALM] ? Color.Green : Color.Maroon;
                        lblNegLimitColor.BackColor = ioStatusArray[(int)Advantech_PCIE.MotionIOBit.LMT_N] ? Color.Green : Color.Maroon;
                        lblPosLimColor.BackColor = ioStatusArray[(int)Advantech_PCIE.MotionIOBit.LMT_P] ? Color.Green : Color.Maroon;
                        lblServoHomeColor.BackColor = ioStatusArray[(int)Advantech_PCIE.MotionIOBit.ORG] ? Color.Green : Color.Maroon;
                    }

                    string str = ServoAxis.ToGetStatus();
                    if (str.Contains("ERROR_STOP"))
                    {
                        lblServoErrorColor.BackColor = Color.Green;
                    }
                    else
                    {
                        lblServoErrorColor.BackColor = Color.Maroon;
                    }
                    //double dActSpeed = 0;

                    //ServoAxis.GetActualVelocity(out dActSpeed);
                    //lbl_Servo_TargetPosition.Text = dActSpeed.ToString();
                    //if (actstatus.ToUpper().Contains("DISABLE"))
                    //{
                    //    lblServoDisableColor.BackColor = Color.Green;
                    //}
                    //else
                    //{
                    //    lblServoDisableColor.BackColor = Color.Maroon;
                    //}

                    //if (actstatus.ToUpper().Contains("HOMING"))
                    //{
                    //    lblServoHomeColor.BackColor = Color.Green;
                    //}
                    //else
                    //{
                    //    lblServoHomeColor.BackColor = Color.Maroon;
                    //}

                    //if (actstatus.ToUpper().Contains("ERROR"))
                    //{
                    //    lblServoErrorColor.BackColor = Color.Green;
                    //}
                    //else
                    //{
                    //    lblServoErrorColor.BackColor = Color.Maroon;
                    //}

                    if (actstatus.ToUpper().Contains("STA_AX_PTP_MOT") || actstatus.ToUpper().Contains("STA_AX_HOMING") || actstatus.ToUpper().Contains("STA_AX_EXT_JOG"))
                    {
                        lblServoRunningColor.BackColor = Color.Green;
                    }
                    else
                    {
                        lblServoRunningColor.BackColor = Color.Maroon;
                    }
                    if (ServoAxis.Type == MotorType.Servo)
                    {
                        if (!ioStatusArray[(int)Advantech_PCIE.MotionIOBit.SVON])
                        {
                            groupBox10.Enabled = false;
                        }
                        else
                        {
                            groupBox10.Enabled = true;
                        }
                        EnableServoControls();
                    }
                    else
                    {
                        if (!ioStatusArray[(int)Advantech_PCIE.MotionIOBit.SVON])
                        {
                            grbPTP.Enabled = false;
                            groupBox8.Enabled = false;
                            groupBox11.Enabled = false;
                            groupBox10.Enabled = false;
                        }
                        else
                        {
                            grbPTP.Enabled = false;
                            groupBox8.Enabled = true;
                            groupBox11.Enabled = false;
                            groupBox10.Enabled = false;
                        }
                    }
                    #region CONVEYOR STEPPER
                    if (tabControl2.SelectedIndex == 2) // FOR STEPPER CONVEYOR TAB
                    {
                        UpdateConvStepperStatus();
                    }

                    #endregion

                    #region OPT lightcontrol
                    COMPortObj = ObjectList.COMObj[(int)((dynamic)cmbCOMPort.SelectedItem).Key];
                    if (COMPortObj != null && COMPortObj.OPT_Connection_Status)
                    {
                        lblOPTConStatus.BackColor = Color.Green;
                        btnOPTConnect.Enabled = false;
                        btnOPTTrigger.Enabled = true;
                    }
                    else
                    {
                        lblOPTConStatus.BackColor = Color.Maroon;
                        btnOPTConnect.Enabled = true;
                        btnOPTTrigger.Enabled = false;
                    }
                    #endregion

                }
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "ManualScreen", "", ex.Message, ex.ToString());
            }
        }

        private void btnptpStop_Click(object sender, EventArgs e)
        {
            try
            {
                if (ServoAxis != null)
                {
                    ServoAxis.Stop();
                }
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "ManualScreen", "", ex.Message, ex.ToString());
            }
        }



        private void btnWorkConStart_Click(object sender, EventArgs e)
        {

        }
        DynamicVacuum VacForm = new DynamicVacuum();
        DynamicCylinder CylForm = new DynamicCylinder();

        private void ManualScreen_Load(object sender, EventArgs e)
        {
            try
            {
                // GlobalVariable.g_lstAlarmInfo[(int)DIDO.ECode.Button_Picking_Timeout_Error].AlarmHappen = true;
                if (ServoAxis != null)
                {
                    ServoAxis = UIGlobalVariable.MotorObj[0];
                }
                //txtServoX_Targetposition.KeyPress += GlobalVariable.AllowOnlyDecimal_TextBox;
                //txtServoX_Targetspeed.KeyPress += GlobalVariable.AllowOnlyDecimal_TextBox;
                //txtHome_Velocity.KeyPress += GlobalVariable.AllowOnlyDecimal_TextBox;
                //txtptppositionx.KeyPress += GlobalVariable.AllowOnlyDecimal_TextBox;
                //txtptpspeedx.KeyPress += GlobalVariable.AllowOnlyDecimal_TextBox;

                CylForm.TopLevel = false;
                CylForm.FormBorderStyle = FormBorderStyle.None;
                CylForm.Dock = DockStyle.Fill;
                PnlCylinderMain.Controls.Add(CylForm);
                CylForm.Show();

                VacForm.TopLevel = false;
                VacForm.FormBorderStyle = FormBorderStyle.None;
                VacForm.Dock = DockStyle.Fill;
                PnlVacuumMain.Controls.Add(VacForm);
                VacForm.Show();
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "ManualScreen", "", ex.Message, ex.ToString());
            }
        }

        private void btnConDryrun_Click(object sender, EventArgs e)
        {

        }

        private void label57_Click(object sender, EventArgs e)
        {

        }

        private void label55_Click(object sender, EventArgs e)
        {

        }

        private void btnConStop_Click(object sender, EventArgs e)
        {

        }

        private void btnWorkConStop_Click(object sender, EventArgs e)
        {

        }

        //private void btnptpplusx_Click(object sender, EventArgs e)
        //{
        //    try
        //    {
        //        double dTargetPos = 0;
        //        if (txtptppositionx.Text.Trim() == "")
        //        {
        //            MessageBox.Show("Please Enter Position", "Manual Screen", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //            return;
        //        }
        //        if (txtptpspeedx.Text.Trim() == "")
        //        {
        //            MessageBox.Show("Please Enter Speed", "Manual Screen", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //            return;
        //        }

        //        if (ServoAxis != null)
        //        {
        //            if (!string.IsNullOrEmpty(txtptppositionx.Text))
        //            {
        //                dTargetPos = Convert.ToDouble(txtptppositionx.Text);
        //                if (double.TryParse(txtptpspeedx.Text, out double speedValue))
        //                {
        //                    btnptpplusx.Enabled = false;
        //                    if (!ServoAxis.Move_Rel(dTargetPos, speedValue, GlobalVariable.g_lstAxisConfig[axisindex].Acc, 
        //                        GlobalVariable.g_lstAxisConfig[axisindex].DeAcc, 5000, false))
        //                    {
        //                        //Logger.WriteLog("Device_Interface", "jogfrwrd()", "PCIE-1203_Interface", "Exception Error", es.ToString());
        //                    }
        //                    lbl_Servo_TargetPosition.Text = dTargetPos.ToString();
        //                    btnptpplusx.Enabled = true;
        //                }
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        Logger.WriteLog(Logger.LogType.Error, "ManualScreen", "", ex.Message, ex.ToString());
        //    }
        //}

        //private void btnptpminx_Click(object sender, EventArgs e)
        //{
        //    try
        //    {
        //        double dTargetPos = 0;
        //        if (txtptppositionx.Text.Trim() == "")
        //        {
        //            MessageBox.Show("Please Enter Position", "Manual Screen", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //            return;
        //        }
        //        if (txtptpspeedx.Text.Trim() == "")
        //        {
        //            MessageBox.Show("Please Enter Speed", "Manual Screen", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //            return;
        //        }

        //        if (ServoAxis != null)
        //        {
        //            if (!string.IsNullOrEmpty(txtptppositionx.Text))
        //            {
        //                dTargetPos = Convert.ToDouble(txtptppositionx.Text);
        //                if (double.TryParse(txtptpspeedx.Text, out double speedValue))
        //                {
        //                    btnptpplusx.Enabled = false;
        //                    if (!ServoAxis.Move_Rel(- dTargetPos, speedValue, GlobalVariable.g_lstAxisConfig[axisindex].Acc, 
        //                        GlobalVariable.g_lstAxisConfig[axisindex].DeAcc, 5000, false))
        //                    {
        //                        //Logger.WriteLog("Device_Interface", "jogfrwrd()", "PCIE-1203_Interface", "Exception Error", es.ToString());
        //                    }
        //                    lbl_Servo_TargetPosition.Text = dTargetPos.ToString();
        //                    btnptpplusx.Enabled = true;
        //                }
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        Logger.WriteLog(Logger.LogType.Error, "ManualScreen", "", ex.Message, ex.ToString());
        //    }
        //}


        private void btnJogForward_MouseDown(object sender, MouseEventArgs e)
        {
            try
            {
                if (ServoAxis != null)
                {
                    if (txtJogSpeed.Text.Trim() == "")
                    {
                        MessageBox.Show("Please Enter Speed", "Manual Screen", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    if (Convert.ToDouble(txtJogSpeed.Text) > 0 && Convert.ToDouble(txtJogSpeed.Text) <= ConfigGlobalClass.g_lstAxisConfig[axisindex].HomingSpeed)
                    {
                        ServoAxis.Jog(0, Convert.ToDouble(txtJogSpeed.Text), ConfigGlobalClass.g_lstAxisConfig[axisindex].Acc, ConfigGlobalClass.g_lstAxisConfig[axisindex].DeAcc);
                    }
                    else
                    {
                        MessageBox.Show("Please Enter Speed greater than 0 and less than Axis Parameter speed", "Manual Screen", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    //ServoAxis.Jog(0, Convert.ToDouble(txtJogSpeed.Text), GlobalVariable.g_lstAxisConfig[axisindex].Acc, GlobalVariable.g_lstAxisConfig[axisindex].DeAcc);
                }
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "ManualScreen", "", ex.Message, ex.ToString());
            }
        }

        private void btnJogForward_MouseUp(object sender, MouseEventArgs e)
        {
            try
            {
                if (ServoAxis != null)
                {
                    ServoAxis.StopJog();
                    ServoAxis.Stop();
                }
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "ManualScreen", "", ex.Message, ex.ToString());
            }
        }

        private void btnJogReverse_MouseDown(object sender, MouseEventArgs e)
        {
            try
            {
                if (ServoAxis != null)
                {
                    if (txtJogSpeed.Text.Trim() == "")
                    {
                        MessageBox.Show("Please Enter Speed", "Manual Screen", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    if (Convert.ToDouble(txtJogSpeed.Text) > 0 && Convert.ToDouble(txtJogSpeed.Text) <= ConfigGlobalClass.g_lstAxisConfig[axisindex].HomingSpeed)
                    {
                        ServoAxis.Jog(1, Convert.ToDouble(txtJogSpeed.Text), ConfigGlobalClass.g_lstAxisConfig[axisindex].Acc, ConfigGlobalClass.g_lstAxisConfig[axisindex].DeAcc);
                    }
                    else
                    {
                        MessageBox.Show("Please Enter Speed greater than 0 and less than Axis Parameter speed", "Manual Screen", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    //ServoAxis.Jog(1, Convert.ToDouble(txtJogSpeed.Text), GlobalVariable.g_lstAxisConfig[axisindex].Acc, GlobalVariable.g_lstAxisConfig[axisindex].DeAcc);
                }
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "ManualScreen", "", ex.Message, ex.ToString());
            }
        }

        private void btnJogReverse_MouseUp(object sender, MouseEventArgs e)
        {
            try
            {
                if (ServoAxis != null)
                {
                    ServoAxis.StopJog();
                    ServoAxis.Stop();
                }
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "ManualScreen", "", ex.Message, ex.ToString());
            }
        }

        private void PnlVacuumMain_Paint(object sender, PaintEventArgs e)
        {

        }

        private void HandleGlobalError(ErrorInfo info)
        {
            richTextBoxStatus.Clear();
            richTextBoxStatus.ReadOnly = true;
            richTextBoxStatus.BorderStyle = BorderStyle.None;



            if (info.Exception != null)
            {
                AppendText("Function Name: ", info.FunctionName);
                AppendText("\nI/O Name: ", info.IOName);
                AppendText("\nException: ", info.Message);
            }
            else if (info.ErrorCode != "0")
            {
                AppendText("Function Name: ", info.FunctionName);
                AppendText("\nI/O Name: ", info.IOName);
                AppendText("\nMessage: ", info.Message);
                AppendText("\nError Code: ", info.ErrorCode);
            }
        }

        void AppendText(string stsHeader, string stsMessage)
        {
            richTextBoxStatus.SelectionColor = Color.Blue;
            richTextBoxStatus.SelectionFont = new Font(richTextBoxStatus.Font, FontStyle.Bold);
            richTextBoxStatus.AppendText(stsHeader);
            //richTextBoxStatus.SelectionColor = (info.ErrorCode == "0") ? Color.Black : Color.Red;
            richTextBoxStatus.SelectionFont = new Font(richTextBoxStatus.Font, FontStyle.Regular);
            richTextBoxStatus.AppendText(stsMessage);
        }

        private void tabControl2_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (tabControl2.SelectedIndex == 1)
                {
                    //ServoAxis = UIGlobalVariable.MotorObj[stepperIndex + GlobalVariable.ServoRows.Count()];
                }


                if (tabControl2.SelectedTab != tabPageVacuum)
                {
                    VacForm.btnCloseAll_Click(null, null);
                }

                if (tabControl2.SelectedTab != tabPageCylinder)
                {
                    CylForm.btnCloseAll_Click(null, null);
                }
                if (tabControl2.SelectedIndex == 4)
                {
                    if (!ObjectList.Robot.IsConnected)
                    {
                        btnRBTtrigger.Enabled = true;
                        lblrobotconnstatus.BackColor = Color.Lime;
                    }
                    else
                    {
                        btnRBTtrigger.Enabled = false;
                        lblrobotconnstatus.BackColor = Color.Maroon;
                    }
                }
                if (tabControl2.SelectedIndex == 5)
                {
                    TCPObj = ObjectList.CCDObj[(int)((dynamic)cmbCCD.SelectedItem).Key];
                    if (TCPObj != null && TCPObj.IsConnected)
                    {
                        lblCCDConnStatus.BackColor = Color.Lime;
                        btnCCDTrigger.Enabled = true;
                    }
                    else
                    {
                        lblCCDConnStatus.BackColor = Color.Maroon;
                        btnCCDTrigger.Enabled = false;
                    }
                }
                if (tabControl2.SelectedIndex == 6)
                {
                    if (cmbCOMPort.SelectedItem == null)
                        return;


                    if (UIGlobalVariable.lightcontrol_recipe.Count > 0)
                    {
                        AddColourCodesToCombo();
                        cmbOPTSend.SelectedIndex = 0;
                    }
                    else
                    {
                        cmbOPTSend.Items.Clear();
                        MessageBox.Show("Recipe is not configured for selected light control ");
                        return;
                    }
                }
                if (tabControl2.SelectedIndex == 7)
                {
                    TCPObj = ObjectList.CCDObj[(int)((dynamic)cmbScanner.SelectedItem).Key];
                    if (TCPObj != null && TCPObj.IsConnected)
                    {
                        lblScanrConStatus.BackColor = Color.Lime;
                        btnScannerTrigger.Enabled = true;

                    }
                    else
                    {
                        lblScanrConStatus.BackColor = Color.Maroon;
                        btnScannerTrigger.Enabled = false;
                    }
                }

            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "ManualScreen", "", ex.Message, ex.ToString());
            }
        }

        private void btnPTP_Move_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtPTP_Start.Text.Trim() == "")
                {
                    MessageBox.Show("Please enter start position", "Manual Screen", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                if (txtPTP_End.Text.Trim() == "")
                {
                    MessageBox.Show("Please enter end position", "Manual Screen", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                if (txtPTP_Speed.Text.Trim() == "")
                {
                    MessageBox.Show("Please enter speed", "Manual Screen", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                if (Convert.ToDouble(txtPTP_Speed.Text) > 0 && Convert.ToDouble(txtPTP_Speed.Text) <= ConfigGlobalClass.g_lstAxisConfig[axisindex].HomingSpeed)
                {
                    if (ServoAxis != null)
                    {
                        Task.Run(() => MovePTP());
                    }
                }
                else
                {
                    MessageBox.Show("Please Enter Speed greater than 0 and less than Axis Parameter speed", "Manual Screen", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                //if (ServoAxis != null)
                //{
                //    Task.Run(() => MovePTP());
                //}

            }
            catch (Exception)
            {

                //throw;
            }
        }

        public async Task MovePTP()
        {
            try
            {
                double dTargetstart = 0;
                double dTargetend = 0;
                double speedValue = 0;
                int iteration = Convert.ToInt32(txtIteration.Text.Trim());
                int waittime = Convert.ToInt32(txtWait.Text.Trim());
                int Maxptpwaitingtime = int.Parse(ConfigurationManager.AppSettings["PtpWaitingTime"]);
                int Maxptpiterationcount = int.Parse(ConfigurationManager.AppSettings["PtpIterationCount"]);
                if (0 < waittime && waittime > Maxptpwaitingtime)
                {
                    MessageBox.Show($"Please enter Waiting time greater than 0 Less than {Maxptpwaitingtime}", "Manual Screen", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                if (0 < iteration && iteration > Maxptpiterationcount)
                {
                    MessageBox.Show($"Please enter Iteration count greater than 0 Less than {Maxptpiterationcount}", "Manual Screen", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                for (int i = 0; i < iteration; i++)
                {
                    if (isstoped)
                    {
                        isstoped = false;
                    }
                    dTargetstart = Convert.ToDouble(txtPTP_Start.Text);
                    speedValue = Convert.ToDouble(txtPTP_Speed.Text);
                    if (ServoAxis.Move_Abs(dTargetstart, speedValue, ConfigGlobalClass.g_lstAxisConfig[axisindex].Acc, ConfigGlobalClass.g_lstAxisConfig[axisindex].DeAcc, 15000, true))
                    {
                        //lbl_Servo_TargetPosition.Text = dTargetstart.ToString();
                    }
                    else
                    {
                        return;
                    }


                    await Task.Delay(waittime * 1000);


                    dTargetend = Convert.ToDouble(txtPTP_End.Text);
                    speedValue = Convert.ToDouble(txtPTP_Speed.Text);

                    if (ServoAxis.Move_Abs(dTargetend, speedValue, ConfigGlobalClass.g_lstAxisConfig[axisindex].Acc, ConfigGlobalClass.g_lstAxisConfig[axisindex].DeAcc, 15000, true))
                    {
                        //lbl_Servo_TargetPosition.Text = dTargetstart.ToString();
                    }
                    else
                    {
                        return;
                    }

                    await Task.Delay(waittime * 1000);

                }

                MessageBox.Show("Point To Point Process Completed", "Manual Screen", MessageBoxButtons.OK, MessageBoxIcon.Information);



            }
            catch (Exception)
            {

                //throw;
            }
        }

        private void btnPTP_Stop_Click(object sender, EventArgs e)
        {
            try
            {
                isstoped = true;
                ServoAxis.Stop();
            }
            catch (Exception)
            {

                //throw;
            }
        }

        #region Robot Functions

        private void cmbRBTmodeselect_SelectedIndexChanged(object sender, EventArgs e)
        {
            int RoboSelectionMode;
            try
            {
                if (GlobalClass.g_bMachineMode == OperationMode.DryRun)
                {
                    RoboSelectionMode = 1;
                }
                else
                {
                    RoboSelectionMode = 0;
                }
                if (cmbRBTmodeselect.SelectedIndex == 0)
                {
                    txtsendrobotcommand.Text = $"AUTO_MODE,1,0,Auto_mode_Selected,999.999,{RoboSelectionMode},999.999,999.999," +
                        $"999.999,999.999,{DateTime.Now.ToString("dd/MM/yyyy_HH:mm:ss:ffff")},IN,END";
                }
                else if (cmbRBTmodeselect.SelectedIndex == 1)
                {
                    txtsendrobotcommand.Text = $"MANUAL_MODE,1,0,Manual_mode_Selected,999.999,999.999,999.999,999.999," +
                        $"999.999,999.999,{DateTime.Now.ToString("dd/MM/yyyy_HH:mm:ss:ffff")},IN,END";
                }
                else if (cmbRBTmodeselect.SelectedIndex == 2)
                {
                    txtsendrobotcommand.Text = $"INITIALIZATION_MODE,1,0,Initialization_mode_Selected,1,999.999,999.999,999.999," +
                        $"999.999,999.999,{DateTime.Now.ToString("dd/MM/yyyy_HH:mm:ss:ffff")},IN,END";
                }
                else if (cmbRBTmodeselect.SelectedIndex == 3)
                {
                    txtsendrobotcommand.Text = $"CALIBRATION_MODE,1,0,Calibration_mode_Selected,999.999,999.999,999.999,999.999," +
                        $"999.999,999.999,{DateTime.Now.ToString("dd/MM/yyyy_HH:mm:ss:ffff")},IN,END";
                }
                else if (cmbRBTmodeselect.SelectedIndex == 4)
                {
                    txtsendrobotcommand.Text = $"RECIPE_MODE,1,0,Recipe_mode_Selected,999.999,999.999,999.999,999.999," +
                        $"999.999,999.999,{DateTime.Now.ToString("dd/MM/yyyy_HH:mm:ss:ffff")},IN,END";
                }
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "ManualScreen", "", ex.Message, ex.ToString());
            }
        }

        private void btnconnect_Click(object sender, EventArgs e)
        {
            try
            {
                Robot.RbtResetProgram();

                if (!ObjectList.Robot.IsConnected)
                {
                    if (ObjectList.Robot.Connect() && ObjectList.RobotSts.Connect() && ObjectList.RobotErr.Connect())
                    {
                        btnRBTtrigger.Enabled = true;
                        lblrobotconnstatus.BackColor = Color.Lime;
                    }
                    else
                    {
                        btnRBTtrigger.Enabled = false;
                        lblrobotconnstatus.BackColor = Color.Maroon;
                    }
                }
                else
                {
                    btnRBTtrigger.Enabled = true;
                    lblrobotconnstatus.BackColor = Color.Lime;
                }

            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "ManualScreen", "", ex.Message, ex.ToString());
            }
        }

        private void btnRBTtrigger_Click(object sender, EventArgs e)
        {
            try
            {

                if (cmbRBTmodeselect.SelectedIndex == 2)
                {
                    RoboResult = ObjectList.Robot.RobotSendandReceivesync(txtsendrobotcommand.Text, UIGlobalVariable.g_RobotretryCount);
                }
                else
                {
                    RoboResult = ObjectList.Robot.RobotSendandReceivesync(txtsendrobotcommand.Text, UIGlobalVariable.g_RobotretryCount, false, true);

                }

                if (!string.IsNullOrEmpty(RoboResult))
                {
                    if (RoboResult.ToLower() == "timeout")
                    {
                        AlarmHelper.TriggerAlarmAsync(ECode.Robot_Receive_TimeOut_Error, true, 1);
                        return;
                    }
                    else if (RoboResult.ToLower() == "alarm")
                    {
                        AlarmHelper.TriggerAlarmAsync(ECode.Robot_Alarm_Error, true, 1);
                        return;
                    }
                    //if (RoboResult.Split(',')[0].ToUpper() == cmbRBTmodeselect.SelectedValue.ToString().ToUpper())
                    {
                        txtreceivecommnd.Text = RoboResult;
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "ManualScreen", "", ex.Message, ex.ToString());
            }
        }

        private void btnDisConnect_Click(object sender, EventArgs e)
        {
            try
            {
                if (ObjectList.Robot.IsConnected)
                {
                    ObjectList.Robot.Disconnect();
                    ObjectList.RobotSts.Disconnect();
                    ObjectList.RobotErr.Disconnect();
                    lblrobotconnstatus.BackColor = Color.Maroon;
                    btnRBTtrigger.Enabled = false;
                }
                else
                {
                    MessageBox.Show("Robot is already disconnected", "Manual Screen", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }


            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "ManualScreen", "", ex.Message, ex.ToString());
            }
        }
        #endregion

        #region Vision Functions

        /// <summary>
        /// Connect CCD
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnCCDConnect_Click(object sender, EventArgs e)
        {
            try
            {
                //TCPObj = ObjectList.CCDObj[cmbCCD.SelectedIndex];
                if (cmbCCD.SelectedItem != null)
                {
                    TCPObj = ObjectList.CCDObj[(int)((dynamic)cmbCCD.SelectedItem).Key];
                }
                else
                {
                    MessageBox.Show("can't connect !. selected item is empty");
                    return;
                }

                if (!TCPObj.IsConnected)
                {
                    if (TCPObj.Connect())
                    {
                        btnCCDTrigger.Enabled = true;
                        lblCCDConnStatus.BackColor = Color.Lime;
                    }
                    else
                    {
                        btnCCDTrigger.Enabled = false;
                        lblCCDConnStatus.BackColor = Color.Maroon;
                        MessageBox.Show("Connection failed", "TCP Connect", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }
                else
                {
                    lblCCDConnStatus.BackColor = Color.Lime;
                }

            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "ManualScreen", "", ex.Message, ex.ToString());
            }
        }

        /// <summary>
        /// Trigger CCD Commands
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnCCDTrigger_Click(object sender, EventArgs e)
        {
            try
            {
                if (!TCPObj.IsConnected)
                {
                    MessageBox.Show("Connection failed", "TCP Trigger", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (!string.IsNullOrEmpty(txtSendCmd.Text))
                {
                    txtRecivdCmd.Text = "";

                    if (TCPObj.Send(txtSendCmd.Text.Trim()))
                    {
                        Thread.Sleep(100);
                        string ScnrResult = TCPObj.Receive(600001);
                        txtRecivdCmd.Text = ScnrResult;
                    }
                }
                else
                {
                    MessageBox.Show("Send is empty", "TCP Trigger", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "ManualScreen", "", ex.Message, ex.ToString());
            }
        }

        private void btnCamDisConnect_Click(object sender, EventArgs e)
        {
            TCPObj.Disconnect();
            btnCCDTrigger.Enabled = false;
            lblCCDConnStatus.BackColor = Color.Maroon;
        }
        #endregion

        #region Scanner Functions

        /// <summary>
        /// Connect Scanner
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnScannerConnect_Click(object sender, EventArgs e)
        {
            try
            {
                //TCPObj = ObjectList.ScnrObj[cmbScanner.SelectedIndex];

                if (cmbScanner.SelectedItem != null)
                {
                    TCPObj = ObjectList.CCDObj[(int)((dynamic)cmbScanner.SelectedItem).Key];
                }
                else
                {
                    MessageBox.Show("can't connect !. selected item is empty");
                    return;
                }

                if (!TCPObj.IsConnected)
                {
                    if (TCPObj.Connect())
                    {
                        lblScanrConStatus.BackColor = Color.Lime;
                        btnScannerTrigger.Enabled = true;
                    }
                    else
                    {
                        lblScanrConStatus.BackColor = Color.Maroon;
                        btnScannerTrigger.Enabled = false;
                    }
                }
                else
                {
                    lblScanrConStatus.BackColor = Color.Lime;
                }

            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "ManualScreen", "", ex.Message, ex.ToString());
            }
        }

        /// <summary>
        /// Trigger Scanner
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnScannerTrigger_Click(object sender, EventArgs e)
        {
            try
            {
                if (!TCPObj.IsConnected)
                {
                    MessageBox.Show("Connection failed", "TCP Trigger", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (!string.IsNullOrEmpty(txtSendCmd.Text))
                {
                    txtRecivdCmd.Text = "";

                    if (TCPObj.Send(txtSendCmd.Text.Trim()))
                    {
                        Thread.Sleep(100);
                        string ScnrResult = TCPObj.Receive(600001);
                        txtRecivdCmd.Text = ScnrResult;
                    }
                }
                else
                {
                    MessageBox.Show("Send is empty", "TCP Trigger", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "ManualScreen", "", ex.Message, ex.ToString());
            }
        }

        private void btnScnrDisconnect_Click(object sender, EventArgs e)
        {
            try
            {
                TCPObj.Disconnect();
                btnScannerTrigger.Enabled = false;
                lblScanrConStatus.BackColor = Color.Maroon;

            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "ManualScreen", "", ex.Message, ex.ToString());
            }
        }
        #endregion

        #region OPT Related Functions

        private void btnOPTConnect_Click(object sender, EventArgs e)
        {
            try
            {
                //COMPortObj = ObjectList.COMObj[cmbCOMPort.SelectedIndex];

                if (cmbCOMPort.SelectedItem != null)
                {
                    COMPortObj = ObjectList.COMObj[(int)((dynamic)cmbCOMPort.SelectedItem).Key];
                    //btnOPTTrigger.Enabled = true;
                }
                else
                {
                    //btnOPTTrigger.Enabled = false;
                    MessageBox.Show("can't connect !. selected item is empty");
                    return;
                }

                if (COMPortObj != null && !COMPortObj.Connect_OPT())
                {
                    //btnOPTTrigger.Enabled = false; 
                    MessageBox.Show("OPT Controller Connection Failed !", "OPT Connection", MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "ManualScreen", "", ex.Message, ex.ToString());
            }
        }

        private void btnOPTTrigger_Click(object sender, EventArgs e)
        {
            try
            {
                COMPortObj = ObjectList.COMObj[cmbCOMPort.SelectedIndex];
                string selectedColour = cmbOPTSend.SelectedItem.ToString();

                List<int> values = UIGlobalVariable.lightcontrol_recipe[selectedColour];
                if (values.Count < 4)
                {
                    MessageBox.Show("Not enough values for selected colour!");
                    return;
                }

                if (COMPortObj != null &&
                    !COMPortObj.Write_OPT(values[0], values[1], values[2], values[3]))
                {
                    MessageBox.Show("OPT Controller Send Failed !", "OPT Connection",
                                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }

            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "ManualScreen", "", ex.Message, ex.ToString());
            }
        }

        private void btnOPTDisconnect_Click(object sender, EventArgs e)
        {
            try
            {
                COMPortObj = ObjectList.COMObj[cmbCOMPort.SelectedIndex];

                if (COMPortObj != null && !COMPortObj.Disconnect_OPT())
                {
                    MessageBox.Show("OPT Controller Connection Failed !", "OPT Connection", MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
                //else
                //{
                //    btnOPTTrigger.Enabled = false;
                //}
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "ManualScreen", "", ex.Message, ex.ToString());
            }
        }

        private void cmbOPTSend_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        #endregion

        #region SFC & PDCA Functions

        private void btnSFCConnect_Click(object sender, EventArgs e)
        {
            try
            {
                if (!ObjectList.SFC.IsConnected)
                {
                    if (ObjectList.SFC.Connect())
                    {
                        lblSFCConStatus.BackColor = Color.Lime;
                    }
                    else
                    {
                        lblSFCConStatus.BackColor = Color.Maroon;
                    }
                }
                else
                {
                    lblSFCConStatus.BackColor = Color.Lime;
                }
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "ManualScreen", "", ex.Message, ex.ToString());
            }
        }

        private void btnSFCTrigger_Click(object sender, EventArgs e)
        {
            try
            {

            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "ManualScreen", "", ex.Message, ex.ToString());
            }
        }

        private void btnSFCDisConnect_Click(object sender, EventArgs e)
        {
            try
            {
                ObjectList.SFC.Disconnect();
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "ManualScreen", "", ex.Message, ex.ToString());
            }
        }

        #endregion




        #region CONVEYOR STEPPER 


        public void LoadConveyorMotor()
        {
            cmbConveyorStepperCombo.SelectedIndexChanged -= cmbConveyorStepperCombo_SelectedIndexChanged;

            if (StepperObjects.StepperMotorObj != null &&
                StepperObjects.StepperMotorObj.Count > 0 &&
                cmbConveyorStepperCombo != null)
            {
                var motorList = StepperObjects.StepperMotorObj
                    .Where(x => x.Value.AxisEnabled == false)
                    .Select(kv => new
                    {
                        Key = kv.Key,
                        Motor = (IO_Stepper.IO_Stepper)kv.Value.StepperInstance,
                        Name = (IO_Stepper.IO_Stepper)kv.Value.StepperInstance != null ?
            kv.Value.MotorName : "Unnamed Motor"
                    }).ToList();
                cmbConveyorStepperCombo.DataSource = motorList;
                cmbConveyorStepperCombo.DisplayMember = "Name";
                cmbConveyorStepperCombo.ValueMember = "Key";
                if (motorList.Count > 0)
                {
                    cmbConveyorStepperCombo.SelectedIndex = 0;
                    cmbConveyorStepperCombo_SelectedIndexChanged(cmbConveyorStepperCombo,
                    EventArgs.Empty);
                }
                else
                {
                    tabControl2.TabPages.RemoveByKey("tabPageStepper");
                }
            }
            groupBox40.Enabled = false;
            cmbConveyorStepperCombo.SelectedIndexChanged += cmbConveyorStepperCombo_SelectedIndexChanged;
        }

        private void cmbConveyorStepperCombo_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateConvStepperStatus();
        }

        private void Conv_Forward_Click(object sender, EventArgs e)
        {
            var stepper = GetSelectedStepper();
            if (stepper != null)
            {
                if (!stepper.AlarmHappen)
                {
                    MessageBox.Show("Clear Alarm!", "", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }
                bool success = stepper.Forward();
            }
        }

        private void Conv_Reverse_Click(object sender, EventArgs e)
        {
            var stepper = GetSelectedStepper();
            if (stepper != null)
            {
                if (!stepper.AlarmHappen)
                {
                    MessageBox.Show("Clear Alarm!", "", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }

                bool success = stepper.Reverse();
            }
        }

        private void Conv_Stop_Click(object sender, EventArgs e)
        {
            var stepper = GetSelectedStepper();
            if (stepper != null)
            {
                bool success = stepper.Stop();
            }
        }

        private void Conv_Reset_Click(object sender, EventArgs e)
        {
            var stepper = GetSelectedStepper();
            if (stepper != null)
            {
                bool success = stepper.AlarmReset();
            }
        }

        private IO_Stepper.IO_Stepper GetSelectedStepper()
        {
            var selectedItem = cmbConveyorStepperCombo.SelectedItem;
            if (selectedItem != null)
            {
                // Your DataSource is an anonymous type: { Key, MotorName, Stepper }
                dynamic item = selectedItem;
                return item.Motor;
            }
            return null;
        }
        private void UpdateConvStepperStatus()
        {
            if (cmbConveyorStepperCombo.SelectedItem is object selected)
            {
                var stepper = ((dynamic)selected).Motor;

                bool alarm = !stepper.AlarmHappen;

                Conv_Status.BackColor = alarm ? Color.Maroon : Color.Lime;
                Conv_Status.ForeColor = Color.Black;
                Conv_Status.Text = alarm ? "Alarm !" : "Ready";
            }
        }

        #endregion

        private void txtServoX_Targetposition_KeyPress(object sender, KeyPressEventArgs e)
        {
            TextBox txt = sender as TextBox;
            UIHelper.ApplyTextBoxConfig(txt, "MCpositionLen", e, allowDecimal: true, allowMinus: true);
        }

        private void txtServoX_Targetspeed_KeyPress(object sender, KeyPressEventArgs e)
        {
            TextBox txt = sender as TextBox;
            UIHelper.ApplyTextBoxConfig(txt, "MCSpeedLen", e, allowDecimal: false, allowMinus: false);
        }

        private void txtHome_Velocity_KeyPress(object sender, KeyPressEventArgs e)
        {
            TextBox txt = sender as TextBox;
            UIHelper.ApplyTextBoxConfig(txt, "HCVelocityLen", e, allowDecimal: false, allowMinus: false);
        }

        private void txtJogSpeed_KeyPress(object sender, KeyPressEventArgs e)
        {
            TextBox txt = sender as TextBox;
            UIHelper.ApplyTextBoxConfig(txt, "JCSpeedLenLen", e, allowDecimal: false, allowMinus: false);
        }

        private void txtPTP_Start_KeyPress(object sender, KeyPressEventArgs e)
        {
            TextBox txt = sender as TextBox;
            UIHelper.ApplyTextBoxConfig(txt, "PPCStartPositionLen", e, allowDecimal: true, allowMinus: true);
        }

        private void txtPTP_End_KeyPress(object sender, KeyPressEventArgs e)
        {
            TextBox txt = sender as TextBox;
            UIHelper.ApplyTextBoxConfig(txt, "PPCEndPositionLen", e, allowDecimal: true, allowMinus: true);
        }

        private void txtPTP_Speed_KeyPress(object sender, KeyPressEventArgs e)
        {
            TextBox txt = sender as TextBox;
            UIHelper.ApplyTextBoxConfig(txt, "PPCSpeedLen", e, allowDecimal: false, allowMinus: false);
        }

        private void txtWait_KeyPress(object sender, KeyPressEventArgs e)
        {
            TextBox txt = sender as TextBox;
            UIHelper.ApplyTextBoxConfig(txt, "PPCWaitLen", e, allowDecimal: false, allowMinus: false);
        }

        private void txtIteration_KeyPress(object sender, KeyPressEventArgs e)
        {
            TextBox txt = sender as TextBox;
            UIHelper.ApplyTextBoxConfig(txt, "PPCIterationLen", e, allowDecimal: false, allowMinus: false);
        }

        private void txtSpeed_CrrCny1_KeyPress(object sender, KeyPressEventArgs e)
        {
            TextBox txt = sender as TextBox;
            UIHelper.ApplyTextBoxConfig(txt, "CrrCynSpeedLen", e, allowDecimal: false, allowMinus: false);
        }

        private void txtHome_Velocity_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && (e.KeyCode == Keys.C || e.KeyCode == Keys.V || e.KeyCode == Keys.X))
            {
                e.SuppressKeyPress = true;
            }
        }

        private void cmbScanner_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                TCPObj = ObjectList.CCDObj[(int)((dynamic)cmbScanner.SelectedItem).Key];
                if (TCPObj.IsConnected)
                {
                    lblScanrConStatus.BackColor = Color.Lime;
                    btnScannerTrigger.Enabled = true;

                }
                else
                {
                    lblScanrConStatus.BackColor = Color.Maroon;
                    btnScannerTrigger.Enabled = false;
                }

            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "ManualScreen", "", ex.Message, ex.ToString());
            }
        }

        private void cmbCCD_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                TCPObj = ObjectList.CCDObj[(int)((dynamic)cmbCCD.SelectedItem).Key];
                if (TCPObj.IsConnected)
                {
                    lblCCDConnStatus.BackColor = Color.Lime;
                    btnCCDTrigger.Enabled = true;

                }
                else
                {
                    lblCCDConnStatus.BackColor = Color.Maroon;
                    btnCCDTrigger.Enabled = false;
                }

            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "ManualScreen", "", ex.Message, ex.ToString());
            }
        }

        private void cmbCOMPort_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void AddColourCodesToCombo()
        {
            foreach (var kv in UIGlobalVariable.lightcontrol_recipe)
            {
                cmbOPTSend.Items.Add(kv.Key);
            }
        }

        private void lblServoErrorColor_Click(object sender, EventArgs e)
        {

        }
    }
}


