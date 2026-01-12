
namespace Master.UI
{
    partial class Report
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblProductionHeader = new System.Windows.Forms.Label();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.dgvProdData = new System.Windows.Forms.DataGridView();
            this.panel2 = new System.Windows.Forms.Panel();
            this.cmbShiftPrdata = new System.Windows.Forms.ComboBox();
            this.lblShiftPrdata = new System.Windows.Forms.Label();
            this.txtBarcodePrdata = new System.Windows.Forms.TextBox();
            this.dtpToDatePrdata = new System.Windows.Forms.DateTimePicker();
            this.lblBarCodePrdata = new System.Windows.Forms.Label();
            this.btnResetPrdata = new System.Windows.Forms.Button();
            this.btnSavePrdata = new System.Windows.Forms.Button();
            this.dtpFromDatePrdata = new System.Windows.Forms.DateTimePicker();
            this.btnLoadPrdata = new System.Windows.Forms.Button();
            this.lblToDatePrdata = new System.Windows.Forms.Label();
            this.lblFromDatePrdata = new System.Windows.Forms.Label();
            this.tabProductionReport = new System.Windows.Forms.TabControl();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.dgvMachineHealth = new System.Windows.Forms.DataGridView();
            this.panel1 = new System.Windows.Forms.Panel();
            this.cmbShiftMachinehlth = new System.Windows.Forms.ComboBox();
            this.lblShiftMachinehlt = new System.Windows.Forms.Label();
            this.dtpToDateMachinehlth = new System.Windows.Forms.DateTimePicker();
            this.btnRestMachinehlth = new System.Windows.Forms.Button();
            this.btnSaveMachinehlth = new System.Windows.Forms.Button();
            this.dtpFromDateMachinehlth = new System.Windows.Forms.DateTimePicker();
            this.btnloadMachinehlth = new System.Windows.Forms.Button();
            this.lblToDateMachineHealth = new System.Windows.Forms.Label();
            this.lblFromDateMachHealth = new System.Windows.Forms.Label();
            this.tabPage3 = new System.Windows.Forms.TabPage();
            this.dgvMachineStatus = new System.Windows.Forms.DataGridView();
            this.panel3 = new System.Windows.Forms.Panel();
            this.cmbshiftMachStatus = new System.Windows.Forms.ComboBox();
            this.lblshiftMachstatus = new System.Windows.Forms.Label();
            this.dtpToDateMachinestatus = new System.Windows.Forms.DateTimePicker();
            this.btnRestMachineStatus = new System.Windows.Forms.Button();
            this.btnSaveMachineStatus = new System.Windows.Forms.Button();
            this.dtpFromDateMachinestatus = new System.Windows.Forms.DateTimePicker();
            this.btnloadMachineStatus = new System.Windows.Forms.Button();
            this.lblToDateMachstatus = new System.Windows.Forms.Label();
            this.lblFromDateMachstatus = new System.Windows.Forms.Label();
            this.tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProdData)).BeginInit();
            this.panel2.SuspendLayout();
            this.tabProductionReport.SuspendLayout();
            this.tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMachineHealth)).BeginInit();
            this.panel1.SuspendLayout();
            this.tabPage3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMachineStatus)).BeginInit();
            this.panel3.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblProductionHeader
            // 
            this.lblProductionHeader.BackColor = System.Drawing.Color.White;
            this.lblProductionHeader.Font = new System.Drawing.Font("Verdana", 18F, System.Drawing.FontStyle.Bold);
            this.lblProductionHeader.Location = new System.Drawing.Point(337, 8);
            this.lblProductionHeader.Name = "lblProductionHeader";
            this.lblProductionHeader.Size = new System.Drawing.Size(311, 38);
            this.lblProductionHeader.TabIndex = 45;
            this.lblProductionHeader.Text = "PRODUCTION REPORT";
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.dgvProdData);
            this.tabPage1.Controls.Add(this.panel2);
            this.tabPage1.Location = new System.Drawing.Point(4, 27);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(1011, 540);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Production Data";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // dgvProdData
            // 
            this.dgvProdData.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvProdData.BackgroundColor = System.Drawing.SystemColors.ButtonFace;
            this.dgvProdData.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvProdData.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvProdData.Location = new System.Drawing.Point(3, 50);
            this.dgvProdData.Margin = new System.Windows.Forms.Padding(4);
            this.dgvProdData.Name = "dgvProdData";
            this.dgvProdData.ReadOnly = true;
            this.dgvProdData.RowHeadersWidth = 51;
            this.dgvProdData.Size = new System.Drawing.Size(1005, 487);
            this.dgvProdData.TabIndex = 6;
            // 
            // panel2
            // 
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel2.Controls.Add(this.cmbShiftPrdata);
            this.panel2.Controls.Add(this.lblShiftPrdata);
            this.panel2.Controls.Add(this.txtBarcodePrdata);
            this.panel2.Controls.Add(this.dtpToDatePrdata);
            this.panel2.Controls.Add(this.lblBarCodePrdata);
            this.panel2.Controls.Add(this.btnResetPrdata);
            this.panel2.Controls.Add(this.btnSavePrdata);
            this.panel2.Controls.Add(this.dtpFromDatePrdata);
            this.panel2.Controls.Add(this.btnLoadPrdata);
            this.panel2.Controls.Add(this.lblToDatePrdata);
            this.panel2.Controls.Add(this.lblFromDatePrdata);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel2.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.panel2.ForeColor = System.Drawing.Color.Black;
            this.panel2.Location = new System.Drawing.Point(3, 3);
            this.panel2.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1005, 47);
            this.panel2.TabIndex = 1;
            // 
            // cmbShiftPrdata
            // 
            this.cmbShiftPrdata.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbShiftPrdata.FormattingEnabled = true;
            this.cmbShiftPrdata.Items.AddRange(new object[] {
            "ALL",
            "A",
            "B",
            "C"});
            this.cmbShiftPrdata.Location = new System.Drawing.Point(490, 10);
            this.cmbShiftPrdata.Name = "cmbShiftPrdata";
            this.cmbShiftPrdata.Size = new System.Drawing.Size(70, 24);
            this.cmbShiftPrdata.TabIndex = 7;
            // 
            // lblShiftPrdata
            // 
            this.lblShiftPrdata.AutoSize = true;
            this.lblShiftPrdata.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblShiftPrdata.Location = new System.Drawing.Point(444, 15);
            this.lblShiftPrdata.Name = "lblShiftPrdata";
            this.lblShiftPrdata.Size = new System.Drawing.Size(40, 16);
            this.lblShiftPrdata.TabIndex = 6;
            this.lblShiftPrdata.Text = "Shift";
            // 
            // txtBarcodePrdata
            // 
            this.txtBarcodePrdata.Location = new System.Drawing.Point(662, 11);
            this.txtBarcodePrdata.Name = "txtBarcodePrdata";
            this.txtBarcodePrdata.Size = new System.Drawing.Size(80, 23);
            this.txtBarcodePrdata.TabIndex = 2;
            // 
            // dtpToDatePrdata
            // 
            this.dtpToDatePrdata.CustomFormat = "dd-MM-yyyy HH:mm";
            this.dtpToDatePrdata.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpToDatePrdata.Location = new System.Drawing.Point(291, 12);
            this.dtpToDatePrdata.MaxDate = new System.DateTime(2025, 5, 19, 9, 21, 46, 0);
            this.dtpToDatePrdata.Name = "dtpToDatePrdata";
            this.dtpToDatePrdata.Size = new System.Drawing.Size(129, 23);
            this.dtpToDatePrdata.TabIndex = 43;
            this.dtpToDatePrdata.Value = new System.DateTime(2025, 5, 9, 0, 0, 0, 0);
            // 
            // lblBarCodePrdata
            // 
            this.lblBarCodePrdata.AutoSize = true;
            this.lblBarCodePrdata.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBarCodePrdata.Location = new System.Drawing.Point(583, 15);
            this.lblBarCodePrdata.Name = "lblBarCodePrdata";
            this.lblBarCodePrdata.Size = new System.Drawing.Size(73, 16);
            this.lblBarCodePrdata.TabIndex = 48;
            this.lblBarCodePrdata.Text = "Bar Code";
            // 
            // btnResetPrdata
            // 
            this.btnResetPrdata.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(94)))), ((int)(((byte)(133)))));
            this.btnResetPrdata.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnResetPrdata.ForeColor = System.Drawing.Color.White;
            this.btnResetPrdata.Location = new System.Drawing.Point(918, 7);
            this.btnResetPrdata.Name = "btnResetPrdata";
            this.btnResetPrdata.Size = new System.Drawing.Size(79, 30);
            this.btnResetPrdata.TabIndex = 47;
            this.btnResetPrdata.Text = "Reset";
            this.btnResetPrdata.UseVisualStyleBackColor = false;
            this.btnResetPrdata.Click += new System.EventHandler(this.btnResetPrdata_Click);
            // 
            // btnSavePrdata
            // 
            this.btnSavePrdata.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(94)))), ((int)(((byte)(133)))));
            this.btnSavePrdata.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSavePrdata.ForeColor = System.Drawing.Color.White;
            this.btnSavePrdata.Location = new System.Drawing.Point(833, 6);
            this.btnSavePrdata.Name = "btnSavePrdata";
            this.btnSavePrdata.Size = new System.Drawing.Size(79, 30);
            this.btnSavePrdata.TabIndex = 46;
            this.btnSavePrdata.Text = "Save";
            this.btnSavePrdata.UseVisualStyleBackColor = false;
            this.btnSavePrdata.Click += new System.EventHandler(this.btnSavePrdata_Click);
            // 
            // dtpFromDatePrdata
            // 
            this.dtpFromDatePrdata.CustomFormat = "dd-MM-yyyy HH:mm";
            this.dtpFromDatePrdata.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpFromDatePrdata.Location = new System.Drawing.Point(91, 12);
            this.dtpFromDatePrdata.MaxDate = new System.DateTime(2025, 5, 19, 9, 21, 51, 0);
            this.dtpFromDatePrdata.Name = "dtpFromDatePrdata";
            this.dtpFromDatePrdata.Size = new System.Drawing.Size(129, 23);
            this.dtpFromDatePrdata.TabIndex = 3;
            this.dtpFromDatePrdata.Value = new System.DateTime(2025, 5, 9, 9, 44, 15, 0);
            this.dtpFromDatePrdata.ValueChanged += new System.EventHandler(this.dtpFromDatePrdata_ValueChanged);
            // 
            // btnLoadPrdata
            // 
            this.btnLoadPrdata.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(94)))), ((int)(((byte)(133)))));
            this.btnLoadPrdata.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLoadPrdata.ForeColor = System.Drawing.Color.White;
            this.btnLoadPrdata.Location = new System.Drawing.Point(748, 7);
            this.btnLoadPrdata.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnLoadPrdata.Name = "btnLoadPrdata";
            this.btnLoadPrdata.Size = new System.Drawing.Size(79, 30);
            this.btnLoadPrdata.TabIndex = 6;
            this.btnLoadPrdata.Text = "Load";
            this.btnLoadPrdata.UseVisualStyleBackColor = false;
            this.btnLoadPrdata.Click += new System.EventHandler(this.btnLoadPrdata_Click);
            // 
            // lblToDatePrdata
            // 
            this.lblToDatePrdata.AutoSize = true;
            this.lblToDatePrdata.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblToDatePrdata.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblToDatePrdata.Location = new System.Drawing.Point(223, 14);
            this.lblToDatePrdata.Name = "lblToDatePrdata";
            this.lblToDatePrdata.Size = new System.Drawing.Size(62, 16);
            this.lblToDatePrdata.TabIndex = 1;
            this.lblToDatePrdata.Text = "To Date";
            this.lblToDatePrdata.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // lblFromDatePrdata
            // 
            this.lblFromDatePrdata.AutoSize = true;
            this.lblFromDatePrdata.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFromDatePrdata.Location = new System.Drawing.Point(2, 15);
            this.lblFromDatePrdata.Name = "lblFromDatePrdata";
            this.lblFromDatePrdata.Size = new System.Drawing.Size(83, 16);
            this.lblFromDatePrdata.TabIndex = 0;
            this.lblFromDatePrdata.Text = "From Date";
            // 
            // tabProductionReport
            // 
            this.tabProductionReport.Controls.Add(this.tabPage1);
            this.tabProductionReport.Controls.Add(this.tabPage2);
            this.tabProductionReport.Controls.Add(this.tabPage3);
            this.tabProductionReport.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Bold);
            this.tabProductionReport.Location = new System.Drawing.Point(5, 49);
            this.tabProductionReport.Name = "tabProductionReport";
            this.tabProductionReport.SelectedIndex = 0;
            this.tabProductionReport.Size = new System.Drawing.Size(1019, 571);
            this.tabProductionReport.TabIndex = 47;
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.dgvMachineHealth);
            this.tabPage2.Controls.Add(this.panel1);
            this.tabPage2.Location = new System.Drawing.Point(4, 27);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Size = new System.Drawing.Size(1011, 540);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Machine Health";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // dgvMachineHealth
            // 
            this.dgvMachineHealth.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvMachineHealth.BackgroundColor = System.Drawing.SystemColors.ButtonFace;
            this.dgvMachineHealth.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMachineHealth.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvMachineHealth.Location = new System.Drawing.Point(0, 47);
            this.dgvMachineHealth.Margin = new System.Windows.Forms.Padding(4);
            this.dgvMachineHealth.Name = "dgvMachineHealth";
            this.dgvMachineHealth.ReadOnly = true;
            this.dgvMachineHealth.RowHeadersWidth = 51;
            this.dgvMachineHealth.Size = new System.Drawing.Size(1011, 493);
            this.dgvMachineHealth.TabIndex = 7;
            // 
            // panel1
            // 
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.cmbShiftMachinehlth);
            this.panel1.Controls.Add(this.lblShiftMachinehlt);
            this.panel1.Controls.Add(this.dtpToDateMachinehlth);
            this.panel1.Controls.Add(this.btnRestMachinehlth);
            this.panel1.Controls.Add(this.btnSaveMachinehlth);
            this.panel1.Controls.Add(this.dtpFromDateMachinehlth);
            this.panel1.Controls.Add(this.btnloadMachinehlth);
            this.panel1.Controls.Add(this.lblToDateMachineHealth);
            this.panel1.Controls.Add(this.lblFromDateMachHealth);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.panel1.ForeColor = System.Drawing.Color.Black;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1011, 47);
            this.panel1.TabIndex = 2;
            // 
            // cmbShiftMachinehlth
            // 
            this.cmbShiftMachinehlth.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbShiftMachinehlth.FormattingEnabled = true;
            this.cmbShiftMachinehlth.Items.AddRange(new object[] {
            "ALL",
            "A",
            "B",
            "C"});
            this.cmbShiftMachinehlth.Location = new System.Drawing.Point(546, 11);
            this.cmbShiftMachinehlth.Name = "cmbShiftMachinehlth";
            this.cmbShiftMachinehlth.Size = new System.Drawing.Size(92, 24);
            this.cmbShiftMachinehlth.TabIndex = 7;
            // 
            // lblShiftMachinehlt
            // 
            this.lblShiftMachinehlt.AutoSize = true;
            this.lblShiftMachinehlt.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblShiftMachinehlt.Location = new System.Drawing.Point(500, 17);
            this.lblShiftMachinehlt.Name = "lblShiftMachinehlt";
            this.lblShiftMachinehlt.Size = new System.Drawing.Size(40, 16);
            this.lblShiftMachinehlt.TabIndex = 6;
            this.lblShiftMachinehlt.Text = "Shift";
            // 
            // dtpToDateMachinehlth
            // 
            this.dtpToDateMachinehlth.CustomFormat = "dd-MM-yyyy HH:mm";
            this.dtpToDateMachinehlth.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpToDateMachinehlth.Location = new System.Drawing.Point(332, 12);
            this.dtpToDateMachinehlth.MaxDate = new System.DateTime(2025, 5, 19, 9, 21, 46, 0);
            this.dtpToDateMachinehlth.Name = "dtpToDateMachinehlth";
            this.dtpToDateMachinehlth.Size = new System.Drawing.Size(129, 23);
            this.dtpToDateMachinehlth.TabIndex = 43;
            this.dtpToDateMachinehlth.Value = new System.DateTime(2025, 5, 9, 0, 0, 0, 0);
            // 
            // btnRestMachinehlth
            // 
            this.btnRestMachinehlth.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(94)))), ((int)(((byte)(133)))));
            this.btnRestMachinehlth.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRestMachinehlth.ForeColor = System.Drawing.Color.White;
            this.btnRestMachinehlth.Location = new System.Drawing.Point(918, 7);
            this.btnRestMachinehlth.Name = "btnRestMachinehlth";
            this.btnRestMachinehlth.Size = new System.Drawing.Size(79, 30);
            this.btnRestMachinehlth.TabIndex = 47;
            this.btnRestMachinehlth.Text = "Reset";
            this.btnRestMachinehlth.UseVisualStyleBackColor = false;
            this.btnRestMachinehlth.Click += new System.EventHandler(this.btnRestMachinehlth_Click);
            // 
            // btnSaveMachinehlth
            // 
            this.btnSaveMachinehlth.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(94)))), ((int)(((byte)(133)))));
            this.btnSaveMachinehlth.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSaveMachinehlth.ForeColor = System.Drawing.Color.White;
            this.btnSaveMachinehlth.Location = new System.Drawing.Point(833, 6);
            this.btnSaveMachinehlth.Name = "btnSaveMachinehlth";
            this.btnSaveMachinehlth.Size = new System.Drawing.Size(79, 30);
            this.btnSaveMachinehlth.TabIndex = 46;
            this.btnSaveMachinehlth.Text = "Save";
            this.btnSaveMachinehlth.UseVisualStyleBackColor = false;
            this.btnSaveMachinehlth.Click += new System.EventHandler(this.btnSaveMachinehlth_Click);
            // 
            // dtpFromDateMachinehlth
            // 
            this.dtpFromDateMachinehlth.CustomFormat = "dd-MM-yyyy HH:mm";
            this.dtpFromDateMachinehlth.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpFromDateMachinehlth.Location = new System.Drawing.Point(91, 12);
            this.dtpFromDateMachinehlth.MaxDate = new System.DateTime(2025, 5, 19, 9, 21, 51, 0);
            this.dtpFromDateMachinehlth.Name = "dtpFromDateMachinehlth";
            this.dtpFromDateMachinehlth.Size = new System.Drawing.Size(128, 23);
            this.dtpFromDateMachinehlth.TabIndex = 3;
            this.dtpFromDateMachinehlth.Value = new System.DateTime(2025, 5, 9, 9, 44, 15, 0);
            // 
            // btnloadMachinehlth
            // 
            this.btnloadMachinehlth.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(94)))), ((int)(((byte)(133)))));
            this.btnloadMachinehlth.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnloadMachinehlth.ForeColor = System.Drawing.Color.White;
            this.btnloadMachinehlth.Location = new System.Drawing.Point(748, 7);
            this.btnloadMachinehlth.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnloadMachinehlth.Name = "btnloadMachinehlth";
            this.btnloadMachinehlth.Size = new System.Drawing.Size(79, 30);
            this.btnloadMachinehlth.TabIndex = 6;
            this.btnloadMachinehlth.Text = "Load";
            this.btnloadMachinehlth.UseVisualStyleBackColor = false;
            this.btnloadMachinehlth.Click += new System.EventHandler(this.btnloadMachinehlth_Click);
            // 
            // lblToDateMachineHealth
            // 
            this.lblToDateMachineHealth.AutoSize = true;
            this.lblToDateMachineHealth.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblToDateMachineHealth.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblToDateMachineHealth.Location = new System.Drawing.Point(264, 15);
            this.lblToDateMachineHealth.Name = "lblToDateMachineHealth";
            this.lblToDateMachineHealth.Size = new System.Drawing.Size(62, 16);
            this.lblToDateMachineHealth.TabIndex = 1;
            this.lblToDateMachineHealth.Text = "To Date";
            this.lblToDateMachineHealth.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // lblFromDateMachHealth
            // 
            this.lblFromDateMachHealth.AutoSize = true;
            this.lblFromDateMachHealth.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFromDateMachHealth.Location = new System.Drawing.Point(2, 15);
            this.lblFromDateMachHealth.Name = "lblFromDateMachHealth";
            this.lblFromDateMachHealth.Size = new System.Drawing.Size(83, 16);
            this.lblFromDateMachHealth.TabIndex = 0;
            this.lblFromDateMachHealth.Text = "From Date";
            // 
            // tabPage3
            // 
            this.tabPage3.Controls.Add(this.dgvMachineStatus);
            this.tabPage3.Controls.Add(this.panel3);
            this.tabPage3.Location = new System.Drawing.Point(4, 27);
            this.tabPage3.Name = "tabPage3";
            this.tabPage3.Size = new System.Drawing.Size(1011, 540);
            this.tabPage3.TabIndex = 2;
            this.tabPage3.Text = "Machine Status";
            this.tabPage3.UseVisualStyleBackColor = true;
            // 
            // dgvMachineStatus
            // 
            this.dgvMachineStatus.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvMachineStatus.BackgroundColor = System.Drawing.SystemColors.ButtonFace;
            this.dgvMachineStatus.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMachineStatus.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvMachineStatus.Location = new System.Drawing.Point(0, 47);
            this.dgvMachineStatus.Margin = new System.Windows.Forms.Padding(4);
            this.dgvMachineStatus.Name = "dgvMachineStatus";
            this.dgvMachineStatus.ReadOnly = true;
            this.dgvMachineStatus.RowHeadersWidth = 51;
            this.dgvMachineStatus.Size = new System.Drawing.Size(1011, 493);
            this.dgvMachineStatus.TabIndex = 8;
            // 
            // panel3
            // 
            this.panel3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel3.Controls.Add(this.cmbshiftMachStatus);
            this.panel3.Controls.Add(this.lblshiftMachstatus);
            this.panel3.Controls.Add(this.dtpToDateMachinestatus);
            this.panel3.Controls.Add(this.btnRestMachineStatus);
            this.panel3.Controls.Add(this.btnSaveMachineStatus);
            this.panel3.Controls.Add(this.dtpFromDateMachinestatus);
            this.panel3.Controls.Add(this.btnloadMachineStatus);
            this.panel3.Controls.Add(this.lblToDateMachstatus);
            this.panel3.Controls.Add(this.lblFromDateMachstatus);
            this.panel3.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel3.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.panel3.ForeColor = System.Drawing.Color.Black;
            this.panel3.Location = new System.Drawing.Point(0, 0);
            this.panel3.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(1011, 47);
            this.panel3.TabIndex = 3;
            // 
            // cmbshiftMachStatus
            // 
            this.cmbshiftMachStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbshiftMachStatus.FormattingEnabled = true;
            this.cmbshiftMachStatus.Items.AddRange(new object[] {
            "ALL",
            "A",
            "B",
            "C"});
            this.cmbshiftMachStatus.Location = new System.Drawing.Point(527, 13);
            this.cmbshiftMachStatus.Name = "cmbshiftMachStatus";
            this.cmbshiftMachStatus.Size = new System.Drawing.Size(111, 24);
            this.cmbshiftMachStatus.TabIndex = 7;
            // 
            // lblshiftMachstatus
            // 
            this.lblshiftMachstatus.AutoSize = true;
            this.lblshiftMachstatus.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblshiftMachstatus.Location = new System.Drawing.Point(481, 17);
            this.lblshiftMachstatus.Name = "lblshiftMachstatus";
            this.lblshiftMachstatus.Size = new System.Drawing.Size(40, 16);
            this.lblshiftMachstatus.TabIndex = 6;
            this.lblshiftMachstatus.Text = "Shift";
            // 
            // dtpToDateMachinestatus
            // 
            this.dtpToDateMachinestatus.CustomFormat = "dd-MM-yyyy HH:mm";
            this.dtpToDateMachinestatus.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpToDateMachinestatus.Location = new System.Drawing.Point(301, 11);
            this.dtpToDateMachinestatus.MaxDate = new System.DateTime(2025, 5, 19, 9, 21, 46, 0);
            this.dtpToDateMachinestatus.Name = "dtpToDateMachinestatus";
            this.dtpToDateMachinestatus.Size = new System.Drawing.Size(128, 23);
            this.dtpToDateMachinestatus.TabIndex = 43;
            this.dtpToDateMachinestatus.Value = new System.DateTime(2025, 5, 9, 0, 0, 0, 0);
            // 
            // btnRestMachineStatus
            // 
            this.btnRestMachineStatus.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(94)))), ((int)(((byte)(133)))));
            this.btnRestMachineStatus.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRestMachineStatus.ForeColor = System.Drawing.Color.White;
            this.btnRestMachineStatus.Location = new System.Drawing.Point(918, 7);
            this.btnRestMachineStatus.Name = "btnRestMachineStatus";
            this.btnRestMachineStatus.Size = new System.Drawing.Size(79, 30);
            this.btnRestMachineStatus.TabIndex = 47;
            this.btnRestMachineStatus.Text = "Reset";
            this.btnRestMachineStatus.UseVisualStyleBackColor = false;
            this.btnRestMachineStatus.Click += new System.EventHandler(this.btnRestMachineStatus_Click);
            // 
            // btnSaveMachineStatus
            // 
            this.btnSaveMachineStatus.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(94)))), ((int)(((byte)(133)))));
            this.btnSaveMachineStatus.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSaveMachineStatus.ForeColor = System.Drawing.Color.White;
            this.btnSaveMachineStatus.Location = new System.Drawing.Point(833, 6);
            this.btnSaveMachineStatus.Name = "btnSaveMachineStatus";
            this.btnSaveMachineStatus.Size = new System.Drawing.Size(79, 30);
            this.btnSaveMachineStatus.TabIndex = 46;
            this.btnSaveMachineStatus.Text = "Save";
            this.btnSaveMachineStatus.UseVisualStyleBackColor = false;
            this.btnSaveMachineStatus.Click += new System.EventHandler(this.btnSaveMachineStatus_Click);
            // 
            // dtpFromDateMachinestatus
            // 
            this.dtpFromDateMachinestatus.CustomFormat = "dd-MM-yyyy HH:mm";
            this.dtpFromDateMachinestatus.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpFromDateMachinestatus.Location = new System.Drawing.Point(91, 12);
            this.dtpFromDateMachinestatus.MaxDate = new System.DateTime(2025, 5, 19, 9, 21, 51, 0);
            this.dtpFromDateMachinestatus.Name = "dtpFromDateMachinestatus";
            this.dtpFromDateMachinestatus.Size = new System.Drawing.Size(128, 23);
            this.dtpFromDateMachinestatus.TabIndex = 3;
            this.dtpFromDateMachinestatus.Value = new System.DateTime(2025, 5, 9, 9, 44, 15, 0);
            // 
            // btnloadMachineStatus
            // 
            this.btnloadMachineStatus.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(94)))), ((int)(((byte)(133)))));
            this.btnloadMachineStatus.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnloadMachineStatus.ForeColor = System.Drawing.Color.White;
            this.btnloadMachineStatus.Location = new System.Drawing.Point(748, 7);
            this.btnloadMachineStatus.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnloadMachineStatus.Name = "btnloadMachineStatus";
            this.btnloadMachineStatus.Size = new System.Drawing.Size(79, 30);
            this.btnloadMachineStatus.TabIndex = 6;
            this.btnloadMachineStatus.Text = "Load";
            this.btnloadMachineStatus.UseVisualStyleBackColor = false;
            this.btnloadMachineStatus.Click += new System.EventHandler(this.btnloadMachineStatus_Click);
            // 
            // lblToDateMachstatus
            // 
            this.lblToDateMachstatus.AutoSize = true;
            this.lblToDateMachstatus.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblToDateMachstatus.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblToDateMachstatus.Location = new System.Drawing.Point(233, 14);
            this.lblToDateMachstatus.Name = "lblToDateMachstatus";
            this.lblToDateMachstatus.Size = new System.Drawing.Size(62, 16);
            this.lblToDateMachstatus.TabIndex = 1;
            this.lblToDateMachstatus.Text = "To Date";
            this.lblToDateMachstatus.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // lblFromDateMachstatus
            // 
            this.lblFromDateMachstatus.AutoSize = true;
            this.lblFromDateMachstatus.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFromDateMachstatus.Location = new System.Drawing.Point(2, 15);
            this.lblFromDateMachstatus.Name = "lblFromDateMachstatus";
            this.lblFromDateMachstatus.Size = new System.Drawing.Size(83, 16);
            this.lblFromDateMachstatus.TabIndex = 0;
            this.lblFromDateMachstatus.Text = "From Date";
            // 
            // Report
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1024, 620);
            this.Controls.Add(this.tabProductionReport);
            this.Controls.Add(this.lblProductionHeader);
            this.Font = new System.Drawing.Font("Tahoma", 7.8F);
            this.ForeColor = System.Drawing.Color.Black;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Report";
            this.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Show;
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.Text = "Report";
            this.tabPage1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvProdData)).EndInit();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.tabProductionReport.ResumeLayout(false);
            this.tabPage2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvMachineHealth)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.tabPage3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvMachineStatus)).EndInit();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Label lblProductionHeader;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.ComboBox cmbShiftPrdata;
        private System.Windows.Forms.Label lblShiftPrdata;
        private System.Windows.Forms.TextBox txtBarcodePrdata;
        private System.Windows.Forms.DateTimePicker dtpToDatePrdata;
        private System.Windows.Forms.Label lblBarCodePrdata;
        private System.Windows.Forms.Button btnResetPrdata;
        private System.Windows.Forms.Button btnSavePrdata;
        private System.Windows.Forms.DateTimePicker dtpFromDatePrdata;
        private System.Windows.Forms.Button btnLoadPrdata;
        private System.Windows.Forms.Label lblToDatePrdata;
        private System.Windows.Forms.Label lblFromDatePrdata;
        private System.Windows.Forms.TabControl tabProductionReport;
        private System.Windows.Forms.DataGridView dgvProdData;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.ComboBox cmbShiftMachinehlth;
        private System.Windows.Forms.Label lblShiftMachinehlt;
        private System.Windows.Forms.DateTimePicker dtpToDateMachinehlth;
        private System.Windows.Forms.Button btnRestMachinehlth;
        private System.Windows.Forms.Button btnSaveMachinehlth;
        private System.Windows.Forms.DateTimePicker dtpFromDateMachinehlth;
        private System.Windows.Forms.Button btnloadMachinehlth;
        private System.Windows.Forms.Label lblToDateMachineHealth;
        private System.Windows.Forms.Label lblFromDateMachHealth;
        private System.Windows.Forms.TabPage tabPage3;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.ComboBox cmbshiftMachStatus;
        private System.Windows.Forms.Label lblshiftMachstatus;
        private System.Windows.Forms.DateTimePicker dtpToDateMachinestatus;
        private System.Windows.Forms.Button btnRestMachineStatus;
        private System.Windows.Forms.Button btnSaveMachineStatus;
        private System.Windows.Forms.DateTimePicker dtpFromDateMachinestatus;
        private System.Windows.Forms.Button btnloadMachineStatus;
        private System.Windows.Forms.Label lblToDateMachstatus;
        private System.Windows.Forms.Label lblFromDateMachstatus;
        private System.Windows.Forms.DataGridView dgvMachineHealth;
        private System.Windows.Forms.DataGridView dgvMachineStatus;
    }
}