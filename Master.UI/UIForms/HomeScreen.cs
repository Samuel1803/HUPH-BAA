using ExceptionLib;
using HelperClassLib;
using Master.Configuration;
using Master.SequenceHandler;
using Master.SharedUtilities;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Master.UI
{
    public partial class HomeScreen : Form
    {
        DateTime currentTime = DateTime.Now;

        public static string ShiftLAble;

        Image signal_on = Image.FromFile(@"ICO\signal_on.png");
        Image signal_off = Image.FromFile(@"ICO\signal_off.png");
        private static List<string> runninglogs;
        public static BindingList<string> RunningLog_lst = new BindingList<string>();
        private static bool dataBindingInProgress = false;
        public HomeScreen()
        {
            InitializeComponent();
            float xRatio = (float)Screen.PrimaryScreen.Bounds.Width / UIGlobalVariable.OrginalFormWidth;
            float yRatio = (float)Screen.PrimaryScreen.Bounds.Height / UIGlobalVariable.OrginalFormHeight;
            UIHelper.ResizeAllControls(this, xRatio, yRatio);
            ShiftLAble = lblShift.Text;
            label2.Left = (pnlMachineHealth.ClientSize.Width - label2.Width) / 2;
            label4.Left = (pnlMachineStatus.ClientSize.Width - label4.Width) / 2;
            label1.Left = (panel1.ClientSize.Width - label1.Width) / 2;
            pnlMachineStatus.Cursor = System.Windows.Forms.Cursors.Arrow;
            //GetMachineHealth();
            this.lstRunningLog.DataSource = RunningLog_lst;

            #region CONNECTION STATUS GRID
            conectionStatusGrid.AutoGenerateColumns = true; // or add manually
            conectionStatusGrid.DataSource = RefreshConnectionStatus();
            conectionStatusGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // GRID CUSTOMIZE
            conectionStatusGrid.Columns[0].FillWeight = 30; // 30%
            conectionStatusGrid.Columns[1].FillWeight = 50; // 50%
            conectionStatusGrid.Columns[2].FillWeight = 20; // 20%           

            // Optional: ensure Status column is image column
            if (conectionStatusGrid.Columns["Status"] is DataGridViewImageColumn col)
            {
                col.ImageLayout = DataGridViewImageCellLayout.Zoom;
            }

            conectionStatusGrid.DefaultCellStyle.SelectionBackColor = conectionStatusGrid.DefaultCellStyle.BackColor;
            conectionStatusGrid.DefaultCellStyle.SelectionForeColor = conectionStatusGrid.DefaultCellStyle.ForeColor;
            #endregion
        }


        /// <summary>
        /// Home load function contain the things which needs to show at the time of form loading
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void HomeScreen_Load(object sender, EventArgs e)
        {
            //date.MaxDate = DateTime.Now;
            //date.Value = DateTime.Today;
            //comboShift.SelectedIndex = 0;            
            string shift = SqlUtility.GetCurrentShift();
            lblShift.Text = $" {shift}";
            GlobalClass.CurrentShift = shift.Trim();
            lstRunningLog.SelectionMode = SelectionMode.None;


        }

        private void GetMachineHealth()
        {
            TimeSpan totalTime = TimeSpan.FromHours((double)GlobalClass.Health.Totaltime);
            lblTotaltime.Text = $"{totalTime.Hours}h : {totalTime.Minutes}m : {totalTime.Seconds}s";

            TimeSpan MachineRuntime = TimeSpan.FromHours((double)GlobalClass.Health.Runtime);
            lblRunTime.Text = $"{MachineRuntime.Hours}h : {MachineRuntime.Minutes}m : {MachineRuntime.Seconds}s";

            TimeSpan MachineIdletime = TimeSpan.FromHours((double)GlobalClass.Health.Idletime);
            lblIdletime.Text = $"{MachineIdletime.Hours}h : {MachineIdletime.Minutes}m : {MachineIdletime.Seconds}s";

            TimeSpan MachineDowntime = TimeSpan.FromHours((double)GlobalClass.Health.Downtime);
            lblDowntime.Text = $"{MachineDowntime.Hours}h : {MachineDowntime.Minutes}m : {MachineDowntime.Seconds}s";
        }

        /// <summary>
        /// Function to get shift according to the current time
        /// </summary>
        /// <param name="currentTime"></param>
        /// <returns></returns>
        private string GetShift(DateTime currentTime)
        {
            if (currentTime.Hour >= 6 && currentTime.Hour <= 14)
            {
                return $"A";
            }
            else if (currentTime.Hour >= 14 && currentTime.Hour < 22)
            {
                return $"B";
            }
            else
            {
                return $"C";
            }
        }
        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            try
            {
                //UpdateRunningLog();
                Task.Run(() => ProcessLogInBackgroud());
                UpdateLiveAlarmGrid();
                UpdateMachineStatusLabels();
                HandleHomingEnable();
                GetMachineHealth();


                // to maintain the scroll position
                int scrollIndex = 0;
                if (conectionStatusGrid.FirstDisplayedScrollingRowIndex >= 0)
                    scrollIndex = conectionStatusGrid.FirstDisplayedScrollingRowIndex;

                //if (this.InvokeRequired)
                //{
                //    this.BeginInvoke(new Action(()=>conectionStatusGrid.DataSource = RefreshConnectionStatus()));
                //}
                conectionStatusGrid.DataSource = RefreshConnectionStatus();

                if (scrollIndex >= 0 && scrollIndex < conectionStatusGrid.Rows.Count)
                    conectionStatusGrid.FirstDisplayedScrollingRowIndex = scrollIndex;
            }
            catch (Exception)
            {

                throw;
            }
        }
        private void ProcessLogInBackgroud()
        {
            if (dataBindingInProgress)
            {
                return;
            }

            try
            {
                dataBindingInProgress = true;
                List<string> batch = new List<string>();
                string log;
                while (ExceptionLib.Logger.logQueue.TryDequeue(out log))
                {

                    batch.Add(log);
                    if (batch.Count >= 50)
                    {
                        break;
                    }
                    //while (RunningLog_lst.Count >= 20)
                    //{
                    //    RunningLog_lst.RemoveAt(0);
                    //}

                    //RunningLog_lst.Add(result);
                }
                if (batch.Count > 0)
                {
                    this.BeginInvoke(new Action(() =>
                    {
                        UpdateUI(batch);
                    }));
                }
            }
            catch (Exception)
            {
            }
            finally
            {
                dataBindingInProgress = false;
            }
        }
        private void UpdateUI(List<string> logs)
        {

            
            foreach (var log in logs)
            {
                while (RunningLog_lst.Count >= 20)
                {
                    RunningLog_lst.RemoveAt(RunningLog_lst.Count - 1);
                }
                RunningLog_lst.Insert(0, log);

            }
        }
        private void UpdateMachineStatusLabels()
        {
            try
            {
                txtMachineMode.Text = GlobalClass.g_bMachineMode.ToString();
                txtPasscnt.Text = UIGlobalVariable.dGlobal_Pass_count.ToString();
                txtFailcnt.Text = UIGlobalVariable.dGlobal_Reject_count.ToString();
                txtOverallcnt.Text = UIGlobalVariable.dGlobal_Total_count.ToString();
                txtyYeldcnt.Text = Math.Round(UIGlobalVariable.dGlobal_Yield_Count, 2) + " %";
                txtCycletime.Text = UIGlobalVariable.dGlobal_Cycle_time.ToString() + " S";

                txtUph.Text = "0.00";
                double uph = 0;
                if (UIGlobalVariable.dGlobal_Cycle_time > 0)
                {
                    uph = (3600 / UIGlobalVariable.dGlobal_Cycle_time); //GlobalVariable.dGlobal_Total_count / (GlobalVariable.dGlobal_Cycle_time / 60);
                }
                txtUph.Text = uph.ToString("0.00");
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "HomeScreen", "timer1_Tick", "Exception Error", ex.ToString());
                //throw;
            }
        }

        private void UpdateRunningLog()
        {
            //if (lstRunningLog.InvokeRequired)
            //{

            //    lstRunningLog.BeginInvoke(new Action(UpdateRunningLog));
            //    return;
            //}
            //try
            //{

                 //runninglogs = ExceptionLib.Logger.RunningLog_lst.Reverse().ToList();
                //this.lstRunningLog.DataSource = runninglogs;

                //lstRunningLog.DataSource = null;
                //lstRunningLog.DataSource = logs;
                //lstRunningLog.Refresh();
                //if (logs.Count > 0)
                //{
                //    lstRunningLog.TopIndex = 0;
                //    //lstRunningLog.TopIndex = lstRunningLog.Items.Count - 1; // Auto-scroll to last log
                //}

                //Application.DoEvents();
            //}
            //catch (Exception ex)
            //{
            //    Logger.WriteLog(Logger.LogType.Error, "HomeScreen", "", ex.Message, ex.ToString());
            //}
        }
        private void UpdateLiveAlarmGrid()
        {
            try
            {
                DataTable table = new DataTable();
                table.Columns.Add("Date And Time", typeof(string));
                table.Columns.Add("Code and Description", typeof(string));


                if (GlobalClass.g_lstAlarmInfo.Any(a => a.alarmHappen))
                {

                    foreach (var alarm in GlobalClass.g_lstAlarmInfo)
                    {
                        if (alarm.alarmHappen)
                        {
                            DataRow data = table.NewRow();
                            var cellValue = alarm.AlarmStartTime;
                            data[0] = cellValue.ToString();

                            string ErrorDes = "";
                            if (alarm.AlarmName != "")
                            {
                                ErrorDes = alarm.AlarmName + " - ";
                            }
                            ErrorDes = ErrorDes + alarm.AlarmMessage;

                            var cellValue1 = ErrorDes;
                            data[1] = cellValue1.ToString();
                            table.Rows.Add(data);
                        }
                    }
                }

                dgvAlarmlive.DataSource = table;
                dgvAlarmlive.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                // GRID CUSTOMIZE
                dgvAlarmlive.Columns[0].FillWeight = 30; // 30%
                dgvAlarmlive.Columns[1].FillWeight = 70; // 50%
            }
            catch (Exception ex) { }
        }

        private void HandleHomingEnable()
        {
            if (GlobalClass.current_MCStatus == MachineStatus.Homing)
            {
                this.Homing.Enabled = false;
            }
            else
            {
                if (GlobalClass.current_MCStatus == MachineStatus.Running)
                {
                    this.Homing.Enabled = false;
                }
                else
                {
                    this.Homing.Enabled = true;
                }
            }
        }
        private DataTable RefreshConnectionStatus()
        {
            var table = new DataTable();
            table.Columns.Add("Type");
            table.Columns.Add("Device");
            table.Columns.Add("Status", typeof(Image));


            // CCDs
            foreach (var kv in ObjectList.CCDObj)
            {
                table.Rows.Add("CCD", $"{kv.Value.ConnectionStrName}",
                    kv.Value.IsConnected ? signal_on : signal_off);
            }

            // Scanners
            foreach (var kv in ObjectList.ScnrObj)
            {
                table.Rows.Add("Scanner", $"{kv.Value.ConnectionStrName}",
                    kv.Value.IsConnected ? signal_on : signal_off);
            }

            // Robos
            foreach (var kv in ObjectList.RoboObj)
            {
                table.Rows.Add("Robot", $"{kv.Value.ConnectionStrName}",
                    kv.Value.IsConnected ? signal_on : signal_off);
            }

            // COMPORT

            foreach (var kv in ObjectList.COMObj)
            {
                table.Rows.Add("COM", $"{kv.Value.OPT_COM}",
                    kv.Value.OPT_Connection_Status ? signal_on : signal_off);
            }

            // MOTION CARD
            //**msraj: need to work
            bool motionCardConnectStatus = false;
            table.Rows.Add("Motion Card", "Advantech",
                    GlobalClass.g_CardInitSucc ? signal_on : signal_off);

            //**devchange: Add extra rows as per needed

            return table;
        }


        private async void Homing_Click(object sender, EventArgs e)
        {
            try
            {
                DialogResult result = MessageBox.Show("Do you want to start the Homing process", "Confirmation", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);
                if (result == DialogResult.OK)
                {
                    HandleHomingEnable();
                    await GlobalAutoSequenceExecutor.Homing();
                    HandleHomingEnable();
                    return;
                }

            }
            catch (Exception)
            {
                throw;
            }
        }

        private void lblShift_TextChanged(object sender, EventArgs e)
        {
            ShiftLAble = lblShift.Text;
        }


    }
}
