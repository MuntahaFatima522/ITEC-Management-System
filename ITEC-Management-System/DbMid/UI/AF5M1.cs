using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;
using MySql.Data.MySqlClient;

namespace DbMid
{
    public partial class AF5M1 : Form
    {
        public AF5M1()
        {
            InitializeComponent();
            LoadCommittees();
            LoadRoles();
            LoadStatus();
        }
        private void button1_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you sure you want to exit?", "Exit Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            AdminForm mainMenu = new AdminForm();
            mainMenu.Show();
            this.Hide();
        }
        private void label6_Click(object sender, EventArgs e)
        {

            AF5M1 otherMenu = new AF5M1();
            this.Hide();
            otherMenu.ShowDialog();
        }

        private void label7_Click(object sender, EventArgs e)
        {

            AF5M2 otherMenu = new AF5M2();
            this.Hide();
            otherMenu.ShowDialog();
        }

        private void label8_Click(object sender, EventArgs e)
        {

            AF5M3 otherMenu = new AF5M3();
            this.Hide();
            otherMenu.ShowDialog();
        }

        private void label9_Click(object sender, EventArgs e)
        {
            AF5M4 otherMenu = new AF5M4();
            this.Hide();
            otherMenu.ShowDialog();
        }
        private bool IsDutyIDExists(int duty_id)
        {
            try
            {
                string query = $"SELECT COUNT(*) FROM duties WHERE duty_id = {duty_id}";

                using (MySqlDataReader reader = DatabaseHelper.Instance.getData(query))
                {
                    if (reader.Read() && Convert.ToInt32(reader[0]) > 0)
                    {
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error checking Duty ID: " + ex.Message);
            }
            return false;
        }

        private void LoadCommittees()
        {
            try
            {
                string query = "SELECT committee_id,committee_name from committees";
                using (MySqlDataReader reader = DatabaseHelper.Instance.getData(query))
                {
                    if (reader == null || !reader.HasRows)
                    {
                        MessageBox.Show("No committee records found.");
                        return;
                    }
                    DataTable dt = new DataTable();
                    dt.Load(reader);

                    dt.Columns.Add("DisplayText", typeof(string));

                    foreach (DataRow row in dt.Rows)
                    {
                        row["DisplayText"] = $"{row["committee_id"]} - {row["committee_name"]}";
                    }

                    comboBox1.DisplayMember = "DisplayText";
                    comboBox1.ValueMember = "committee_id";
                    comboBox1.DataSource = dt;
                    comboBox1.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading committee_id: " + ex.Message);
            }
        }

        private void LoadRoles()
        {
            try
            {
                DataTable dt = new DataTable();
                dt.Columns.Add("role_id", typeof(int));
                dt.Columns.Add("role_name", typeof(string));

                dt.Rows.Add(1, "Student");
                dt.Rows.Add(2, "Faculty");

                comboBox2.DataSource = dt;
                comboBox2.DisplayMember = "role_name";
                comboBox2.ValueMember = "role_id";
                comboBox2.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading roles: " + ex.Message);
            }
        }


        private void LoadMembers(int committee_id, int role_id)
        {
            try
            {
                string roleCondition = (role_id == 1) ? "IN (17,18)" : "= 16";
                string query = $"SELECT member_id,name FROM committee_members WHERE committee_id = {committee_id} AND role_id {roleCondition}";

                DataTable dt = new DataTable();
                using (MySqlDataReader reader = DatabaseHelper.Instance.getData(query))
                {
                    if (reader == null || !reader.HasRows)
                    {
                        comboBox3.DataSource = null;
                        MessageBox.Show("No members found for the selected committee and role.");
                        return;
                    }

                    dt.Load(reader);
                }

                comboBox3.DataSource = dt;
                comboBox3.DisplayMember = "name";
                comboBox3.ValueMember = "name";
                comboBox3.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading members: " + ex.Message);
            }
        }


        private void LoadStatus()
        {
            try
            {
                string query = "SELECT lookup_id,value from lookup where category='DutyStatus' and lookup_id=19";
                using (MySqlDataReader reader = DatabaseHelper.Instance.getData(query))
                {
                    if (reader == null || !reader.HasRows)
                    {
                        MessageBox.Show("No status records found.");
                        return;
                    }
                    DataTable dt = new DataTable();
                    dt.Load(reader);

                    comboBox4.DisplayMember = "value";
                    comboBox4.ValueMember = "lookup_id";
                    comboBox4.DataSource = dt;
                    comboBox4.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading status_id: " + ex.Message);
            }
        }
        private bool IsDutyAlreadyExists(int committee_id, string assignedTo, string taskDescription)
        {
            try
            {
                string query = $@"
            SELECT COUNT(*) FROM duties 
            WHERE committee_id = {committee_id} 
            AND assigned_to = '{assignedTo}'
            AND task_description = '{taskDescription}'";

                using (MySqlDataReader reader = DatabaseHelper.Instance.getData(query))
                {
                    if (reader.Read() && Convert.ToInt32(reader[0]) > 0)
                    {
                        return true;
                    }
                }
                return false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error checking existing duty record: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(textBox1.Text, out int duty_id))
            {
                MessageBox.Show("Invalid Duty_ID! Please enter a valid number.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBox1.Focus();
                return;
            }
            if (IsDutyIDExists(duty_id))
            {
                MessageBox.Show("Duty ID already exists! Please enter a unique ID.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox1.Focus();
                return;
            }



            if (comboBox1.SelectedValue == null)
            {
                MessageBox.Show("Please select a committee ID.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            int committee_id = Convert.ToInt32(comboBox1.SelectedValue);


            if (comboBox2.SelectedValue == null)
            {
                MessageBox.Show("Please select a role.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (comboBox3.SelectedValue == null)
            {
                MessageBox.Show("Please select assigned to.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            string assignedTo=comboBox3.SelectedValue.ToString();


            string taskDescription = textBox4.Text;

            bool isValid = DateTime.TryParseExact(textBox5.Text, "yyyy-MM-dd",
                    CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime deadline);

            if (!isValid)
            {
                MessageBox.Show("Invalid Date! Please enter a valid date in YYYY-MM-DD format.","Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBox5.Clear();
                textBox5.Focus();
                return;
            }

            if (comboBox4.SelectedValue == null)
            {
                MessageBox.Show("Please select a status ID.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            int status_id = Convert.ToInt32(comboBox4.SelectedValue);
            string formattedDeadline = deadline.ToString("yyyy-MM-dd");
            if (IsDutyAlreadyExists(committee_id, assignedTo, taskDescription))
            {
                MessageBox.Show("This duty is already assigned to the selected person in this committee!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Duty d = new Duty(duty_id,committee_id,assignedTo,taskDescription,formattedDeadline,status_id);
            d.AddDuty();
            MessageBox.Show("Duty assigned successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox2.SelectedValue == null || comboBox1.SelectedValue == null)
            {
                comboBox3.DataSource = null;
                return;
            }

            int roleId = Convert.ToInt32(comboBox2.SelectedValue);
            int committeeId = Convert.ToInt32(comboBox1.SelectedValue);

            LoadMembers(committeeId, roleId);
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox2.SelectedValue != null)
            {
                int roleId = Convert.ToInt32(comboBox2.SelectedValue);
                int committeeId = Convert.ToInt32(comboBox1.SelectedValue);
                LoadMembers(committeeId, roleId);
            }
        }
    }
}
