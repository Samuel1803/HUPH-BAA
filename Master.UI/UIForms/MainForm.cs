using ExceptionLib;
using Master.Configuration;
using Master.Repository;
using Master.SequenceHandler;
using Master.SharedUtilities;
using Master.UIForms;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace Master.UI
{
    public partial class MainForm : Form
    {
        public event EventHandler LoginSuccess;
        private Button currentActiveButton = null;
        public String RoboReceipePath = GlobalClass.g_sAppPath + @"\Data\RoboReceipe_Param.csv";

        public MainForm()
        {
            InitializeComponent();
            this.IsMdiContainer = true;
            float xRatio = (float)Screen.PrimaryScreen.Bounds.Width / UIGlobalVariable.OrginalFormWidth;
            float yRatio = (float)Screen.PrimaryScreen.Bounds.Height / UIGlobalVariable.OrginalFormHeight;
            UIHelper.ResizeAllControls(this, xRatio, yRatio);
            labelmachinename.Text = UIGlobalVariable.g_MachineName;
            labelprogram.Text = UIGlobalVariable.program;
            labelversion.Text = UIGlobalVariable.version;
            try
            {
                btn_home_Click(btn_home, EventArgs.Empty);
               // ReloadUIBasedOnRole(UIGlobalVariable.currentLoginMode);
            }
            catch (Exception)
            {

            }

            try
            {
                GlobalAutoSequenceExecutor.OnMachineStatusChanged += () => HandleButtonControl();
            }
            catch (Exception)
            {
                //throw;
            }
        }

        #region reload the UI based on the role 
        public void ReloadUIBasedOnRole(string currentLoginMode)
        {
            if (UIGlobalVariable.currentLoginMode == LoginMode.Admin.ToString())
            {
                switchUserToolStripMenuItem.Enabled = true;
                userManagementToolStripMenuItem.Enabled = true;
                btn_manual.Enabled = true;
                btn_database.Enabled = true;
            }
            else if (UIGlobalVariable.currentLoginMode == LoginMode.Engineering.ToString())
            {
                switchUserToolStripMenuItem.Enabled = true;
                userManagementToolStripMenuItem.Enabled = false;
                btn_manual.Enabled = false;
                btn_database.Enabled = false;
            }
            else if(UIGlobalVariable.currentLoginMode == LoginMode.Production.ToString())
            {
                switchUserToolStripMenuItem.Enabled = true;
                userManagementToolStripMenuItem.Enabled = false;
                btn_manual.Enabled = false;
                btn_database.Enabled = false;
            }
        }
        #endregion
        #region Enabling buttons
        public void Disablebuttons()
        {
            btn_home.Enabled = false;
            btn_alarm.Enabled = false;
            btn_manual.Enabled = false;
            btn_statistics.Enabled = false;
            btn_settings.Enabled = false;
            btn_database.Enabled = false;
        }

        #endregion

        #region enablebuttons
        public void enablebuttons()
        {
            btn_home.Enabled = true;
            btn_alarm.Enabled = true;
            btn_manual.Enabled = true;
            btn_statistics.Enabled = true;
            btn_settings.Enabled = true;
            btn_database.Enabled = true;


        }
        #endregion
        public void OpenChildForm(Form childForm)
        {

            if (ActiveMdiChild != null)
            {
                ActiveMdiChild.Close();
            }

            childForm.MdiParent = this;
            childForm.Location = new Point(1, 100);
            childForm.Show();
        }

        private void HighlightButton(Button clickedButton)
        {
            // Reset previous
            if (currentActiveButton != null)
            {
                clickedButton.FlatAppearance.BorderSize = 2;
                currentActiveButton.FlatAppearance.BorderColor = SystemColors.Control;

            }

            clickedButton.FlatStyle = FlatStyle.Flat;
            clickedButton.UseVisualStyleBackColor = false;
            clickedButton.FlatAppearance.BorderColor = Color.Red;
            clickedButton.FlatAppearance.BorderSize = 2;
            currentActiveButton = clickedButton;
        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            // close application 
            try
            {
                DialogResult dialogResult = MessageBox.Show("Are you Sure Want to Close the Application?", "Confirmation Box", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (dialogResult == DialogResult.Yes)
                {
                    ConfigGlobalClass.DIDO.WriteOPS(false, (int)EOutput.Main_Air_Val_On_Sigl);
                    ConfigGlobalClass.DIDO.WriteOPS(false, (int)EOutput.M_C_Lmp_On_Signl);
                    ConfigGlobalClass.DIDO.WriteOPS(false, (int)EOutput.Tower_Lmp_YW);
                    ConfigGlobalClass.ComObj.ServoOFF_All_Axis();
                    var result = ConfigGlobalClass.ComObj.CloseBoard();
                    Application.Exit();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Application Didn't Close Properly : " + ex);
            }
        }

        private void btn_minimise_Click(object sender, EventArgs e)
        {
            // minimise application 
            try
            {
                this.WindowState = FormWindowState.Minimized;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to minimise application : " + ex);
            }
        }

        public void btn_home_Click(object sender, EventArgs e)
        {
            if (Application.OpenForms.OfType<HomeScreen>().Any())
            {
                return;
            }
            HighlightButton(sender as Button);
            if (ActiveMdiChild != null)
            {
                ActiveMdiChild.Close();
            }
            panelContents.Visible = false;
            Form form_home = new HomeScreen();
            form_home.StartPosition = FormStartPosition.Manual;
            form_home.MdiParent = this;
            form_home.Dock = DockStyle.Fill;
            form_home.FormBorderStyle = FormBorderStyle.None;
            form_home.Show();
        }

        private void btn_alarm_Click(object sender, EventArgs e)
        {
            if (Application.OpenForms.OfType<AlarmScreen>().Any())
            {
                return;
            }
            HighlightButton(sender as Button);
            if (ActiveMdiChild != null)
            {
                ActiveMdiChild.Close();
            }
            panelContents.Visible = false;
            Form form_alarm = new AlarmScreen();
            form_alarm.MdiParent = this;
            form_alarm.StartPosition = FormStartPosition.Manual;
            form_alarm.FormBorderStyle = FormBorderStyle.None;
            form_alarm.Dock = DockStyle.Fill;
            form_alarm.Show();
        }

        private void btn_manual_Click(object sender, EventArgs e)
        {
            
            if (UIGlobalVariable.currentLoginMode == LoginMode.Admin.ToString())
            {
                panel1.Enabled = false;
                using (Login login = new Login("Please Enter Admin Password, To access Manual Screen"))
                {
                    login.ShowDialog();
                }
                panel1.Enabled = true;
                if (UIGlobalVariable.IsAdminLoginSuccess)
                {
                    if (Application.OpenForms.OfType<ManualScreen>().Any())
                    {
                        return;
                    }
                    HighlightButton(sender as Button);
                    if (ActiveMdiChild != null)
                    {
                        ActiveMdiChild.Close();
                    }
                    panelContents.Visible = false;
                    OpenManualScreen();
                    UIGlobalVariable.IsAdminLoginSuccess = false;
                }
            }
            CsvDataAccess.AuditLog(UIGlobalVariable.currentLoginMode, UIGlobalVariable.currentUserName, "Manual Screen Login",DateTime.Now, ConfigurationManager.AppSettings["LogFilePath"] + @"\AuditLog.csv");
        }

        private void OpenManualScreen()
        {
            Form form_manual = new ManualScreen();
            form_manual.MdiParent = this;
            form_manual.StartPosition = FormStartPosition.Manual;
            form_manual.FormBorderStyle = FormBorderStyle.None;
            form_manual.Dock = DockStyle.Fill;
            form_manual.Show();
        }

        private void btn_settings_Click(object sender, EventArgs e)
        {
            if (!CheckIfMenuAccessible("settings"))
            {
                return;
            }
            if (Application.OpenForms.OfType<Settings>().Any())
            {
                return;
            }
            HighlightButton(sender as Button);
            if (ActiveMdiChild != null)
            {
                ActiveMdiChild.Close();
            }
            panelContents.Visible = false;
            UIGlobalVariable.oldAxisData = XDocument.Load(UIGlobalVariable.Axis_Parameter_Setting_Path)
                            .ToString(SaveOptions.DisableFormatting);
            Form form_settings = new Settings();
            form_settings.MdiParent = this;
            form_settings.StartPosition = FormStartPosition.Manual;
            form_settings.Dock = DockStyle.Fill;
            form_settings.FormBorderStyle = FormBorderStyle.None;
            form_settings.Show();
        }

        private void btn_database_Click(object sender, EventArgs e)
        {
            
            if (UIGlobalVariable.currentLoginMode == LoginMode.Admin.ToString())
            {
                panel1.Enabled = false;
                using (Login login = new Login("Please Enter Admin Password, To access Recipe Screen"))
                {
                    login.ShowDialog();
                }
                panel1.Enabled = true;
                if (UIGlobalVariable.IsAdminLoginSuccess)
                {
                    if (!CheckIfMenuAccessible("recipe"))
                    {
                        return;
                    }
                    if (Application.OpenForms.OfType<RecipieForm>().Any())
                    {
                        return;
                    }
                    HighlightButton(sender as Button);
                    if (ActiveMdiChild != null)
                    {
                        ActiveMdiChild.Close();
                    }
                    UIGlobalVariable.oldrobotrecipedata = File.ReadAllText(RoboReceipePath);
                    LoadLightcontrolRecipe();
                    panelContents.Visible = false;
                    Form recipe = new RecipieForm();
                    recipe.MdiParent = this;
                    recipe.StartPosition = FormStartPosition.Manual;
                    recipe.Dock = DockStyle.Fill;
                    recipe.FormBorderStyle = FormBorderStyle.None;
                    recipe.Show();
                    UIGlobalVariable.IsAdminLoginSuccess = false;
                }
            }
            CsvDataAccess.AuditLog(UIGlobalVariable.currentLoginMode, UIGlobalVariable.currentUserName, "Manual Screen Login", DateTime.Now, ConfigurationManager.AppSettings["LogFilePath"] + @"\AuditLog.csv");
        }
        /// <summary>
        /// Button Image Sellection
        /// </summary>
        /// <param name="btnname">Button Name need to given</param>
        /// <param name="Mode">0-Normal , 1- Selection</param>

        private void SetIcon(string btnname, int Mode)
        {
            if (Mode == 0)
            {
                if (btnname == "")
                {

                }
            }
            else
            {

            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            DateTime dateTime = DateTime.Now;
            TimerLabel.Text = dateTime.ToString();
            loginmode.Text = UIGlobalVariable.currentLoginMode;
            if (GlobalClass.SFC_PDCA_Bypass)
                currentmode.Text = "Online";
            else currentmode.Text = "Offline";
            //if (ExceptionLib.Logger.RunningLog_lst.Count > 13)
            //{
            //    ExceptionLib.Logger.RunningLog_lst.Clear();
            //    ExceptionLib.Logger.RunningLog_lst.Add("TEST : " + TimerLabel.Text);
            //}
            //else
            //{
            //    ExceptionLib.Logger.RunningLog_lst.Add("TEST : " + TimerLabel.Text);
            //}


        }

        public void btn_pause_auto_seq_Click(object sender, EventArgs e)
        {
            try
            {
                if (GlobalClass.current_MCStatus == MachineStatus.Running)
                {
                    GlobalAutoSequenceExecutor.Pause();
                }
            }
            catch (Exception)
            {

                throw;
            }
        }

        private async void btn_start_auto_seq_Click(object sender, EventArgs e)
        {
            try
            {
                GlobalAutoSequenceExecutor.Start();
            }
            catch (Exception)
            {
                throw;
            }
        }

       
        private void btn_stop_auto_seq_Click(object sender, EventArgs e)
        {
            try
            {
                GlobalAutoSequenceExecutor.Stop();
            }
            catch (Exception)
            {
                throw;
            }
        }

        private void btn_statistics_Click(object sender, EventArgs e)
        {
            try
            {
                if (Application.OpenForms.OfType<Report>().Any())
                {
                    return;
                }
                HighlightButton(sender as Button);
                if (ActiveMdiChild != null)
                {
                    ActiveMdiChild.Close();
                }
                panelContents.Visible = false;
                Form form_Report = new Report();
                form_Report.MdiParent = this;
                form_Report.StartPosition = FormStartPosition.Manual;
                form_Report.Dock = DockStyle.Fill;
                form_Report.FormBorderStyle = FormBorderStyle.None;
                form_Report.Show();
            }
            catch (Exception)
            {

                throw;
            }
        }

        private void btn_open_file_Click(object sender, EventArgs e)
        {
            try
            {
                if (UIGlobalVariable.RunningLogPath != string.Empty)
                {
                    if (!Directory.Exists(UIGlobalVariable.RunningLogPath))
                    {
                        MessageBox.Show($"Folder not found :\n {UIGlobalVariable.RunningLogPath}","",MessageBoxButtons.OK,MessageBoxIcon.Error);
                        return;
                    }

                    System.Diagnostics.Process.Start("explorer.exe", UIGlobalVariable.RunningLogPath);
                }
                else
                {
                    MessageBox.Show("Running Log File Path Is Empty", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        private void btn_reset_alarm_Click(object sender, EventArgs e)
        {
            Task.Run(() => Robot.RbtResetProgram());
            GlobalAutoSequenceExecutor.Reset();
        }

        private void btn_user_login_Click(object sender, EventArgs e)
        {
            //string login_mode = UIGlobalVariable.Login_mode;
            //if (login_mode.ToUpper() != "ADMIN")
            //{
            //    MessageBox.Show("Access denied. Only Admin users can open User Management.", "Permission Denied",
            //                    MessageBoxButtons.OK,
            //                    MessageBoxIcon.Warning);
            //    return;
            //}
            //if (login_mode.ToUpper() == "ADMIN")
            //{
              contextMenuStrip1.Show(btn_user_login, new Point(0, btn_user_login.Height));

            //}
            //if (Application.OpenForms.OfType<Settings>().Any())
            //{
            //    return;
            //}
            //   HighlightScreenButton(sender as Button);
            //if (ActiveMdiChild != null)
            //{
            //    ActiveMdiChild.Close();
            //}
           // panelContents.Visible = false;
          
        }

        public void HandleButtonControl()
        {
            if (InvokeRequired)
            {
                Invoke(new Action(EnableButtons));
                return;
            }
            else
            {
                EnableButtons();
            }

        }

        private void EnableButtons()
        {
            try
            {
                if (GlobalClass.current_MCStatus == MachineStatus.Pause)
                {
                    btn_reset_alarm.Enabled = true;
                    btn_start_auto_seq.Enabled = true;
                    btn_pause_auto_seq.Enabled = false;
                    btn_stop_auto_seq.Enabled = true;
                }
                else if (GlobalClass.current_MCStatus == MachineStatus.Stop ||
                    GlobalClass.current_MCStatus == MachineStatus.Idle)
                {
                    btn_reset_alarm.Enabled = true;
                    btn_start_auto_seq.Enabled = true;
                    btn_pause_auto_seq.Enabled = false;
                    btn_stop_auto_seq.Enabled = false;
                }
                else if(GlobalClass.current_MCStatus == MachineStatus.Homing)
                {
                    btn_reset_alarm.Enabled = false;
                    btn_start_auto_seq.Enabled = false;
                    btn_pause_auto_seq.Enabled = false;
                    btn_stop_auto_seq.Enabled = true;
                }
                else if(GlobalClass.current_MCStatus == MachineStatus.Alarm)
                {
                    btn_reset_alarm.Enabled = true;
                    btn_start_auto_seq.Enabled = false;
                    btn_pause_auto_seq.Enabled = false;
                    btn_stop_auto_seq.Enabled = false;
                }
                else
                {
                    btn_reset_alarm.Enabled = true;
                    btn_start_auto_seq.Enabled = false;
                    btn_pause_auto_seq.Enabled = true;
                    btn_stop_auto_seq.Enabled = true;
                }
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "MainForm", "HandleButtonControl", "Exception Error", ex.ToString());
            }
        }

        private bool CheckIfMenuAccessible(string menuName)
        {
            if (GlobalClass.current_MCStatus == MachineStatus.Homing)
            {
                MessageBox.Show($"Unable to open {menuName}, as homing is in progress.");
                return false;
            }
            if (GlobalClass.current_MCStatus == MachineStatus.Running)
            {
                MessageBox.Show($"Unable to open {menuName}, as auto sequence is in progress.");
                return false;
            }

            return true;
        }

        public static bool LoadLightcontrolRecipe()

        {
            UIGlobalVariable.lightcontrol_recipe.Clear();

            string filePath = Path.Combine(UIGlobalVariable.Teach_filepath, "LightControl_Param.csv");

            if (!File.Exists(filePath))

            {

                MessageBox.Show("Light Control Recipe CSV File Not Found: " + filePath);

                return false;

            }

            foreach (var line in File.ReadAllLines(filePath).Skip(1))

            {

                var parts = line.Split(',');

                string key = parts[0].Trim();

                int value = int.Parse(parts[2].Trim());

                if (!UIGlobalVariable.lightcontrol_recipe.ContainsKey(key))

                    UIGlobalVariable.lightcontrol_recipe[key] = new List<int>();

                UIGlobalVariable.lightcontrol_recipe[key].Add(value);

            }

            return true;

        }

        private void contextMenuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {
            if (e.ClickedItem.Text == "User Management")
            {
                UserForm userForm = new UserForm();
                userForm.MdiParent = this;
                userForm.StartPosition = FormStartPosition.Manual;
                userForm.Size = new Size(panelContents.Size.Width - 5, panelContents.Size.Height - 5);
                CsvDataAccess.AuditLog(UIGlobalVariable.currentLoginMode, UIGlobalVariable.currentUserName, "User Management Login", DateTime.Now, ConfigurationManager.AppSettings["LogFilePath"] + @"\AuditLog.csv");
                userForm.Show();
            }
            else if (e.ClickedItem.Text == "Switch User")
            {
                UIGlobalVariable.IsUserSwitchRequest = true;
                panel1.Enabled = false;
                using (Login login = new Login("Switch User Login"))
                {
                    login.ShowDialog();
                }
                panel1.Enabled = true;

            }
        }                
    }
}
