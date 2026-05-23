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

namespace DbMid
{
    public partial class AF5M3 : Form
    {
        public AF5M3()
        {
            InitializeComponent();
            LoadDuty_ID();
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

        private void LoadDuty_ID()
        {
            try
            {
                string query = "SELECT duty_id,assigned_to FROM duties";
                using (MySqlDataReader reader = DatabaseHelper.Instance.getData(query))
                {
                    if (reader == null || !reader.HasRows)
                    {
                        MessageBox.Show("No duty records found.");
                        return;
                    }
                    DataTable dt = new DataTable();
                    dt.Load(reader);

                    dt.Columns.Add("DisplayText", typeof(string));

                    foreach (DataRow row in dt.Rows)
                    {
                        row["DisplayText"] = $"{row["duty_id"]} - {row["assigned_to"]}";
                    }

                    comboBox1.DisplayMember = "DisplayText";
                    comboBox1.ValueMember = "duty_id";
                    comboBox1.DataSource = dt;
                    comboBox1.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading duty_id: " + ex.Message);
            }
        }
        private void button4_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedValue == null)
            {
                MessageBox.Show("Please select a duty_id.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            int duty_id = Convert.ToInt32(comboBox1.SelectedValue);
            Duty.DeleteDuty(duty_id);
            MessageBox.Show("Duty unassigned successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
