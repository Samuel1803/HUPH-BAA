using Master.UI;
using Master.UI.Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;


namespace Master.UIForms
{
    public partial class UserForm : Form
    {       
        private int selectedUserId = 0;
        public UserForm()
        {
            InitializeComponent();
            panel2.Width = label1.Width + 20;
        }
        private void UserForm_Load(object sender, EventArgs e)
        {
            panel2.Width = panel1.Width - 20;
            label2.Left = label3.Left = label4.Left = label5.Left = panel1.Left + 10;
            txtUserName.Left = txtPassword.Left = txtRePassword.Left = cmbDepartment.Left = label4.Right + 20;
            //add default item for department
            if (!cmbDepartment.Items.Contains("-- Select Department --"))
            {
                cmbDepartment.Items.Insert(0, "-- Select Department --");
            }
            cmbDepartment.SelectedIndex = 0;
            cmbDepartment.ForeColor = Color.Gray;
            
                LoadUserData();
            
        }

        // ==========================
        // LOAD USERS TO GRID
        // ==========================
        private void LoadUserData()
        {
            dataGridView1.Rows.Clear();
            if (UIGlobalVariable.IsCSVSource)
            {
                List<User> users = UIHelper.LoadUsersFromCSV();
                for (int i = 0; i < users.Count; i++)
                {
                    dataGridView1.Rows.Add(
                    users[i].UserID,
                    users[i].Username, // Username
                    users[i].Department, // Department
                    "Edit",
                    "Delete");                    
                    //dataGridView1.Rows[index].Tag = int.Parse(users[0]); // UserID
                }
            }
            else
            {
                List<User> users = UIHelper.LoadUserFromDB();
            }                            

            dataGridView1.Columns[0].Name = "SNo";
            dataGridView1.Columns[1].Name = "Username";
            dataGridView1.Columns[2].Name = "Department";
            dataGridView1.Columns[3].Name = "Edit";
            dataGridView1.Columns[4].Name = "Delete";
        }
        // ==========================
        // SAVE NEW USER TO CSV
        // ==========================
        private void SaveUserToCSV(string username, string password, string department)
        {
            bool fileExists = File.Exists(UIGlobalVariable.csvFilePath);
            int newUserId = GetNextCsvUserId();
            using (StreamWriter sw = new StreamWriter(UIGlobalVariable.csvFilePath, true))
            {
                // Write header only once
                if (!fileExists)
                {
                    sw.WriteLine("UserID,Username,Password,ReEnterPssword,Department");                    
                }              
                sw.WriteLine($"{newUserId},{username},{password},{password},{department}");                
            }
        }
        private int GetNextCsvUserId()
        {
            if (!File.Exists(UIGlobalVariable.csvFilePath))
                return 1;

            var lines = File.ReadAllLines(UIGlobalVariable.csvFilePath);
            if (lines.Length <= 1)
                return 1;

            var lastLine = lines[lines.Length-1].Split(',');
            return int.Parse(lastLine[0]) + 1;
        }
        // ==========================
        // SAVE NEW USER
        // ==========================
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateForm()) return;
            //if(AvailableCSVData.Contains(textBox1.Text))
            //{
            //    MessageBox.Show("User already exists", "Info", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //    return;
            //}
            if (UIGlobalVariable.IsCSVSource)
            {
                SaveUserToCSV(txtUserName.Text.Trim(), txtPassword.Text.Trim(), cmbDepartment.SelectedItem.ToString());
                LoadUsersFromCSV();
                MessageBox.Show("New User added successfully", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            else
            {
                try
                {
                    using (SqlConnection conn = new SqlConnection(UIGlobalVariable.SQLConnectionString))
                    {
                        conn.Open();

                        using (SqlCommand cmd = new SqlCommand("sp_adduser1", conn))
                        {
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.Add("@Username", SqlDbType.NVarChar, 50).Value = txtUserName.Text.Trim();
                            cmd.Parameters.Add("@Password", SqlDbType.NVarChar, 255).Value = txtPassword.Text.Trim();
                            cmd.Parameters.Add("@ReEnterPassword", SqlDbType.NVarChar, 255).Value = txtRePassword.Text.Trim();
                            string selectedDepartment = cmbDepartment.SelectedIndex > 0 ? cmbDepartment.SelectedItem.ToString() : string.Empty;
                            cmd.Parameters.Add("@Department", SqlDbType.NVarChar, 100).Value = selectedDepartment;
                            cmd.ExecuteNonQuery();
                        }
                    }

                    MessageBox.Show("User added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearForm();
                    LoadUserData();

                }
                catch (SqlException ex)
                {
                    if (ex.Message.Contains("Username already exists"))
                    {
                        MessageBox.Show("This username already exists. Please choose another one.", "Duplicate Username", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                    else
                    {
                        MessageBox.Show($"Database Error:\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Unexpected Error:\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        private void LoadUsersFromCSV()
        {
            dataGridView1.Rows.Clear();

            if (!File.Exists(UIGlobalVariable.csvFilePath))
                return;

            var lines = File.ReadAllLines(UIGlobalVariable.csvFilePath);

            for (int i = 1; i < lines.Length; i++) 
            {
                var values = lines[i].Split(',');
               // AvailableCSVData.AddRange(values);        
                    int index = dataGridView1.Rows.Add(
                    i,
                    values[1], // Username
                    values[4], // Department
                    "Edit",
                    "Delete"
                );

                dataGridView1.Rows[index].Tag = int.Parse(values[0]); // UserID
            }
        }
        
        // ==========================
        // UPDATE EXISTING USER
        // ==========================
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedUserId == 0)
            {
                MessageBox.Show("Please select a user to update.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (!ValidateForm()) return;
            //if(!AvailableCSVData.Contains(textBox1.Text))
            //{
            //    MessageBox.Show("User not available already", "Info", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //    return;
            //}
            if (UIGlobalVariable.IsCSVSource)
            {
                UpdateUserByUsername(txtUserName.Text.Trim(), txtPassword.Text.Trim(), cmbDepartment.SelectedItem.ToString());
                UpdateUsersFromCSVToGridView(txtUserName.Text.Trim(), txtPassword.Text.Trim(), cmbDepartment.SelectedItem.ToString());
                MessageBox.Show("User updated successfully", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            else
            {
                using (SqlConnection conn = new SqlConnection(UIGlobalVariable.SQLConnectionString))
                {
                    conn.Open();

                    using (SqlCommand cmd = new SqlCommand("sp_UpdateUser", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.Add("@UserID", SqlDbType.Int).Value = selectedUserId;
                        cmd.Parameters.Add("@Username", SqlDbType.NVarChar, 100).Value = txtUserName.Text.Trim();
                        cmd.Parameters.Add("@Password", SqlDbType.NVarChar, 100).Value = txtPassword.Text.Trim();
                        cmd.Parameters.Add("@ReEnterPassword", SqlDbType.NVarChar, 100).Value = txtRePassword.Text.Trim();
                        cmd.Parameters.Add("@Department", SqlDbType.NVarChar, 100).Value = cmbDepartment.SelectedItem.ToString();

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("User updated successfully!", "Updated", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearForm();
                LoadUserData();
                //LoadUsersFromCSV();
            }
        }
        private void UpdateUserByUsername(string username, string newPassword, string department)
        {
            var lines = File.ReadAllLines(UIGlobalVariable.csvFilePath).ToList();

            for (int i = 1; i < lines.Count; i++)
            {
                var columns = lines[i].Split(',');

                if (columns[1].Equals(username, StringComparison.OrdinalIgnoreCase))
                {
                    columns[2] = newPassword;
                    columns[3] = newPassword;
                    columns[4] = department;

                    lines[i] = string.Join(",", columns);
                    break;
                }
            }           
            File.WriteAllLines(UIGlobalVariable.csvFilePath, lines);
        }
        private void UpdateUsersFromCSVToGridView(string username, string newPassword, string department)
        {
            dataGridView1.Rows.Clear();
            if (!File.Exists(UIGlobalVariable.csvFilePath))
                return;

            var lines = File.ReadAllLines(UIGlobalVariable.csvFilePath);
            for (int i = 1; i < lines.Length; i++)
            {
                var values = lines[i].Split(',');
                //AvailableCSVData.Clear();
                //AvailableCSVData.AddRange(values);
                int index = dataGridView1.Rows.Add(
                i,
                values[1], // Username
                values[4], // Department
                "Edit",
                "Delete"
            );

                dataGridView1.Rows[index].Tag = int.Parse(values[0]); // UserID
            }           
        }

        // ==========================
        // DELETE USER
        // ==========================
        private void DeleteUserFromDatabase(int userId)
        {
            if (MessageBox.Show("Are you sure you want to delete this user?", "Confirm Delete",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                return;

            using (SqlConnection conn = new SqlConnection(UIGlobalVariable.SQLConnectionString))
            {
                conn.Open();

                using (SqlCommand cmd = new SqlCommand("sp_DeleteUser", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@UserID", SqlDbType.Int).Value = userId;
                    cmd.ExecuteNonQuery();
                }
            }

            MessageBox.Show("User deleted successfully!", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ClearForm();
            LoadUserData();
            //LoadUsersFromCSV();
        }

        // ==========================
        // VALIDATE INPUTS
        // ==========================
        private bool ValidateForm()
        {
            if (string.IsNullOrWhiteSpace(txtUserName.Text) ||
                string.IsNullOrWhiteSpace(txtPassword.Text) ||
                string.IsNullOrWhiteSpace(txtRePassword.Text))
            {
                MessageBox.Show("Please fill all fields.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (cmbDepartment.SelectedIndex == 0 || cmbDepartment.SelectedItem.ToString() == "-- Select Department --")
            {
                MessageBox.Show("Please select a valid department.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (txtPassword.Text != txtRePassword.Text)
            {
                MessageBox.Show("Passwords do not match.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        // ==========================
        // CLEAR FORM
        // ==========================
        private void ClearForm()
        {
            txtUserName.Clear();
            txtPassword.Clear();
            txtRePassword.Clear();
            cmbDepartment.SelectedIndex = 0;
            cmbDepartment.ForeColor = Color.Gray;
            selectedUserId = 0;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        // ==========================
        // GRID BUTTON CLICK HANDLER
        // ==========================
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var grid = (DataGridView)sender;
            var columnName = grid.Columns[e.ColumnIndex].Name;

             selectedUserId = Convert.ToInt32(dataGridView1.CurrentRow.Cells[0].Value);
            if (e.RowIndex < 0)
                return;

            if (columnName == "Edit")
            {
               EditUserFromCsv(selectedUserId);  
            }

            if (columnName == "Delete")
            {
                if (UIGlobalVariable.IsCSVSource)
                    DeleteUserFromCsv(selectedUserId);
                else
                    DeleteUserFromDatabase(selectedUserId);
            }            
        }
        private void EditUserFromDatabase(int userId)
        {
            using (SqlConnection conn = new SqlConnection(UIGlobalVariable.SQLConnectionString))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT * FROM Users WHERE UserID = @UserID", conn))
                {
                    cmd.Parameters.Add("@UserID", SqlDbType.Int).Value = userId;
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            selectedUserId = userId;
                            txtUserName.Text = reader["Username"].ToString();
                            txtPassword.Text = reader["Password"].ToString();
                            txtRePassword.Text = reader["ReEnterPassword"].ToString();
                            cmbDepartment.Text = reader["Department"].ToString();
                            cmbDepartment.ForeColor = Color.Black;
                        }
                    }
                }

            }
        }
        private void DeleteUserFromCsv(int userId)
        {

            List<string> lines;

            using (var fs = new FileStream(UIGlobalVariable.csvFilePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
            using (var sr = new StreamReader(fs))
            {
                lines = new List<string>();
                while (!sr.EndOfStream)
                    lines.Add(sr.ReadLine());
            }

            lines = lines.Where(line => !line.StartsWith(userId + ",")) .ToList();
            using (var fs = new FileStream(UIGlobalVariable.csvFilePath, FileMode.Create, FileAccess.Write, FileShare.None))
            using (var sw = new StreamWriter(fs))
            {
                foreach (var line in lines)
                    sw.WriteLine(line);
            }
        }
        // ==================================
        // TO LOAD THE USER DATA FOR EDITING 
        // ==================================
        private void EditUserFromCsv(int userId)
        {
            List<User> users = UIHelper.LoadUsersFromCSV();
            User user = users.FirstOrDefault(u => u.UserID == userId);

            //bool IsUserexists = users.Any(x => x.UserID == userId);
            if (user != null)
            {
                txtUserName.Text = user.Username;
                txtPassword.Text = user.Password;
                txtRePassword.Text = user.Password;
                cmbDepartment.Text = user.Department;
            }         
        }

        private void UpdateUserInCsv()
        {
            var lines = File.ReadAllLines(UIGlobalVariable.csvFilePath).ToList();

            for (int i = 1; i < lines.Count; i++)
            {
                var cols = lines[i].Split(',');

                if (int.Parse(cols[0]) == selectedUserId)
                {
                    lines[i] = string.Join(",", selectedUserId,txtUserName.Text, txtPassword.Text, txtRePassword.Text,cmbDepartment.Text
                    );
                    break;
                }
            }

            File.WriteAllLines(UIGlobalVariable.csvFilePath, lines);
            LoadUsersFromCSV(); 
        }
        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void panel1_Resize(object sender, EventArgs e)
        {
            label2.Left = label3.Left = label4.Left = label5.Left = panel1.Left + 2;
            txtUserName.Left = txtPassword.Left = txtRePassword.Left = cmbDepartment.Left = label4.Right + 5;
            panel2.Width = label1.Width ;
        }
    }
}
