namespace VacuumHelperLib
{
    partial class UCVacuum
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.groupBox_vacuum_gen_name = new System.Windows.Forms.GroupBox();
            this.btn_vacuum_on = new System.Windows.Forms.Button();
            this.label_blow_op_address = new System.Windows.Forms.Label();
            this.label_vacuum_op_address = new System.Windows.Forms.Label();
            this.label_vacuum_feedback_address = new System.Windows.Forms.Label();
            this.btn_blow_on = new System.Windows.Forms.Button();
            this.btn_off = new System.Windows.Forms.Button();
            this.btn_vacuum_feedback = new System.Windows.Forms.Button();
            this.groupBox_vacuum_gen_name.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox_vacuum_gen_name
            // 
            this.groupBox_vacuum_gen_name.Controls.Add(this.btn_vacuum_on);
            this.groupBox_vacuum_gen_name.Controls.Add(this.label_blow_op_address);
            this.groupBox_vacuum_gen_name.Controls.Add(this.label_vacuum_op_address);
            this.groupBox_vacuum_gen_name.Controls.Add(this.label_vacuum_feedback_address);
            this.groupBox_vacuum_gen_name.Controls.Add(this.btn_blow_on);
            this.groupBox_vacuum_gen_name.Controls.Add(this.btn_off);
            this.groupBox_vacuum_gen_name.Controls.Add(this.btn_vacuum_feedback);
            this.groupBox_vacuum_gen_name.Location = new System.Drawing.Point(13, 11);
            this.groupBox_vacuum_gen_name.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.groupBox_vacuum_gen_name.Name = "groupBox_vacuum_gen_name";
            this.groupBox_vacuum_gen_name.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.groupBox_vacuum_gen_name.Size = new System.Drawing.Size(437, 137);
            this.groupBox_vacuum_gen_name.TabIndex = 1;
            this.groupBox_vacuum_gen_name.TabStop = false;
            this.groupBox_vacuum_gen_name.Text = "Vacuum name";
            // 
            // btn_vacuum_on
            // 
            this.btn_vacuum_on.Location = new System.Drawing.Point(75, 66);
            this.btn_vacuum_on.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btn_vacuum_on.Name = "btn_vacuum_on";
            this.btn_vacuum_on.Size = new System.Drawing.Size(87, 39);
            this.btn_vacuum_on.TabIndex = 8;
            this.btn_vacuum_on.Text = "Vacuum";
            this.btn_vacuum_on.UseVisualStyleBackColor = true;
            this.btn_vacuum_on.Click += new System.EventHandler(this.btn_vacuum_on_Click);
            // 
            // label_blow_op_address
            // 
            this.label_blow_op_address.AutoSize = true;
            this.label_blow_op_address.Location = new System.Drawing.Point(359, 79);
            this.label_blow_op_address.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label_blow_op_address.Name = "label_blow_op_address";
            this.label_blow_op_address.Size = new System.Drawing.Size(37, 16);
            this.label_blow_op_address.TabIndex = 7;
            this.label_blow_op_address.Text = "Y_01";
            // 
            // label_vacuum_op_address
            // 
            this.label_vacuum_op_address.AutoSize = true;
            this.label_vacuum_op_address.Location = new System.Drawing.Point(16, 79);
            this.label_vacuum_op_address.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label_vacuum_op_address.Name = "label_vacuum_op_address";
            this.label_vacuum_op_address.Size = new System.Drawing.Size(37, 16);
            this.label_vacuum_op_address.TabIndex = 6;
            this.label_vacuum_op_address.Text = "Y_00";
            // 
            // label_vacuum_feedback_address
            // 
            this.label_vacuum_feedback_address.AutoSize = true;
            this.label_vacuum_feedback_address.Location = new System.Drawing.Point(16, 41);
            this.label_vacuum_feedback_address.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label_vacuum_feedback_address.Name = "label_vacuum_feedback_address";
            this.label_vacuum_feedback_address.Size = new System.Drawing.Size(36, 16);
            this.label_vacuum_feedback_address.TabIndex = 4;
            this.label_vacuum_feedback_address.Text = "X_00";
            // 
            // btn_blow_on
            // 
            this.btn_blow_on.Location = new System.Drawing.Point(264, 66);
            this.btn_blow_on.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btn_blow_on.Name = "btn_blow_on";
            this.btn_blow_on.Size = new System.Drawing.Size(87, 39);
            this.btn_blow_on.TabIndex = 2;
            this.btn_blow_on.Text = "Blow";
            this.btn_blow_on.UseVisualStyleBackColor = true;
            this.btn_blow_on.Click += new System.EventHandler(this.btn_blow_on_Click);
            // 
            // btn_off
            // 
            this.btn_off.Location = new System.Drawing.Point(169, 66);
            this.btn_off.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btn_off.Name = "btn_off";
            this.btn_off.Size = new System.Drawing.Size(87, 39);
            this.btn_off.TabIndex = 1;
            this.btn_off.Text = "Off";
            this.btn_off.UseVisualStyleBackColor = true;
            this.btn_off.Click += new System.EventHandler(this.btn_off_Click);
            // 
            // btn_vacuum_feedback
            // 
            this.btn_vacuum_feedback.Enabled = false;
            this.btn_vacuum_feedback.Location = new System.Drawing.Point(75, 34);
            this.btn_vacuum_feedback.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btn_vacuum_feedback.Name = "btn_vacuum_feedback";
            this.btn_vacuum_feedback.Size = new System.Drawing.Size(87, 27);
            this.btn_vacuum_feedback.TabIndex = 0;
            this.btn_vacuum_feedback.UseVisualStyleBackColor = true;
            // 
            // UCVacuum
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.groupBox_vacuum_gen_name);
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "UCVacuum";
            this.Size = new System.Drawing.Size(467, 161);
            this.groupBox_vacuum_gen_name.ResumeLayout(false);
            this.groupBox_vacuum_gen_name.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox_vacuum_gen_name;
        private System.Windows.Forms.Button btn_vacuum_on;
        private System.Windows.Forms.Label label_blow_op_address;
        private System.Windows.Forms.Label label_vacuum_op_address;
        private System.Windows.Forms.Label label_vacuum_feedback_address;
        private System.Windows.Forms.Button btn_blow_on;
        private System.Windows.Forms.Button btn_off;
        private System.Windows.Forms.Button btn_vacuum_feedback;
    }
}
