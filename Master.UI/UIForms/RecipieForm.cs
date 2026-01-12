using ExceptionLib;
using Master.AlarmHandler;
using Master.Configuration;
using Master.Repository;
using Master.SharedUtilities;
using Program;
using System;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Xml;

namespace Master.UI
{

    public partial class RecipieForm : Form
    {
        public Advantech_PCIE ServoAxis;
        public Advantech_PCIE TmrServoAxis;
        int axisindex = 0;
        int axisindex2 = 0;
        int SelectedAxis = 0;
        int CurrentAxis = -1;
        string CurrentAxisName = "";
        double MovePosition = 0;
        XmlDocument xmlDoc = new XmlDocument();
        XmlNodeList xmlNode = null;
        XmlNode Selectednode = null;
        XmlNode Initnode = null;
        XmlNode SafePrioritynode = null;
        XmlNode Movementnode = null;
        XmlNode Operatingnode = null;

        public int X_Index = 0;
        public int Y_Index = 0;
        public int Z_Index = 0;

        public string SelectedXAxis = string.Empty;
        public string SelectedYAxis = string.Empty;
        public string SelectedZAxis = string.Empty;

        public string GantryStructure_FilePath = GlobalClass.g_sAppPath + @"\Data\GantryStructure.xml";
        public string RoboReceipePath = GlobalClass.g_sAppPath + @"\Data\RoboReceipe_Param.csv";
        public string LightControlPath = GlobalClass.g_sAppPath + @"\Data\LightControl_Param.csv";
        public string Receipe_FilePath = GlobalClass.g_sAppPath + @"\Data\Receipe_Param.csv";

        public string oldrecipeData = "";
        public DataTable oldrecipeDt;
        public DataTable oldroboDt;
        public DataTable oldlightcontrolDt;
        public string newrecipeData = "";
        public string lightcontrololddata = "";
        public string lightcontrolnewdata = "";
        public DataTable AxisTable = new DataTable();

        public RecipieForm()
        {

            InitializeComponent();
            AxisTable.Columns.Add("Key", typeof(int));        // or typeof(DIDO.EAxis) if you want enum
            AxisTable.Columns.Add("Servo", typeof(string));   // keep same column name if you rely on "Servo"

            foreach (var kv in UIGlobalVariable.MotorObj)
            {
                AxisTable.Rows.Add((int)kv.Key, kv.Value.motor_Params.name);
            }

            var motorList = UIGlobalVariable.MotorObj
    .Select(kv => new
    {
        Key = kv.Key,
        Motor = kv.Value,
        Name = kv.Value.motor_Params.name
    })
    .ToList();

            cmbAxisMoveAbs.DataSource = motorList;
            cmbAxisMoveAbs.DisplayMember = "Name";
            cmbAxisMoveAbs.ValueMember = "Key";

            //cmbAxisMoveAbs.DataSource = GlobalVariable.ServoRows.CopyToDataTable();
            //cmbAxisMoveAbs.DisplayMember = "Servo";
            //cmbAxisMoveAbs.ValueMember = "Servo";

            //cmbAxisMoveRel.DataSource = GlobalVariable.ServoRows.CopyToDataTable();
            //cmbAxisMoveRel.DisplayMember = "Servo";
            //cmbAxisMoveRel.ValueMember = "Servo";

            //AxisTable = GlobalVariable.ServoRows.CopyToDataTable();

            xmlDoc.Load(GantryStructure_FilePath);
            xmlNode = xmlDoc.DocumentElement.ChildNodes;

            DataTable dt = new DataTable();
            dt.Columns.Add(new DataColumn("Gantry"));
            foreach (XmlNode node in xmlNode)
            {
                DataRow dr = dt.NewRow();
                dr[0] = node.Name;
                dt.Rows.Add(dr);
            }
            cmbSelGantry.DataSource = dt;
            cmbSelGantry.DisplayMember = "Gantry";
            cmbSelGantry.ValueMember = "Gantry";

            float xRatio = (float)Screen.PrimaryScreen.Bounds.Width / UIGlobalVariable.OrginalFormWidth;
            float yRatio = (float)Screen.PrimaryScreen.Bounds.Height / UIGlobalVariable.OrginalFormHeight;
            UIHelper.ResizeAllControls(this, xRatio, yRatio);
            txtPositionAbs.KeyPress += UIHelper.AllowOnlyDecimal_TextBox;
            //txt_Position_Relative.KeyPress += GlobalVariable.AllowOnlyDecimal_TextBox;
            txtetSpeedAbs.KeyPress += UIHelper.AllowOnlyDecimal_TextBox;
            // txt_Speed_Relative.KeyPress += GlobalVariable.AllowOnlyDecimal_TextBox;
            ServoAxis = new Advantech_PCIE(0, 0, "");
            btnEdit.Enabled = false;
            btnSave.Enabled = false;
            cmbSelGantry.SelectedIndex = -1;
            cmbSelGantry.Focus();
        }
        
        private void cmbAxisMoveAbs_Enter(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(cmbAxisMoveAbs.Text))
            {
                cmbAxisMoveAbs.Text = "SELECT";
                cmbAxisMoveAbs.ForeColor = Color.Gray;
            }
        }

        private void cmbAxisMoveAbs_Leave(object sender, EventArgs e)
        {
            if (cmbAxisMoveAbs.Text == "SELECT" && cmbAxisMoveAbs.ForeColor == Color.Gray)
            {
                cmbAxisMoveAbs.Text = "";
                cmbAxisMoveAbs.ForeColor = Color.Black;
            }
        }

        //private void cmbAxisMoveRel_Enter(object sender, EventArgs e)
        //{
        //    if (cmbAxisMoveRel.Text == "SELECT" && cmbAxisMoveRel.ForeColor == Color.Gray)
        //    {
        //        cmbAxisMoveRel.Text = "";
        //        cmbAxisMoveRel.ForeColor = Color.Black;
        //    }
        //}

        //private void cmbAxisMoveRel_Leave(object sender, EventArgs e)
        //{
        //    if (cmbAxisMoveRel.Text == "SELECT" && cmbAxisMoveRel.ForeColor == Color.Gray)
        //    {
        //        cmbAxisMoveRel.Text = "";
        //        cmbAxisMoveRel.ForeColor = Color.Black;
        //    }
        //}

        private void cmbAxisMoveAbs_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = true;
        }

        private void cmbAxisMoveRel_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = true;
        }

        private void cmbAxisMoveAbs_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                //axisindex = cmbAxisMoveAbs.SelectedIndex;
                //ServoAxis = UIGlobalVariable.MotorObj[axisindex];
                ServoAxis = UIGlobalVariable.MotorObj[(int)((dynamic)cmbAxisMoveAbs.SelectedItem).Key];
                grpMoveAbsolute.Text = ((dynamic)cmbAxisMoveAbs.SelectedItem).Name.ToString();
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "ReceipeForm", "", ex.Message, ex.ToString());
            }
        }

        private void btnStop_Click(object sender, EventArgs e)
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
                Logger.WriteLog(Logger.LogType.Error, "ReceipeForm", "", ex.Message, ex.ToString());
            }
        }

        //private void btnPTP_Positive_Click(object sender, EventArgs e)
        //{
        //    try
        //    {
        //        CurrentAxis = cmbAxisMoveRel.SelectedIndex;
        //        CurrentAxisName = cmbAxisMoveRel.SelectedValue.ToString();
        //        double dTargetPos = 0;
        //        if (txt_Position_Relative.Text.Trim() == "")
        //        {
        //            MessageBox.Show("Please Enter Position", "Manual Screen", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //            txt_Position_Relative.Focus();
        //            return;
        //        }
        //        if (txt_Speed_Relative.Text.Trim() == "")
        //        {
        //            MessageBox.Show("Please Enter Speed", "Manual Screen", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //            txt_Speed_Relative.Focus();
        //            return;
        //        }

        //        if (RelServoAxis != null)
        //        {
        //            if (!string.IsNullOrEmpty(txt_Position_Relative.Text))
        //            {
        //                dTargetPos = Convert.ToDouble(txt_Position_Relative.Text);
        //                if (double.TryParse(txt_Speed_Relative.Text, out double speedValue))
        //                {
        //                    btnPTP_Positive.Enabled = false;
        //                    if (!RelServoAxis.Move_Rel(dTargetPos, speedValue, GlobalVariable.g_lstAxisConfig[axisindex].Acc,
        //                        GlobalVariable.g_lstAxisConfig[axisindex].DeAcc, 5000))
        //                    {
        //                        //Logger.WriteLog("Device_Interface", "jogfrwrd()", "PCIE-1203_Interface", "Exception Error", es.ToString());
        //                    }
        //                    btnPTP_Positive.Enabled = true;
        //                }
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        Logger.WriteLog(Logger.LogType.Error, "ReceipeForm", "", ex.Message, ex.ToString());
        //    }
        //}

        //private void btnPTP_Negative_Click(object sender, EventArgs e)
        //{
        //    try
        //    {
        //        CurrentAxis = cmbAxisMoveRel.SelectedIndex;
        //        CurrentAxisName = cmbAxisMoveRel.SelectedValue.ToString();
        //        double dTargetPos = 0;
        //        if (txt_Position_Relative.Text.Trim() == "")
        //        {
        //            MessageBox.Show("Please Enter Position", "Manual Screen", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //            txt_Position_Relative.Focus();
        //            return;
        //        }
        //        if (txt_Speed_Relative.Text.Trim() == "")
        //        {
        //            MessageBox.Show("Please Enter Speed", "Manual Screen", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //            txt_Speed_Relative.Focus();
        //            return;
        //        }

        //        if (RelServoAxis != null)
        //        {
        //            if (!string.IsNullOrEmpty(txt_Position_Relative.Text))
        //            {
        //                dTargetPos = Convert.ToDouble(txt_Position_Relative.Text);
        //                if (double.TryParse(txt_Speed_Relative.Text, out double speedValue))
        //                {
        //                    btnPTP_Positive.Enabled = false;
        //                    if (!RelServoAxis.Move_Rel(-dTargetPos, speedValue, GlobalVariable.g_lstAxisConfig[axisindex].Acc,
        //                        GlobalVariable.g_lstAxisConfig[axisindex].DeAcc, 5000))
        //                    {
        //                        //Logger.WriteLog("Device_Interface", "jogfrwrd()", "PCIE-1203_Interface", "Exception Error", es.ToString());
        //                    }
        //                    btnPTP_Positive.Enabled = true;
        //                }
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        Logger.WriteLog(Logger.LogType.Error, "ReceipeForm", "", ex.Message, ex.ToString());
        //    }
        //}

        private void btnEdit_Click(object sender, EventArgs e)
        {
            try
            {
                int selectedTabIndex = tabRecipe.SelectedIndex;

                if (selectedTabIndex == 0)
                {
                    dgv_PickGantry.ReadOnly = false;
                    dgv_PickGantry.Enabled = true;
                }
                else if (selectedTabIndex == 1)
                {
                    dgv_Robot.ReadOnly = false;
                    dgv_Robot.Enabled = true;
                }
                else if (selectedTabIndex == 2)
                {
                    dataGridView1.ReadOnly = false;
                    dataGridView1.Enabled = true;
                }
                btnSave.Enabled = true;
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "ReceipeForm", "", ex.Message, ex.ToString());
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();
            try
            {
                dgv_PickGantry.Enabled = false;
                dgv_Robot.Enabled = false;

                if (tabRecipe.SelectedIndex == 0)
                {
                    if (cmbSelGantry.SelectedValue.ToString().ToLower() != "select")
                    {
                        dt = (DataTable)dgv_PickGantry.DataSource;
                        string newrecipeData = ConvertDataTableToCsvString(dt);
                        if (oldrecipeData == newrecipeData)
                        {
                            MessageBox.Show("No data modified !");
                            btnSave.Enabled = false;
                            return;
                        }
                        DialogResult result = MessageBox.Show("Do you want to save the Data", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                        if (result == DialogResult.Yes)
                        {
                            WriteDataTableToCsv(dt, UIGlobalVariable.Teach_filepath + cmbSelGantry.SelectedValue + "Receipe_Param.csv");
                            MessageBox.Show("Data Saved Successfully !");
                            oldrecipeDt = UIHelper.ConvertCsvStringToDataTable(oldrecipeData);
                            CsvDataAccess.LogCsvChanges(oldrecipeDt, dt,UIGlobalVariable.currentUserName, UIGlobalVariable.currentLoginMode, cmbSelGantry.SelectedValue.ToString().ToLower(), ConfigurationManager.AppSettings["LogFilePath"] + "\\RecipeEditLog.csv");
                            oldrecipeDt = dt;
                            oldrecipeData = newrecipeData;
                        }
                    }
                    else
                    {
                        MessageBox.Show("Select valid Gantry to save the Receipe_Param");
                        return;
                    }

                }
                else if (tabRecipe.SelectedIndex == 1)
                {
                    dt = (DataTable)dgv_Robot.DataSource;
                    String newrobotrecipedata = ConvertDataTableToCsvString(dt);
                    if (UIGlobalVariable.oldrobotrecipedata == newrobotrecipedata)
                    {
                        MessageBox.Show("No data modified !");
                        btnSave.Enabled = false;
                        return;
                    }
                    DialogResult result = MessageBox.Show("Do you want to save the Data", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (result == DialogResult.Yes)
                    {
                        WriteDataTableToCsv(dt, RoboReceipePath);
                        MessageBox.Show("Data Saved Successfully !");
                        oldroboDt = UIHelper.ConvertCsvStringToDataTable(UIGlobalVariable.oldrobotrecipedata);
                        CsvDataAccess.LogCsvChanges(oldroboDt, dt, UIGlobalVariable.currentUserName, UIGlobalVariable.currentLoginMode, Path.GetFileName(RoboReceipePath), ConfigurationManager.AppSettings["LogFilePath"] + "\\RecipeEditLog.csv");
                        oldroboDt = dt;
                        UIGlobalVariable.oldrobotrecipedata = newrobotrecipedata;
                    }
                }
                else if (tabRecipe.SelectedIndex == 2)
                {
                    dt = (DataTable)dataGridView1.DataSource;
                    string lightcontrolnewdata = ConvertDataTableToCsvString(dt);
                    if (lightcontrololddata == lightcontrolnewdata)
                    {
                        MessageBox.Show("No data modified !");
                        btnSave.Enabled = false;
                        return;
                    }
                    DialogResult result = MessageBox.Show("Do you want to save the Data", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (result == DialogResult.Yes)
                    {
                        WriteDataTableToCsv(dt, LightControlPath);
                        MessageBox.Show("Data Saved Successfully !");
                        oldlightcontrolDt = UIHelper.ConvertCsvStringToDataTable(lightcontrololddata);
                        CsvDataAccess.LogCsvChanges(oldlightcontrolDt, dt, UIGlobalVariable.currentUserName, UIGlobalVariable.currentLoginMode, Path.GetFileName(LightControlPath), ConfigurationManager.AppSettings["LogFilePath"] + "\\RecipeEditLog.csv");
                        oldlightcontrolDt = dt;
                        lightcontrololddata = lightcontrolnewdata;
                        MainForm.LoadLightcontrolRecipe();
                    }
                }

            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "ReceipeForm", "", ex.Message, ex.ToString());
            }
        }

        public static string ConvertDataTableToCsvString(DataTable dt)
        {
            StringBuilder sb = new StringBuilder();

            // Header
            for (int i = 0; i < dt.Columns.Count; i++)
            {
                sb.Append(dt.Columns[i].ColumnName);
                if (i < dt.Columns.Count - 1) sb.Append(",");
            }
            sb.AppendLine();

            // Rows
            foreach (DataRow row in dt.Rows)
            {
                for (int i = 0; i < dt.Columns.Count; i++)
                {
                    sb.Append(row[i].ToString());
                    if (i < dt.Columns.Count - 1) sb.Append(",");
                }
                sb.AppendLine();
            }

            return sb.ToString();
        }

        private void btnSaveRobot_Click(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();
            try
            {
                if (tabRecipe.SelectedTab.Name.ToUpper() == "ROBOT")
                {
                    DialogResult result = MessageBox.Show("Do you want to save the Data", "", MessageBoxButtons.YesNo);

                    if (result == DialogResult.Yes)
                    {
                        dt = (DataTable)dgv_Robot.DataSource;

                        if (dt.Rows.Count > 0)
                        {
                            try
                            {
                                WriteDataTableToCsv(dt, RoboReceipePath);
                            }
                            catch (Exception ex)
                            {
                                Logger.WriteLog(Logger.LogType.Error, "ReceipeForm", "", ex.Message, ex.ToString());
                                Logger.WriteLog(Logger.LogType.Error, "ReceipeForm", "", "File Save Failed", "Robot Receipe File Not Saved");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "ReceipeForm", "", ex.Message, ex.ToString());
            }
        }

        private void LoadReceipe()
        {
            DataTable dt = new DataTable();
            DataTable dtRobot = new DataTable();

            try
            {
                //dt = GlobalVariable.LoadCsvData(Receipe_FilePath);

                //dgv_PickGantry.DataSource = dt;

                dtRobot = UIGlobalVariable.LoadCsvData(RoboReceipePath);

                dgv_Robot.DataSource = dtRobot;
                dgv_Robot.Columns[0].Width = 400;


                dgv_PickGantry.EnableHeadersVisualStyles = false;

                dgv_PickGantry.ColumnHeadersDefaultCellStyle.BackColor = Color.Beige;

            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "ReceipeForm", "", ex.Message, ex.ToString());
            }
        }

        public void WriteDataTableToCsv(DataTable dataTable, string filePath)
        {
            try
            {
                if (tabRecipe.SelectedIndex == 0)
                {
                    UIGlobalVariable.LoadReceipeTables(dataTable, cmbSelGantry.SelectedValue.ToString().ToUpper());
                }
                else if (tabRecipe.SelectedIndex == 1)
                {
                    UIGlobalVariable.LoadReceipeTables(dataTable, "ROBOT");
                }
                // Create a StreamWriter to write to the CSV file
                if (File.Exists(filePath))
                {
                    using (StreamWriter writer = new StreamWriter(filePath))
                    {
                        // Write the column headers
                        for (int i = 0; i < dataTable.Columns.Count; i++)
                        {
                            writer.Write(dataTable.Columns[i].ColumnName);
                            if (i < dataTable.Columns.Count - 1)
                                writer.Write(',');
                        }
                        writer.WriteLine();

                        // Write the rows
                        foreach (DataRow row in dataTable.Rows)
                        {
                            for (int i = 0; i < dataTable.Columns.Count; i++)
                            {
                                writer.Write(row[i].ToString());
                                if (i < dataTable.Columns.Count - 1)
                                    writer.Write(',');
                            }
                            writer.WriteLine();
                        }
                    }
                }
                else
                {
                    MessageBox.Show("Recipe Param File is missing", "Recipe Group Manager Software", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "ReceipeForm", "", ex.Message, ex.ToString());
            }
        }

        private void moveToolStripMenuItem_Click(object sender, EventArgs e)
        {
            XmlNodeList xmlNodes = null;
            try
            {

                double Xposition = 0;
                double Yposition = 0;
                double Zposition = 0;
                int SelectedTab = tabRecipe.SelectedIndex;
                if (SelectedTab == 0)
                {
                    int selectedRow = dgv_PickGantry.CurrentCell.RowIndex;
                    string selectedValue = dgv_PickGantry.CurrentCell.Value.ToString();
                    Xposition = Convert.ToDouble(dgv_PickGantry.Rows[selectedRow].Cells["X"].Value);
                    Yposition = Convert.ToDouble(dgv_PickGantry.Rows[selectedRow].Cells["Y"].Value);
                    Zposition = Convert.ToDouble(dgv_PickGantry.Rows[selectedRow].Cells["Z"].Value);

                    if (selectedValue.ToLower().Contains("safe"))
                    {
                        SafePrioritynode = Selectednode.SelectSingleNode("SafePosition_Priority");
                        Operatingnode = SafePrioritynode;
                    }
                    else
                    {
                        Movementnode = Selectednode.SelectSingleNode("MovementPriority");
                        Operatingnode = Movementnode;
                    }
                    if (Operatingnode != null)
                    {
                        foreach (XmlNode node in Operatingnode.ChildNodes)
                        {

                            SelectedAxis = FindSelectedIndex(node.InnerText);

                            if (node.InnerText.ToLower().Contains("xaxis"))
                            {
                                MovePosition = Xposition;

                            }
                            else if (node.InnerText.ToLower().Contains("yaxis"))
                            {
                                MovePosition = Yposition;
                            }
                            else if (node.InnerText.ToLower().Contains("zaxis"))
                            {
                                MovePosition = Zposition;
                            }
                            CurrentAxisName = node.InnerText;


                            if (SelectedAxis != -1)
                            {
                                ServoAxis = UIGlobalVariable.MotorObj[SelectedAxis];

                                if (!ServoAxis.Move_Abs(MovePosition,
                                    ConfigGlobalClass.g_lstAxisConfig[SelectedAxis].ManualSpeed,
                                    ConfigGlobalClass.g_lstAxisConfig[SelectedAxis].Acc,
                                    ConfigGlobalClass.g_lstAxisConfig[SelectedAxis].DeAcc, 5000))
                                {
                                    string err = node.InnerText + "_Move_cmd_Error";
                                    if (Enum.TryParse<ECode>(err, out var result))
                                    {
                                        AlarmHelper.TriggerAlarmAsync(result, true, 1);
                                    }
                                }
                            }

                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "ReceipeForm", "", ex.Message, ex.ToString());
            }
        }

        private void teachToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int SelectedTab = tabRecipe.SelectedIndex;
            try
            {
                if (SelectedTab == 0)
                {
                    if (dgv_PickGantry.ReadOnly == false)
                    {
                        int selectedRow = dgv_PickGantry.CurrentCell.RowIndex;
                        dgv_PickGantry.Rows[selectedRow].Cells["X"].Value = Convert.ToDouble(txt_PrfPos_X1.Text);// / GlobalVariable.g_lstAxisConfig[X_Index].pulse_mm;
                        dgv_PickGantry.Rows[selectedRow].Cells["Y"].Value = Convert.ToDouble(txt_PrfPos_Y1.Text);// / GlobalVariable.g_lstAxisConfig[Y_Index].pulse_mm;
                        dgv_PickGantry.Rows[selectedRow].Cells["Z"].Value = Convert.ToDouble(txt_PrfPos_Z1.Text);// / GlobalVariable.g_lstAxisConfig[Z_Index].pulse_mm;
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "ReceipeForm", "", ex.Message, ex.ToString());
            }
        }

        private void cmbSelGantry_SelectedIndexChanged(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();
            int xCount = 0;
            int yCount = 0;
            int zCount = 0;

            try
            {
                if (xmlNode != null)
                {
                    var selectedValue = cmbSelGantry.SelectedValue?.ToString()?.ToLower() ?? string.Empty;
                    Selectednode = xmlNode.Cast<XmlNode>().FirstOrDefault(x => x.Name.ToLower() == selectedValue);

                    if (Selectednode != null && Selectednode.Name.ToLower() != "select")
                    {
                        btnEdit.Enabled = true;
                        //btnSave.Enabled = true;
                        xCount = 0;
                        yCount = 0;
                        zCount = 0;

                        if (!File.Exists(UIGlobalVariable.Teach_filepath + Selectednode.Name + "Receipe_Param.csv"))
                        {
                            MessageBox.Show("CSV file not found: " + Selectednode.Name + "Receipe_Param.csv");
                            dgv_PickGantry.DataSource = dt;
                            return;
                        }

                        dt = HelperClassLib.GetDataFromHelper.GetDataFromCSV(UIGlobalVariable.Teach_filepath + Selectednode.Name + "Receipe_Param.csv");
                        oldrecipeData = File.ReadAllText(UIGlobalVariable.Teach_filepath + cmbSelGantry.SelectedValue + "Receipe_Param.csv");
                        dgv_PickGantry.DataSource = dt;
                        dgv_PickGantry.Columns[0].Width = 150;
                        dt = new DataTable();
                        dt.Columns.Add("Axis");

                        Initnode = Selectednode.SelectSingleNode("MovementPriority");
                        foreach (XmlNode node in Initnode.ChildNodes)
                        {

                            DataRow dr = dt.NewRow();
                            dr[0] = node.InnerText;
                            dt.Rows.Add(dr);
                            if (node.InnerText.ToLower().Contains("xaxis"))
                            {
                                xCount = 1;

                                SelectedXAxis = node.InnerText;

                                X_Index = FindSelectedIndex(SelectedXAxis);
                            }
                            else if (node.InnerText.ToLower().Contains("yaxis"))
                            {
                                yCount = 1;

                                SelectedYAxis = node.InnerText;

                                Y_Index = FindSelectedIndex(SelectedYAxis);
                            }
                            else if (node.InnerText.ToLower().Contains("zaxis"))
                            {
                                zCount = 1;

                                SelectedZAxis = node.InnerText;

                                Z_Index = FindSelectedIndex(SelectedZAxis);
                            }
                        }

                        if (dt.Rows.Count > 0)
                        {
                            grpGantry.Visible = true;

                            btnXAdd.Enabled = true;
                            btnXDec.Enabled = true;
                            btnYAdd.Enabled = true;
                            btnYDec.Enabled = true;
                            btnZAdd.Enabled = true;
                            btnZDec.Enabled = true;

                            if (xCount == 0)
                            {
                                btnXAdd.Enabled = false;
                                btnXDec.Enabled = false;
                            }
                            if (yCount == 0)
                            {
                                btnYAdd.Enabled = false;
                                btnYDec.Enabled = false;
                            }
                            if (zCount == 0)
                            {
                                btnZAdd.Enabled = false;
                                btnZDec.Enabled = false;
                            }
                        }

                        grpGantry.Text = cmbSelGantry.Text;
                    }
                    else
                    {
                        btnEdit.Enabled = false;
                        //btnSave.Enabled = false;
                        btnXAdd.Enabled = false;
                        btnXDec.Enabled = false;
                        btnYAdd.Enabled = false;
                        btnYDec.Enabled = false;
                        btnZAdd.Enabled = false;
                        btnZDec.Enabled = false;
                        dgv_PickGantry.DataSource = dt;
                        grpGantry.Text = "Gantry";
                        cmbSelGantry.Focus();
                    }
                }
            }
            catch (Exception ex)
            {

                Logger.WriteLog(Logger.LogType.Error, "ReceipeForm", "", ex.Message, ex.ToString());
            }
        }

        private void RecipieForm_Load(object sender, EventArgs e)
        {
            cmbSelGantry.SelectedIndex = 0;
            LoadReceipe();

            dgv_PickGantry.Enabled = false;
            dgv_Robot.Enabled = false;

            btnSaveRobot.Visible = false;
        }

        #region X Axis Jog Functions

        private void btnXDec_MouseUp(object sender, MouseEventArgs e)
        {
            try
            {
                ServoAxis = UIGlobalVariable.MotorObj[X_Index];

                if (ServoAxis != null)
                {
                    if (cmbSelGantry.SelectedValue.ToString() != "Select")
                    {
                        ServoAxis.StopJog();
                        ServoAxis.Stop();
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "RecipieForm", "", ex.Message, ex.ToString());
            }
        }

        private void btnXDec_MouseDown(object sender, MouseEventArgs e)
        {
            try
            {
                CurrentAxis = X_Index;
                CurrentAxisName = "xaxis";
                ServoAxis = UIGlobalVariable.MotorObj[X_Index];

                if (ServoAxis != null)
                {
                    if (cmbSelGantry.SelectedValue.ToString() != "Select")
                    {
                        ServoAxis.Jog(1, ConfigGlobalClass.g_lstAxisConfig[X_Index].ManualSpeed,
                        ConfigGlobalClass.g_lstAxisConfig[X_Index].Acc, ConfigGlobalClass.g_lstAxisConfig[X_Index].DeAcc);
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "RecipieForm", "", ex.Message, ex.ToString());
            }
        }

        private void btnXAdd_MouseUp(object sender, MouseEventArgs e)
        {
            try
            {
                ServoAxis = UIGlobalVariable.MotorObj[X_Index];

                if (ServoAxis != null)
                {
                    if (cmbSelGantry.SelectedValue.ToString() != "Select")
                    {
                        ServoAxis.StopJog();
                        ServoAxis.Stop();
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "RecipieForm", "", ex.Message, ex.ToString());
            }
        }

        private void btnXAdd_MouseDown(object sender, MouseEventArgs e)
        {
            try
            {
                CurrentAxis = X_Index;
                CurrentAxisName = "xaxis";
                ServoAxis = UIGlobalVariable.MotorObj[X_Index];

                if (ServoAxis != null)
                {
                    if (cmbSelGantry.SelectedValue.ToString() != "Select")
                    {
                        ServoAxis.Jog(0, ConfigGlobalClass.g_lstAxisConfig[X_Index].ManualSpeed,
                        ConfigGlobalClass.g_lstAxisConfig[X_Index].Acc, ConfigGlobalClass.g_lstAxisConfig[X_Index].DeAcc);
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "RecipieForm", "", ex.Message, ex.ToString());
            }
        }

        #endregion

        #region Y Axis jog Functions

        private void btnYAdd_MouseDown(object sender, MouseEventArgs e)
        {
            try
            {
                CurrentAxis = Y_Index;
                CurrentAxisName = "yaxis";
                ServoAxis = UIGlobalVariable.MotorObj[Y_Index];

                if (ServoAxis != null)
                {
                    if (cmbSelGantry.SelectedValue.ToString() != "Select")
                    {
                        ServoAxis.Jog(0, ConfigGlobalClass.g_lstAxisConfig[Y_Index].ManualSpeed,
                        ConfigGlobalClass.g_lstAxisConfig[Y_Index].Acc, ConfigGlobalClass.g_lstAxisConfig[Y_Index].DeAcc);
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "RecipieForm", "", ex.Message, ex.ToString());
            }
        }

        private void btnYAdd_MouseUp(object sender, MouseEventArgs e)
        {
            try
            {
                ServoAxis = UIGlobalVariable.MotorObj[Y_Index];

                if (ServoAxis != null)
                {
                    if (cmbSelGantry.SelectedValue.ToString() != "Select")
                    {
                        ServoAxis.StopJog();
                        ServoAxis.Stop();
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "RecipieForm", "", ex.Message, ex.ToString());
            }
        }
        private void btnYDec_MouseUp(object sender, MouseEventArgs e)
        {
            try
            {
                ServoAxis = UIGlobalVariable.MotorObj[Y_Index];

                if (ServoAxis != null)
                {
                    if (cmbSelGantry.SelectedValue.ToString() != "Select")
                    {
                        ServoAxis.StopJog();
                        ServoAxis.Stop();
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "RecipieForm", "", ex.Message, ex.ToString());
            }
        }

        private void btnYDec_MouseDown(object sender, MouseEventArgs e)
        {
            try
            {
                CurrentAxis = Y_Index;
                CurrentAxisName = "yaxis";
                ServoAxis = UIGlobalVariable.MotorObj[Y_Index];

                if (ServoAxis != null)
                {
                    if (cmbSelGantry.SelectedValue.ToString() != "Select")
                    {
                        ServoAxis.Jog(1, ConfigGlobalClass.g_lstAxisConfig[Y_Index].ManualSpeed,
                        ConfigGlobalClass.g_lstAxisConfig[Y_Index].Acc, ConfigGlobalClass.g_lstAxisConfig[Y_Index].DeAcc);
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "RecipieForm", "", ex.Message, ex.ToString());
            }
        }
        #endregion

        #region Z Axis Jog Functions

        private void btnZDec_MouseUp(object sender, MouseEventArgs e)
        {
            try
            {
                ServoAxis = UIGlobalVariable.MotorObj[Z_Index];

                if (ServoAxis != null)
                {
                    if (cmbSelGantry.SelectedValue.ToString() != "Select")
                    {
                        ServoAxis.StopJog();
                        ServoAxis.Stop();
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "RecipieForm", "", ex.Message, ex.ToString());
            }
        }

        private void btnZDec_MouseDown(object sender, MouseEventArgs e)
        {
            try
            {
                CurrentAxis = Z_Index;
                CurrentAxisName = "zaxis";
                ServoAxis = UIGlobalVariable.MotorObj[Z_Index];

                if (ServoAxis != null)
                {
                    if (cmbSelGantry.SelectedValue.ToString() != "Select")
                    {
                        ServoAxis.Jog(1, ConfigGlobalClass.g_lstAxisConfig[Z_Index].ManualSpeed,
                        ConfigGlobalClass.g_lstAxisConfig[Z_Index].Acc, ConfigGlobalClass.g_lstAxisConfig[Z_Index].DeAcc);
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "RecipieForm", "", ex.Message, ex.ToString());
            }
        }

        private void btnZAdd_MouseUp(object sender, MouseEventArgs e)
        {
            try
            {
                ServoAxis = UIGlobalVariable.MotorObj[Z_Index];

                if (ServoAxis != null)
                {
                    if (cmbSelGantry.SelectedValue.ToString() != "Select")
                    {
                        ServoAxis.StopJog();
                        ServoAxis.Stop();
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "RecipieForm", "", ex.Message, ex.ToString());
            }
        }

        private void btnZAdd_MouseDown(object sender, MouseEventArgs e)
        {
            try
            {
                CurrentAxis = Z_Index;
                CurrentAxisName = "zaxis";
                ServoAxis = UIGlobalVariable.MotorObj[Z_Index];

                if (ServoAxis != null)
                {
                    if (cmbSelGantry.SelectedValue.ToString() != "Select")
                    {
                        ServoAxis.Jog(0, ConfigGlobalClass.g_lstAxisConfig[Z_Index].ManualSpeed,
                        ConfigGlobalClass.g_lstAxisConfig[Z_Index].Acc, ConfigGlobalClass.g_lstAxisConfig[Z_Index].DeAcc);
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "RecipieForm", "", ex.Message, ex.ToString());
            }
        }
        #endregion

        public int FindSelectedIndex(string selectedValue)
        {
            try
            {
                if (AxisTable.Rows.Count > 0)
                {
                    DataRow row = AxisTable.AsEnumerable().
                        FirstOrDefault(x => string.Equals(x.Field<string>("Servo"), selectedValue, StringComparison.OrdinalIgnoreCase));

                    if (row != null)
                    {
                        return AxisTable.Rows.IndexOf(row);
                    }
                }
                return 0;
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "RecipieForm", "", ex.Message, ex.ToString());
                return 0;
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            try
            {
                CurrentAxis = (int)((dynamic)cmbAxisMoveAbs.SelectedItem).Key;
                if (CurrentAxis != -1)
                {
                    TmrServoAxis = UIGlobalVariable.MotorObj[CurrentAxis];

                    double ActPos = 0;
                    double ActPvel = 0;
                    string actstatus = "";
                    ServoAxis.GetCurrentPos(out ActPos, out actstatus, out ActPvel);
                    bool[] ioStatusArray = TmrServoAxis.ToGetMotionIOStatus();

                    if (CurrentAxisName.ToLower().Contains("xaxis"))
                    {
                        txt_PrfPos_X1.Text = ActPos.ToString("F2");
                    }
                    else if (CurrentAxisName.ToLower().Contains("yaxis"))
                    {
                        txt_PrfPos_Y1.Text = ActPos.ToString("F2");
                    }
                    else if (CurrentAxisName.ToLower().Contains("zaxis"))
                    {
                        txt_PrfPos_Z1.Text = ActPos.ToString("F2");
                    }

                }
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "RecipieForm", "", ex.Message, ex.ToString());
            }
        }

        private void cmbMoveMode_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbMoveMode.SelectedIndex == 1)//JOG
            {
                lblMoveAbsPos.Visible = false;
                txtPositionAbs.Visible = false;
                lblServoX_TargetPosition.Visible = false;
                btnMoveAbs.Visible = false;
                //grpGantry.Enabled = true;
                btnStop.Visible = false;
                JogForwardbtn.Visible = true;
                JogReversebtn.Visible = true;
            }
            else
            {
                lblMoveAbsPos.Visible = true;
                txtPositionAbs.Visible = true;
                lblServoX_TargetPosition.Visible = true;
                btnMoveAbs.Visible = true;
                //grpGantry.Enabled = false;
                btnStop.Visible = true;
                JogForwardbtn.Visible = false;
                JogReversebtn.Visible = false;
            }
        }

        private void btnMoveAbs_Click(object sender, EventArgs e)
        {
            try
            {
                //CurrentAxis = cmbAxisMoveAbs.SelectedIndex;
                //CurrentAxisName = cmbAxisMoveAbs.SelectedValue.ToString();
                bool[] ioStatusArray = ServoAxis.ToGetMotionIOStatus();
                bool status = ioStatusArray[(int)Advantech_PCIE.MotionIOBit.SVON];
                if (txtPositionAbs.Text.Trim() == "")
                {
                    MessageBox.Show("Please Enter Position", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                if (txtetSpeedAbs.Text.Trim() == "")
                {
                    MessageBox.Show("Please Enter Speed", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                if (ServoAxis != null)
                {
                    if (!status)
                    {
                        MessageBox.Show("Servo is Disabled", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    double dTargetPos = 0;
                    if (!string.IsNullOrEmpty(txtPositionAbs.Text))
                    {
                        dTargetPos = Convert.ToDouble(txtPositionAbs.Text);
                        if (double.TryParse(txtetSpeedAbs.Text, out double speedValue))
                        {
                            if (speedValue > 0 && speedValue <= ConfigGlobalClass.g_lstAxisConfig[axisindex].HomingSpeed)
                            {
                                if (!ServoAxis.Move_Abs(dTargetPos, speedValue, ConfigGlobalClass.g_lstAxisConfig[axisindex].Acc, ConfigGlobalClass.g_lstAxisConfig[axisindex].DeAcc, 5000))
                                {
                                    //Logger.WriteLog("Device_Interface", "jogfrwrd()", "PCIE-1203_Interface", "Exception Error", es.ToString());
                                }
                            }
                            else
                            {
                                MessageBox.Show("Please Enter Speed greater than 0 and less than Axis Parameter speed", "Recipe Screen", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                return;
                            }

                        }
                    }
                    else
                    {
                        MessageBox.Show("Kindly Enter the vaild TargetPosition ", "Receipe", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                else
                {
                    MessageBox.Show("Axis is not selected ", "Receipe", MessageBoxButtons.OK, MessageBoxIcon.Information);

                }
            }
            catch (Exception ex) { }
        }

        private void txtetSpeedAbs_KeyPress(object sender, KeyPressEventArgs e)
        {
            TextBox txt = sender as TextBox;
            UIHelper.ApplyTextBoxConfig(txt, "CrrCynSpeedLen", e, allowDecimal: false, allowMinus: false);
        }


        private void txtPositionAbs_KeyPress(object sender, KeyPressEventArgs e)
        {
            TextBox txt = sender as TextBox;
            UIHelper.ApplyTextBoxConfig(txt, "CrrCynSpeedLen", e, allowDecimal: true, allowMinus: true);
        }

        private void cmbSelGantry_DrawItem(object sender, DrawItemEventArgs e)
        {
            ComboBox cb = sender as ComboBox;
            if (cb == null) return;
            Color bgColor = cb.BackColor;
            using (Brush bgBrush = new SolidBrush(bgColor))
            {
                e.Graphics.FillRectangle(bgBrush, e.Bounds);
            }
            string text;
            if (e.Index >= 0)
                text = cb.Items[e.Index].ToString();
            else
                text = "-- SELECT GANTRY --";
            TextRenderer.DrawText(
                e.Graphics,
                text,
                cb.Font,
                e.Bounds,
                cb.ForeColor,
                bgColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }

        private void tabRecipe_SelectedIndexChanged(object sender, EventArgs e)
        {
            var selectedTab = tabRecipe.SelectedTab;
            if(selectedTab.Text.ToLower() == "light control")
            {
                btnEdit.Enabled = true;
                panel2.Visible = false;
                DataTable dt = new DataTable();
                try
                {
                    btnEdit.Enabled = true;
                    bool fileexist = File.Exists(UIGlobalVariable.Teach_filepath + "LightControl_Param.csv");
                    if (!fileexist)
                    {
                        MessageBox.Show("CSV file not found: " + "LightControl_Param.csv");
                        dataGridView1.DataSource = dt;
                        return;
                    }
                    dt = HelperClassLib.GetDataFromHelper.GetDataFromCSV(UIGlobalVariable.Teach_filepath + "LightControl_Param.csv");
                    lightcontrololddata = File.ReadAllText(UIGlobalVariable.Teach_filepath + "LightControl_Param.csv");
                    dataGridView1.DataSource = dt;
                }
                catch (Exception ex)
                {
                    Logger.WriteLog(Logger.LogType.Error, "ReceipeForm", "", ex.Message, ex.ToString());
                }
            }
            else
            {
                panel2.Visible = true;
                btnEdit.Enabled = true;
            }
            grpGantry.Text = (selectedTab.Text.ToLower() == "robot") ? "Robot" : "Gantry";
            if (grpGantry.Text == "Gantry" & cmbSelGantry.Text != "Select")
            {
                grpGantry.Text = cmbSelGantry.Text;
            }
            cmbMoveMode.SelectedIndex = 0;
            cmbAxisMoveAbs.SelectedIndex = 0;
            txtetSpeedAbs.Text = "";
            txtPositionAbs.Text = "";
            txt_PrfPos_X1.Text = "0";
            txt_PrfPos_Y1.Text = "0";
            txt_PrfPos_Z1.Text = "0";
            textBox62.Text = "0000";
            textBox63.Text = "0000";

        }
        private void txtetSpeedAbs_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && (e.KeyCode == Keys.C || e.KeyCode == Keys.V || e.KeyCode == Keys.X))
            {
                e.SuppressKeyPress = true;
            }
        }

        private void txt_PrfPos_X1_KeyPress(object sender, KeyPressEventArgs e)
        {
            TextBox txt = sender as TextBox;
            UIHelper.ApplyTextBoxConfig(txt, "General", e, allowDecimal: true, allowMinus: true);
        }



        private void dgv_PickGantry_KeyPress(object sender, KeyPressEventArgs e)
        {
            //int Col= dgv_PickGantry.CurrentCell.ColumnIndex;
            // if (Col == 0)
            // {
            //     if(char.IsLetter(e.KeyChar) || char.IsControl(e.KeyChar) || e.KeyChar == ' ')
            //     {
            //         return;
            //     }
            //     e.Handled = true;
            //     return;
            // }
            // // Allow control keys (Backspace, Delete)
            // if (char.IsControl(e.KeyChar))
            //     return;

            // // Allow Numbers freely
            // if (char.IsDigit(e.KeyChar))
            //     return;

            // // Allow digits and decimal points
            // TextBox tb = sender as TextBox;

            // if (char.IsDigit(e.KeyChar) || e.KeyChar == '.')
            // {
            //     // Ensure only one decimal point
            //     if (e.KeyChar == '.' && tb.Text.Contains('.'))
            //     {
            //         e.Handled = true;
            //         return;
            //     }
            //     return;
            // }
            // // Ensure minus only at start position
            // if (e.KeyChar == '-' && tb.SelectionStart ==0 && !tb.Text.Contains("-"))
            // {
            //     return;
            // }


            //     // Block all other characters (e.g., symbols)
            //     e.Handled = true;



            int col = dgv_PickGantry.CurrentCell.ColumnIndex;
          string colName = dgv_PickGantry.Columns[dgv_PickGantry.CurrentCell.ColumnIndex].Name;
            // Column 0 → allow letters, space, control keys
            if (col == 0)
            {
                if (char.IsLetter(e.KeyChar) || char.IsControl(e.KeyChar) || e.KeyChar == ' ')
                    return;

                e.Handled = true;
                return;
            }
            TextBox tb = sender as TextBox;
            if (tb == null) return;

            // Allow control keys
            if (char.IsControl(e.KeyChar))
                return;

            // Allow digits
            if (char.IsDigit(e.KeyChar))
                return;

            // Allow one decimal point
            if (e.KeyChar == '.' && !tb.Text.Contains('.'))
                return;

            // Allow minus only at beginning & only once
            if (colName == "X" || colName == "Y" || colName == "Z")
            {
                if (e.KeyChar == '-' && tb.SelectionStart == 0 && !tb.Text.Contains('-'))
                    return;
            }


            // Block everything else
            e.Handled = true;
        }

        private void dgv_PickGantry_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            TextBox tb = e.Control as TextBox;
            if (tb != null)
            {
                tb.ContextMenu = new ContextMenu();
                tb.KeyPress -= dgv_PickGantry_KeyPress; // remove previous event
                tb.KeyPress += dgv_PickGantry_KeyPress; // add new  
                tb.KeyDown -= dgv_PickGantry_KeyDown;
                tb.KeyDown += dgv_PickGantry_KeyDown;

            }

        }

        private void dgv_PickGantry_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.Control && (e.KeyCode == Keys.C || e.KeyCode == Keys.V ||  e.KeyCode == Keys.X))
            {
                e.SuppressKeyPress = true;
            } 
        }

        private void dataGridView1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && (e.KeyCode == Keys.C || e.KeyCode == Keys.V || e.KeyCode == Keys.X))
            {
                e.SuppressKeyPress = true;
            }
        }
        private void dgv_Robot_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && (e.KeyCode == Keys.C || e.KeyCode == Keys.V || e.KeyCode == Keys.X))
            {
                e.SuppressKeyPress = true;
            }
        }



        private void JogForwardbtn_MouseDown(object sender, MouseEventArgs e)
        {
            try
            {
                if (ServoAxis != null)
                {
                    if (txtetSpeedAbs.Text.Trim() == "")
                    {
                        MessageBox.Show("Please Enter Speed", "RecipeScreen", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    if (Convert.ToDouble(txtetSpeedAbs.Text) > 0 && Convert.ToDouble(txtetSpeedAbs.Text) <= ConfigGlobalClass.g_lstAxisConfig[axisindex].HomingSpeed)
                    {
                        ServoAxis.Jog(0, Convert.ToDouble(txtetSpeedAbs.Text), ConfigGlobalClass.g_lstAxisConfig[axisindex].Acc, ConfigGlobalClass.g_lstAxisConfig[axisindex].DeAcc);
                    }
                    else
                    {
                        MessageBox.Show("Please Enter Speed greater than 0 and less than Axis Parameter speed", "RecipeScreen", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    //ServoAxis.Jog(0, Convert.ToDouble(txtJogSpeed.Text), GlobalVariable.g_lstAxisConfig[axisindex].Acc, GlobalVariable.g_lstAxisConfig[axisindex].DeAcc);
                }
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "RecipeScreen", "", ex.Message, ex.ToString());
            }
        }

        private void JogForwardbtn_MouseUp(object sender, MouseEventArgs e)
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
                Logger.WriteLog(Logger.LogType.Error, "RecipeScreen", "", ex.Message, ex.ToString());
            }
        }

        private void JogReversebtn_MouseDown(object sender, MouseEventArgs e)
        {
            try
            {
                if (ServoAxis != null)
                {
                    if (txtetSpeedAbs.Text.Trim() == "")
                    {
                        MessageBox.Show("Please Enter Speed", "RecipeScreen", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    if (Convert.ToDouble(txtetSpeedAbs.Text) > 0 && Convert.ToDouble(txtetSpeedAbs.Text) <= ConfigGlobalClass.g_lstAxisConfig[axisindex].HomingSpeed)
                    {
                        ServoAxis.Jog(1, Convert.ToDouble(txtetSpeedAbs.Text), ConfigGlobalClass.g_lstAxisConfig[axisindex].Acc, ConfigGlobalClass.g_lstAxisConfig[axisindex].DeAcc);
                    }
                    else
                    {
                        MessageBox.Show("Please Enter Speed greater than 0 and less than Axis Parameter speed", "RecipeScreen", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    //ServoAxis.Jog(1, Convert.ToDouble(txtJogSpeed.Text), GlobalVariable.g_lstAxisConfig[axisindex].Acc, GlobalVariable.g_lstAxisConfig[axisindex].DeAcc);
                }
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "RecipeScreen", "", ex.Message, ex.ToString());
            }
        }

        private void JogReversebtn_MouseUp(object sender, MouseEventArgs e)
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
                Logger.WriteLog(Logger.LogType.Error, "RecipeScreen", "", ex.Message, ex.ToString());
            }
        }

        private void dataGridView1_KeyPress(object sender, KeyPressEventArgs e)
        {
            int col = dataGridView1.CurrentCell.ColumnIndex;
            // Column 0 → allow letters, space, control keys
            if (col == 0)
            {
                if (char.IsLetter(e.KeyChar) || char.IsControl(e.KeyChar) || e.KeyChar == ' ')
                    return;

                e.Handled = true;
                return;
            }
            TextBox tb = sender as TextBox;
            if (tb == null) return;

            // Allow control keys
            if (char.IsControl(e.KeyChar))
                return;

            // Allow digits
            if (char.IsDigit(e.KeyChar))
                return;

            // Allow one decimal point
            if (e.KeyChar == '.' && !tb.Text.Contains('.'))
                return;

            // Allow minus only at beginning & only once
            if (e.KeyChar == '-' && tb.SelectionStart == 0 && !tb.Text.Contains('-'))
                return;


            // Block everything else
            e.Handled = true;
        }
        private void dgv_Robot_KeyPress(object sender, KeyPressEventArgs e)
        {
            int col = dgv_Robot.CurrentCell.ColumnIndex;
            // Column 0 → allow letters, space, control keys
            if (col == 0)
            {
                if (char.IsLetter(e.KeyChar) || char.IsControl(e.KeyChar) || e.KeyChar == ' ')
                    return;

                e.Handled = true;
                return;
            }
            TextBox tb = sender as TextBox;
            if (tb == null) return;

            // Allow control keys
            if (char.IsControl(e.KeyChar))
                return;

            // Allow digits
            if (char.IsDigit(e.KeyChar))
                return;

            // Allow one decimal point
            if (e.KeyChar == '.' && !tb.Text.Contains('.'))
                return;

            // Allow minus only at beginning & only once
            if (e.KeyChar == '-' && tb.SelectionStart == 0 && !tb.Text.Contains('-'))
                return;


            // Block everything else
            e.Handled = true;
        }


        private void dataGridView1_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            TextBox tb = e.Control as TextBox;
            if (tb != null)
            {
                tb.ContextMenu = new ContextMenu();
                tb.KeyPress -= dataGridView1_KeyPress; // remove previous event
                tb.KeyPress += dataGridView1_KeyPress; // add new  
                tb.KeyDown -= dataGridView1_KeyDown;
                tb.KeyDown += dataGridView1_KeyDown;

            }
        }

        private void dgv_Robot_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            TextBox tb = e.Control as TextBox;
            if (tb != null)
            {
                tb.ContextMenu = new ContextMenu();
                tb.KeyPress -= dgv_Robot_KeyPress; // remove previous event
                tb.KeyPress += dgv_Robot_KeyPress; // add new  
                tb.KeyDown -= dgv_Robot_KeyDown;
                tb.KeyDown += dgv_Robot_KeyDown;

            }
        }
    }
}
