using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DbMid.BL;
using MySql.Data.MySqlClient;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace DbMid.UI
{
    public partial class FF3M5 : Form
    {
        public FF3M5()
        {
            InitializeComponent();
            LoadCommittees();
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

            FacultyForm otherMenu = new FacultyForm();
            this.Hide();
            otherMenu.ShowDialog();
        }
        private void label5_Click(object sender, EventArgs e)
        {
            FF3M1 otherMenu = new FF3M1();
            this.Hide();
            otherMenu.ShowDialog();
        }

        private void label6_Click(object sender, EventArgs e)
        {
            FF3M2 otherMenu = new FF3M2();
            this.Hide();
            otherMenu.ShowDialog();
        }

        private void label7_Click(object sender, EventArgs e)
        {
            FF3M3 otherMenu = new FF3M3();
            this.Hide();
            otherMenu.ShowDialog();
        }

        private void label2_Click(object sender, EventArgs e)
        {
            FF3M4 otherMenu = new FF3M4();
            this.Hide();
            otherMenu.ShowDialog();
        }
        private void LoadCommittees()
        {
            try
            {
                comboBox2.SelectedIndexChanged -= comboBox2_SelectedIndexChanged;
                string query = $@"SELECT c.committee_id,c.committee_name FROM committees c
                                INNER JOIN committee_members cm ON c.committee_id=cm.committee_id
                                WHERE cm.name='{LoggedInUser.userName}'";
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

                    comboBox2.Items.Clear();
                    comboBox2.DisplayMember = "DisplayText";
                    comboBox2.ValueMember = "committee_id";
                    comboBox2.DataSource = dt;
                    comboBox2.SelectedIndex = -1;
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading committees IDs: " + ex.Message);
            }
            finally
            {
                comboBox2.SelectedIndexChanged += comboBox2_SelectedIndexChanged;
            }
        }
        private void LoadDuty(int committee_id)
        {
            try
            {
                comboBox1.DataSource = null;
                string query = $@"SELECT d.duty_id
                                  FROM duties d 
                                  WHERE d.committee_id = {committee_id} 
                                  AND d.status_id = 19 
                                  AND d.assigned_to = '{LoggedInUser.userName}'";


                using (MySqlDataReader reader = DatabaseHelper.Instance.getData(query))
                {
                    if (reader == null || !reader.HasRows)
                    {
                        MessageBox.Show("No pending duty records found.");
                        return;
                    }
                    DataTable dt = new DataTable();
                    dt.Load(reader);
                    comboBox1.DisplayMember = "duty_id";
                    comboBox1.ValueMember = "duty_id";
                    comboBox1.DataSource = dt;
                    comboBox1.SelectedIndex = -1;
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading Duty IDs: " + ex.Message);
            }
        }
        private void LoadStatus()
        {
            try
            {
                string query = "SELECT lookup_id,value from lookup where category='DutyStatus' and lookup_id<>19";
                using (MySqlDataReader reader = DatabaseHelper.Instance.getData(query))
                {
                    if (reader == null || !reader.HasRows)
                    {
                        MessageBox.Show("No status records found.");
                        return;
                    }
                    DataTable dt = new DataTable();
                    dt.Load(reader);

                    comboBox3.DisplayMember = "value";
                    comboBox3.ValueMember = "lookup_id";
                    comboBox3.DataSource = dt;
                    comboBox3.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading status_id: " + ex.Message);
            }
        }
        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox2.SelectedValue != null && int.TryParse(comboBox2.SelectedValue.ToString(), out int committee_id))
            {
                LoadDuty(committee_id);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (comboBox2.SelectedValue == null)
            {
                MessageBox.Show("Please select a committee.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            int committee_id = Convert.ToInt32(comboBox2.SelectedValue);

            if (comboBox1.SelectedValue == null)
            {
                MessageBox.Show("Please select a duty ID.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int duty_id = Convert.ToInt32(comboBox1.SelectedValue);

            if (comboBox3.SelectedValue == null)
            {
                MessageBox.Show("Please select a status ID.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int status_id = Convert.ToInt32(comboBox3.SelectedValue);

            Duty d= new Duty(committee_id, duty_id,status_id);
            d.EditStatus();
            MessageBox.Show("Duty status updated Succeessfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

        }
    }
}
