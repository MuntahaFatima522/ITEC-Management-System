using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace DbMid
{
    public partial class AF4M1 : Form
    {
        public AF4M1()
        {
            InitializeComponent();
            LoadITEC_ID();
        }
        private void button2_Click(object sender, EventArgs e)
        {
            AdminForm mainMenu = new AdminForm();
            mainMenu.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {

            DialogResult result = MessageBox.Show("Are you sure you want to exit?", "Exit Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
        private void label6_Click(object sender, EventArgs e)
        {

            AF4M1 otherMenu = new AF4M1();
            this.Hide();
            otherMenu.ShowDialog();
        }

        private void label7_Click(object sender, EventArgs e)
        {

            AF4M2 otherMenu = new AF4M2();
            this.Hide();
            otherMenu.ShowDialog();
        }

        private void label8_Click(object sender, EventArgs e)
        {

            AF4M3 otherMenu = new AF4M3();
            this.Hide();
            otherMenu.ShowDialog();
        }

        private void label9_Click(object sender, EventArgs e)
        {
            AF4M4 otherMenu = new AF4M4();
            this.Hide();
            otherMenu.ShowDialog();
        }
        private bool IsCommitteeIDExists(int committee_id)
        {
            try
            {
                string query = $"SELECT COUNT(*) FROM committees WHERE committee_id = {committee_id}";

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
                MessageBox.Show("Error checking Committee ID: " + ex.Message);
            }
            return false;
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
        private bool IsCommitteeAlreadyExists(int itec_id, string committee_name)
        {
            try
            {
                string query = $@"
            SELECT COUNT(*) FROM committees 
            WHERE itec_id = {itec_id} 
            AND committee_name = '{committee_name}' ";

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
                MessageBox.Show("Error checking existing committee record: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }
        private void button3_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(textBox1.Text, out int committee_id))
            {
                MessageBox.Show("Invalid Committee_ID! Please enter a valid number.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBox1.Focus();
                return;
            }
            if (IsCommitteeIDExists(committee_id))
            {
                MessageBox.Show("Committee ID already exists! Please enter a unique ID.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox1.Focus();
                return;
            }

            if (comboBox1.SelectedValue == null)
            {
                MessageBox.Show("Please select an itec_id.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            int itec_id = Convert.ToInt32(comboBox1.SelectedValue);


            string committee_name = textBox3.Text;
            if (IsCommitteeAlreadyExists(itec_id, committee_name))
            {
                MessageBox.Show("A committee with the same name already exists for this ITEC edition!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Committee c = new Committee(committee_id,itec_id,committee_name);
            c.AddCommitte();
            MessageBox.Show("Committee added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
