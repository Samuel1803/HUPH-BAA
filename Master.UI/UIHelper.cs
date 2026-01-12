using ExceptionLib;
using HelperClassLib;
using Master.Configuration;
using Master.SharedUtilities;
using Master.UI.Model;
using Program;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.IO;
using System.Text;
using System.Windows.Forms;
using System.Xml;

namespace Master.UI
{
    public static class UIHelper
    {

        public static XmlDocument g_xmlDoc = new XmlDocument();



        #region CONTROL RESIZER
        public static void ResizeAllControls(Control parent, float xRatio, float yRatio)
        {
            try
            {
                if (parent == null) return;

                foreach (Control ctrl in parent.Controls)
                {
                    // Resize control
                    ctrl.Left = (int)(ctrl.Left * xRatio);
                    ctrl.Top = (int)(ctrl.Top * yRatio);
                    ctrl.Width = (int)(ctrl.Width * xRatio);
                    ctrl.Height = (int)(ctrl.Height * yRatio);

                    // Special handling for ComboBox
                    if (ctrl is ComboBox cmbctrl)
                    {
                        // Only set SelectedIndex if there are items
                        if (cmbctrl.Items.Count > 0)
                        {
                            cmbctrl.SelectedIndex = 0;
                        }

                        cmbctrl.DropDownStyle = ComboBoxStyle.DropDownList;
                    }

                    // Recursively resize child controls
                    if (ctrl.HasChildren)
                    {
                        ResizeAllControls(ctrl, xRatio, yRatio);
                    }
                }
            }
            catch (Exception)
            {

                throw;
            }
        }
        #endregion
        
        #region TEXTBOX VALIDATORS

        public static void AllowOnlyDecimal_TextBox(object sender, KeyPressEventArgs e)
        {
            //// Ensure minus only at start position
            if (e.KeyChar == '-' && (sender as TextBox).SelectionStart == 0 && !(sender as TextBox).Text.Contains("-"))
            {
                return;
            }
            if ((!char.IsControl(e.KeyChar) &&
                !char.IsDigit(e.KeyChar) &&
                (e.KeyChar != '.')))
            {
                e.Handled = true;
            }
            if ((e.KeyChar == '.') && ((sender as TextBox).Text.IndexOf('.') > -1))
            {
                e.Handled = true;
            }
        }

        public static void AllowOnlyNumber_TextBox(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }


        public static void ApplyTextBoxConfig(TextBox textBox, string configKey, KeyPressEventArgs e, bool allowDecimal, bool allowMinus)

        {
            int maxLength = int.Parse(ConfigurationManager.AppSettings[configKey]);
            char c = e.KeyChar;

            if (char.IsControl(c))
            {
                return;
            }

            int currentLength = textBox.Text.Length - textBox.SelectionLength;
            if (currentLength >= maxLength)
            {
                e.Handled = true;
                return;
            }

            if (char.IsDigit(c))
            {
                if (textBox.Text.Contains("."))
                {
                    int indexOfDecimal = textBox.Text.IndexOf(".");

                    int digitsAfterDecimal = textBox.Text.Length - indexOfDecimal - 1;

                    if (textBox.SelectionStart > indexOfDecimal && digitsAfterDecimal >= 2)
                    {
                        e.Handled = true;
                        return;

                    }
                }
                return;
            }

            if (allowDecimal && c == '.')
            {
                if (!textBox.Text.Contains(".") && textBox.SelectionStart != 0)
                {
                    return;
                }
                e.Handled = true;
                return;
            }

            if (allowMinus && c == '-')
            {
                if (!textBox.Text.Contains("-") && textBox.SelectionStart == 0)
                {
                    return;
                }
                e.Handled = true;
                return;
            }
            e.Handled = true;
        }
        #endregion

        public static void LoadMachineDetails()
        {
            try
            {
                g_xmlDoc.Load(GlobalClass.g_sAppPath + @"\Data\Config.txt");
                UIGlobalVariable.SQL_ConnStr = g_xmlDoc.DocumentElement.ChildNodes[8].InnerText;
                UIGlobalVariable.program = g_xmlDoc.DocumentElement.ChildNodes[9].InnerText;
                UIGlobalVariable.version = g_xmlDoc.DocumentElement.ChildNodes[10].InnerText;
                UIGlobalVariable.g_MachineName = g_xmlDoc.DocumentElement.ChildNodes[5].InnerText;
                if (!string.IsNullOrEmpty(UIGlobalVariable.SQL_ConnStr))
                {
                    //sqlHelperConn = new SqlHelper(SQL_ConnStr);
                    //SqlUtility.Initialize(SQL_ConnStr);
                }
                ConfigGlobalClass.InputPortCfg = Convert.ToInt32(g_xmlDoc.DocumentElement.ChildNodes[6].InnerText);
                ConfigGlobalClass.OutputPortCfg = Convert.ToInt32(g_xmlDoc.DocumentElement.ChildNodes[7].InnerText);

                if (ConfigGlobalClass.InputPortCfg == 0 || ConfigGlobalClass.OutputPortCfg == 0)
                {
                    MessageBox.Show("Input or Output Port not Configured!!!");
                }
                //GlobalVariable.LoadAxes();
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "GlobalVariable", "", ex.Message, ex.ToString());
                MessageBox.Show("Error: GlobalVariable_LoadMachineDetails()");
            }
        }


        internal static void AddServos()
        {
            UIGlobalVariable.MotorObj.Clear();
            foreach (var item in ServoObjects.ServoMotorObj)
            {
                UIGlobalVariable.MotorObj.Add(item.Value.Read_Axishand, item.Value);
            }
        }

        internal static void AddSteppers()
        {
            foreach (var stepper in StepperObjects.StepperMotorObj)
            {
                if (stepper.Value.AxisEnabled)
                {
                    Advantech_PCIE item = (Advantech_PCIE)stepper.Value.StepperInstance;
                    UIGlobalVariable.MotorObj.Add(item.Read_Axishand, item);
                }
            }
        }       

        public static List<User> LoadUsersFromCSV()
        {
            if (!File.Exists(UIGlobalVariable.csvFilePath))
                return new List<User>();

            UIGlobalVariable.Users.Clear();

            var lines = File.ReadAllLines(UIGlobalVariable.csvFilePath);
            for (int i = 1; i < lines.Length; i++)
            {
                var values = lines[i].Split(',');

                UIGlobalVariable.Users.Add(new User
                {
                    UserID = int.Parse(values[0]),
                    Username = values[1],
                    Password = values[2],
                    Department = values[4]
                });
            }
            return UIGlobalVariable.Users;
        }


        public static List<User> LoadUserFromDB()
        {         

            using (SqlConnection conn = new SqlConnection(UIGlobalVariable.SQLConnectionString))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("sp_GetUsers", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            UIGlobalVariable.Users.Add(new User
                            {
                                UserID = Convert.ToInt32(reader["UserID"]),
                                Username = reader["Username"].ToString(),
                                Password = reader["Password"].ToString(),
                                Department = reader["Department"].ToString()
                            });
                        }
                    }
                }
            }
            return UIGlobalVariable.Users;
        }
       
        public static DataTable ConvertCsvStringToDataTable(string csv)
        {
            DataTable dt = new DataTable();
            var lines = csv.Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries);

            string[] headers = lines[0].Split(',');
            foreach (var header in headers)
                dt.Columns.Add(header);

            for (int i = 1; i < lines.Length; i++)
                dt.Rows.Add(lines[i].Split(','));

            return dt;
        }
        public static DataTable XmlStringToDataTable(string xml)
        {
            DataSet ds = new DataSet();
            using (StringReader sr = new StringReader(xml))
            {
                ds.ReadXml(sr);
            }

            // If XML contains only one table
            return ds.Tables[0];
        }


    }
}
