using ExceptionLib;
using HelperClassLib;
using Master;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace Master.UI
{
    public partial class Report : Form
    {
        public Report()
        {
            InitializeComponent();
            float xRatio = (float)Screen.PrimaryScreen.Bounds.Width / UIGlobalVariable.OrginalFormWidth;
            float yRatio = (float)Screen.PrimaryScreen.Bounds.Height / UIGlobalVariable.OrginalFormHeight;
            UIHelper.ResizeAllControls(this, xRatio, yRatio);
            dtpFromDatePrdata.MinDate = Convert.ToDateTime("01-01-2000");

            dtpFromDateMachinestatus.MinDate = Convert.ToDateTime("01-01-2000");
            dtpFromDateMachinehlth.MinDate = Convert.ToDateTime("01-01-2000");
            dtpToDatePrdata.MinDate = Convert.ToDateTime("01-01-2000");
            dtpToDateMachinestatus.MinDate = Convert.ToDateTime("01-01-2000");
            dtpToDateMachinehlth.MinDate = Convert.ToDateTime("01-01-2000");
            dtpToDatePrdata.MaxDate = Convert.ToDateTime("01-01-2050");
            dtpToDateMachinestatus.MaxDate = Convert.ToDateTime("01-01-2050");
            dtpToDateMachinehlth.MaxDate = Convert.ToDateTime("01-01-2050");  
            dtpFromDatePrdata.MaxDate = Convert.ToDateTime("01-01-2050");
            dtpFromDateMachinestatus.MaxDate = Convert.ToDateTime("01-01-2050");
            dtpFromDateMachinehlth.MaxDate = Convert.ToDateTime("01-01-2050");
            dtpFromDatePrdata.Value = DateTime.Today;
            dtpFromDateMachinestatus.Value = DateTime.Today;
            dtpFromDateMachinehlth.Value = DateTime.Today;
            dtpToDatePrdata.Value = DateTime.Now;
            dtpToDateMachinestatus.Value = DateTime.Now;
            dtpToDateMachinehlth.Value = DateTime.Now;
            lblProductionHeader.Left = (tabProductionReport.ClientSize.Width - lblProductionHeader.Width) / 2;
        }
        public string MshHeader = "Production Report";
        private void dtpFromDatePrdata_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                // dtpToDatePrdata.MinDate = dtpFromDatePrdata.Value;
            }
            catch (Exception)
            {
            }
        }

        private void dtpFromDateMachStatus_ValueChanged(object sender, EventArgs e)
        {

        }

        private void dtpFromDateMacnHelth_ValueChanged(object sender, EventArgs e)
        {

        }

        private void btnLoadPrdata_Click(object sender, EventArgs e)
        {
            try
            {
                String shift = "";
                if (dtpFromDatePrdata.Value > DateTime.Now && dtpToDatePrdata.Value > DateTime.Now)
                {
                    MessageBox.Show("Please Select valid Date", MshHeader, MessageBoxButtons.OK, MessageBoxIcon.Error);
                    dtpToDatePrdata.Focus();
                    return;
                }
                if (dtpFromDatePrdata.Value > dtpToDatePrdata.Value &&  dtpToDatePrdata.Value < dtpFromDatePrdata.Value)
                {
                    MessageBox.Show("Please Select valid Date", MshHeader, MessageBoxButtons.OK, MessageBoxIcon.Error);
                    dtpToDatePrdata.Focus();
                    return;
                }
                if (cmbShiftPrdata.SelectedItem != null)
                {
                    shift = cmbShiftPrdata.SelectedItem.ToString();
                }

                if (shift == string.Empty)
                {
                    MessageBox.Show("Please Select Shift", MshHeader, MessageBoxButtons.OK, MessageBoxIcon.Error);
                    cmbShiftPrdata.Focus();
                    return;
                }

                String BarCode = "";
                BarCode = txtBarcodePrdata.Text.Trim();

                if (BarCode == string.Empty || BarCode == "")
                {
                    MessageBox.Show("Please Enter Barcode", MshHeader, MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtBarcodePrdata.Focus();
                    return;
                }

                MessageBox.Show("Need to Bind Datasource", MshHeader, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception)
            {

                throw;
            }
        }

        private void btnSavePrdata_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvProdData.DataSource != null)
                {

                    DataTable dt = ((DataView)dgvProdData.DataSource).Table;
                    if (dt.Rows.Count > 0)
                    {
                        Thread t = new Thread((ThreadStart)(() =>
                        {
                            var saveFileDialog1 = new SaveFileDialog();
                            saveFileDialog1.Filter = "csv files (*.csv)|*.csv";
                            saveFileDialog1.Title = "Production Data";
                            saveFileDialog1.FilterIndex = 2;
                            saveFileDialog1.ShowDialog();
                            saveFileDialog1.RestoreDirectory = true;
                            if (saveFileDialog1.FileName.Length > 0)
                            {
                                writeCSV(dt, saveFileDialog1.FileName.ToString());
                            }

                        }));
                        t.SetApartmentState(ApartmentState.STA);
                        t.Start();
                        t.Join();
                    }
                    else
                    {
                        MessageBox.Show("No Data Available", "Production Data", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                else
                {
                    MessageBox.Show("No Data Available", "Production Data", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to save Production Data");
            }
        }

        private void btnResetPrdata_Click(object sender, EventArgs e)
        {
            try
            {

                if (cmbShiftPrdata.Items.Contains("All"))
                {
                    cmbShiftPrdata.SelectedItem = "All";
                }
                else if (cmbShiftPrdata.Items.Count > 0)
                {
                    cmbShiftPrdata.SelectedIndex = 0;
                }

                dtpFromDatePrdata.Value = DateTime.Today;
                dtpToDatePrdata.Value = DateTime.Today;
                //**devchange:uncomment this and need to bind data
                dgvProdData.DataSource = new DataTable();
                cmbShiftPrdata.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to reset fields:\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private async void btnloadMachineStatus_Click(object sender, EventArgs e)
        {
            try
            {
                if (dtpFromDateMachinestatus.Value > DateTime.Now || dtpToDateMachinestatus.Value > DateTime.Now)
                {
                    MessageBox.Show("Select valid date", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                if (dtpFromDateMachinestatus.Value > dtpToDateMachinestatus.Value || dtpToDateMachinestatus.Value < dtpFromDateMachinestatus.Value)
                {
                    MessageBox.Show("Select valid date", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                String shift = "";
                if (cmbshiftMachStatus.SelectedItem != null)
                {
                    shift = cmbshiftMachStatus.SelectedItem.ToString();
                }

                if (shift == string.Empty || shift == "Select")
                {
                    MessageBox.Show("Please Select Shift", MshHeader, MessageBoxButtons.OK, MessageBoxIcon.Error);
                    //cmbShift.Focus();
                    return;
                }

                DateTime start_time = Convert.ToDateTime(dtpFromDateMachinestatus.Text);
                DateTime end_time = Convert.ToDateTime(dtpToDateMachinestatus.Text);

                try
                {
                    SqlParameter[] parameters = new SqlParameter[]
                    {
                        new SqlParameter("@Shift", shift),
                        new SqlParameter("@StartTime", start_time),
                        new SqlParameter("@EndTime", end_time)
                    };

                    DataTable dt = await SqlUtility.ExecuteQueryAsync("SP_GetMachineStatusReport", parameters);
                    if (dt == null || dt.Rows.Count == 0)
                    {
                        MessageBox.Show("No Data available", MshHeader, MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    dgvMachineStatus.DataSource = dt.DefaultView;
                }
                catch (Exception ex)
                {
                    Logger.WriteLog(Logger.LogType.Error, MshHeader, "", ex.Message, ex.ToString());
                }
            }
            catch (Exception)
            {

                //throw;
            }
        }

        private async void btnloadMachinehlth_Click(object sender, EventArgs e)
        {
            try
            {
                if (dtpFromDateMachinehlth.Value > DateTime.Now || dtpToDateMachinehlth.Value > DateTime.Now)
                {
                    MessageBox.Show("Select valid date", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                if (dtpFromDateMachinehlth.Value > dtpToDateMachinehlth.Value || dtpToDateMachinehlth.Value < dtpFromDateMachinehlth.Value)
                {
                    MessageBox.Show("Select valid date", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                String shift = "";
                if (cmbShiftMachinehlth.SelectedItem != null)
                {
                    shift = cmbShiftMachinehlth.SelectedItem.ToString();
                }

                if (shift == string.Empty || shift == "Select")
                {
                    MessageBox.Show("Please Select Shift", MshHeader, MessageBoxButtons.OK, MessageBoxIcon.Error);
                    //cmbShift.Focus();
                    return;
                }

                DateTime start_time = Convert.ToDateTime(dtpFromDateMachinehlth.Text);
                DateTime end_time = Convert.ToDateTime(dtpToDateMachinehlth.Text);

                try
                {
                    SqlParameter[] parameters = new SqlParameter[]
                    {
                        new SqlParameter("@Shift", shift),
                        new SqlParameter("@StartTime", start_time),
                        new SqlParameter("@EndTime", end_time)
                    };

                    DataTable dt = await SqlUtility.ExecuteQueryAsync("SP_GetMachineHealthReport", parameters);
                    if (dt == null || dt.Rows.Count == 0)
                    {
                        MessageBox.Show("No Data available", MshHeader, MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    dgvMachineHealth.DataSource = dt.DefaultView;
                }
                catch (Exception ex)
                {
                    Logger.WriteLog(Logger.LogType.Error, MshHeader, "", ex.Message, ex.ToString());
                }
            }
            catch (Exception)
            {

                //throw;
            }
        }


        private void btnLoadMachStatus_Click(object sender, EventArgs e)
        {
            //try
            //{
            //    String shift = "";
            //    if (cmbShiftMachStatus.SelectedItem != null)
            //    {
            //        shift = cmbShiftMachStatus.SelectedItem.ToString();
            //    }

            //    if (shift == string.Empty)
            //    {
            //        MessageBox.Show("Please Select Shift", MshHeader, MessageBoxButtons.OK, MessageBoxIcon.Error);
            //        cmbShiftMachStatus.Focus();
            //        return;
            //    }
            //    MessageBox.Show("No Data Available", MshHeader, MessageBoxButtons.OK, MessageBoxIcon.Error);
            //}
            //catch (Exception)
            //{

            //    throw;
            //}
        }

        private void button10_Click(object sender, EventArgs e)
        {
            //try
            //{
            //    String shift = "";
            //    if (cmbShiftMacnHelth.SelectedItem != null)
            //    {
            //        shift = cmbShiftMacnHelth.SelectedItem.ToString();                  
            //    }

            //    if (shift == string.Empty)
            //    {
            //        MessageBox.Show("Please Select Shift", MshHeader, MessageBoxButtons.OK, MessageBoxIcon.Error);
            //        cmbShiftMacnHelth.Focus();
            //        return;
            //    }
            //    MessageBox.Show("No Data Available", MshHeader, MessageBoxButtons.OK, MessageBoxIcon.Error);
            //}
            //catch (Exception)
            //{

            //    throw;
            //}
        }
        private void writeCSV(DataTable paramDset, string fileName)
        {
            StreamWriter sw = new StreamWriter(fileName, false);
            for (int i = 0; i < paramDset.Columns.Count; i++)
            {
                sw.Write(paramDset.Columns[i]);
                if (i < paramDset.Columns.Count - 1)
                {
                    sw.Write(",");
                }
            }
            sw.Write(sw.NewLine);
            foreach (DataRow dr in paramDset.Rows)
            {
                for (int i = 0; i < paramDset.Columns.Count; i++)
                {
                    if (!Convert.IsDBNull(dr[i]))
                    {
                        string value = dr[i].ToString();
                        if (value.Contains(','))
                        {
                            value = String.Format("\"{0}\"", value);
                            sw.Write(value);
                        }
                        else
                        {
                            sw.Write(dr[i].ToString());
                        }
                    }
                    if (i < paramDset.Columns.Count - 1)
                    {
                        sw.Write(",");
                    }
                }
                sw.Write(sw.NewLine);
            }
            sw.Close();
        }

        private void btnSaveMachinehlth_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvMachineHealth.DataSource != null)
                {

                    DataTable dt = ((DataView)dgvMachineHealth.DataSource).Table;
                    if (dt.Rows.Count > 0)
                    {
                        Thread t = new Thread((ThreadStart)(() =>
                        {
                            var saveFileDialog1 = new SaveFileDialog();
                            saveFileDialog1.Filter = "csv files (*.csv)|*.csv";
                            saveFileDialog1.Title = "Machine Health";
                            saveFileDialog1.FilterIndex = 2;
                            saveFileDialog1.ShowDialog();
                            saveFileDialog1.RestoreDirectory = true;
                            if (saveFileDialog1.FileName.Length > 0)
                            {
                                writeCSV(dt, saveFileDialog1.FileName.ToString());
                            }

                        }));
                        t.SetApartmentState(ApartmentState.STA);
                        t.Start();
                        t.Join();
                    }
                    else
                    {
                        MessageBox.Show("No Data Available", "Machine Health", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                else
                {
                    MessageBox.Show("No Data Available", "Machine Health", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to save Machine Health");
            }
        }


        private void btnSaveMachineStatus_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvMachineStatus.DataSource != null)
                {

                    DataTable dt = ((DataView)dgvMachineStatus.DataSource).Table;
                    if (dt.Rows.Count > 0)
                    {
                        Thread t = new Thread((ThreadStart)(() =>
                        {
                            var saveFileDialog1 = new SaveFileDialog();
                            saveFileDialog1.Filter = "csv files (*.csv)|*.csv";
                            saveFileDialog1.Title = "Machine Status";
                            saveFileDialog1.FilterIndex = 2;
                            saveFileDialog1.ShowDialog();
                            saveFileDialog1.RestoreDirectory = true;
                            if (saveFileDialog1.FileName.Length > 0)
                            {
                                writeCSV(dt, saveFileDialog1.FileName.ToString());
                            }

                        }));
                        t.SetApartmentState(ApartmentState.STA);
                        t.Start();
                        t.Join();
                    }
                    else
                    {
                        MessageBox.Show("No Data Available", "Machine Status", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                else
                {
                    MessageBox.Show("No Data Available", "Machine Status", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to save Machine Status");
            }
        }

        private void btnRestMachinehlth_Click(object sender, EventArgs e)
        {

        }
        private void btnRestMachineStatus_Click(object sender, EventArgs e)
        {

        }
    }
}
