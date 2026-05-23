using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using DbMid.BL;
using MySql.Data.MySqlClient;

namespace DbMid.UI
{
    public partial class StF1M1 : Form
    {
        public StF1M1()
        {
            InitializeComponent();
            LoadITEC_ID();
            LoadRoles();
            textBox3.Text = LoggedInUser.userName;
            textBox4.Text = LoggedInUser.email;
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
            StudentForm otherMenu = new StudentForm();
            this.Hide();
            otherMenu.ShowDialog();
        }
        private void label5_Click(object sender, EventArgs e)
        {
            StF1M1 otherMenu = new StF1M1();
            this.Hide();
            otherMenu.ShowDialog();
        }

        private void label6_Click(object sender, EventArgs e)
        {
            StF1M4 otherMenu = new StF1M4();
            this.Hide();
            otherMenu.ShowDialog();
        }

        private void label7_Click(object sender, EventArgs e)
        {
            StF1M3 otherMenu = new StF1M3();
            this.Hide();
            otherMenu.ShowDialog();
        }

        private void label2_Click(object sender, EventArgs e)
        {
           StF1M5 otherMenu = new StF1M5();
            this.Hide();
            otherMenu.ShowDialog();
        }

        private void label3_Click(object sender, EventArgs e)
        {
            StF1M2 otherMenu = new StF1M2();
            this.Hide();
            otherMenu.ShowDialog();
        }

        private void label4_Click(object sender, EventArgs e)
        {
            StF1M6 otherMenu = new StF1M6();
            this.Hide();
            otherMenu.ShowDialog();
        }
        private void label8_Click(object sender, EventArgs e)
        {
            StF1M7 otherMenu = new StF1M7();
            this.Hide();
            otherMenu.ShowDialog();
        }
        private void LoadITEC_ID()
        {
            try
            {
                string query = "SELECT itec_id, year FROM itec_editions";
                using (MySqlDataReader reader = DatabaseHelper.Instance.getData(query))
                {
                    if (reader == null || !reader.HasRows)
                    {
                        MessageBox.Show("No edition records found.");
                        return;
                    }
                    DataTable dt = new DataTable();
                    dt.Load(reader);

                    dt.Columns.Add("DisplayText", typeof(string));

                    foreach (DataRow row in dt.Rows)
                    {
                        row["DisplayText"] = $"{row["itec_id"]} - {row["year"]}"; 
                    }

                    comboBox1.DisplayMember = "DisplayText"; 
                    comboBox1.ValueMember = "itec_id";          
                    comboBox1.DataSource = dt;
                    comboBox1.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading itec_id: " + ex.Message);
            }
        }

        private void LoadRoles()
        {
            try
            {
                string query = "SELECT role_id, role_name FROM roles where role_id=9"; 
                using (MySqlDataReader reader = DatabaseHelper.Instance.getData(query))
                {
                    if (reader == null || !reader.HasRows)
                    {
                        MessageBox.Show("No role records found.");
                        return;
                    }
                    DataTable dt = new DataTable();
                    dt.Load(reader);
                    comboBoxRoles.Items.Clear();
                    comboBoxRoles.DisplayMember = "role_name";
                    comboBoxRoles.ValueMember = "role_id";
                    comboBoxRoles.DataSource = dt;
                    comboBoxRoles.SelectedIndex = -1;
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading roles: " + ex.Message);
            }
        }
        private bool IsParticipantIDExists(int participant_id)
        {
            try
            {
                string query = $"SELECT COUNT(*) FROM participants WHERE participant_id = {participant_id}";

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
                MessageBox.Show("Error checking participant ID: " + ex.Message);
            }
            return false;
        }

        private bool IsEmailExists(string email)
        {
            try
            {
                string query = $"SELECT COUNT(*) FROM participants WHERE email = '{email}'";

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
                MessageBox.Show("Error checking email: " + ex.Message);
            }
            return false;
        }
        private bool IsParticipantAlreadyRegistered(int itec_id, string name, string email, string contact, string institute, int role_id)
        {
            try
            {
                string query = $@"
            SELECT COUNT(*) FROM participants 
            WHERE itec_id = {itec_id} 
            AND name = '{name}' 
            AND email = '{email}' 
            AND contact = '{contact}' 
            AND institute = '{institute}' 
            AND role_id = {role_id}";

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
                MessageBox.Show("Error checking existing participant record: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(textBox1.Text, out int participant_id))
            {
                MessageBox.Show("Invalid Participant ID! Please enter a valid number.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBox1.Focus();
                return;
            }
            if (IsParticipantIDExists(participant_id))
            {
                MessageBox.Show("Participant ID already exists! Please enter a unique ID.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox1.Focus();
                return;
            }

            if (comboBox1.SelectedValue == null)
            {
                MessageBox.Show("Please select an itec_id.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            int itec_id = Convert.ToInt32(comboBox1.SelectedValue);

            if (comboBoxRoles.SelectedValue == null)
            {
                MessageBox.Show("Please select a role.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int role_id = Convert.ToInt32(comboBoxRoles.SelectedValue);

            string name = textBox3.Text;
            string email = textBox4.Text;
            if (IsEmailExists(email))
            {
                MessageBox.Show("Email already exists! Please enter a unique email.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox4.Focus();
                return;
            }
            string contact = textBox5.Text;
            if (!IsValidContact(contact))
            {
                MessageBox.Show("Invalid contact number! Please enter exactly 11 digits starting with 0 or +92.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            string institute = textBox6.Text;
            if (IsParticipantAlreadyRegistered(itec_id, name, email, contact, institute, role_id))
            {
                MessageBox.Show("This participant is already registered with the same details!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            Participant p = new Participant(participant_id, itec_id, name, email, contact, institute, role_id);
            p.AddParticipant();
            MessageBox.Show("Student participant added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

        }
        static bool IsValidContact(string contact)
        {
            return Regex.IsMatch(contact, @"^(\+92|0)\d{10}$");
        }
    }
}
