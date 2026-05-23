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

namespace DbMid.UI
{
    public partial class AF6M2 : Form
    {
        public AF6M2()
        {
            InitializeComponent();
            LoadITEC_ID();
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

            AF6M1 otherMenu = new AF6M1();
            this.Hide();
            otherMenu.ShowDialog();
        }

        private void label7_Click(object sender, EventArgs e)
        {

            AF6M2 otherMenu = new AF6M2();
            this.Hide();
            otherMenu.ShowDialog();
        }

        private void label8_Click(object sender, EventArgs e)
        {

            AF6M3 otherMenu = new AF6M3();
            this.Hide();
            otherMenu.ShowDialog();
        }

        private void label9_Click(object sender, EventArgs e)
        {
            AF6M4 otherMenu = new AF6M4();
            this.Hide();
            otherMenu.ShowDialog();
        }
        private void LoadEvent_ID(int itec_id)
        {
            try
            {
                string query = $"SELECT event_id, event_name FROM itec_events WHERE itec_id = {itec_id}";
                using (MySqlDataReader reader = DatabaseHelper.Instance.getData(query))
                {
                    if (reader == null || !reader.HasRows)
                    {
                        MessageBox.Show("No event records found.");
                        return;
                    }
                    DataTable dt = new DataTable();
                    dt.Load(reader);

                    dt.Columns.Add("DisplayText", typeof(string));

                    foreach (DataRow row in dt.Rows)
                    {
                        row["DisplayText"] = $"{row["event_id"]} - {row["event_name"]}";
                    }

                    comboBox1.DisplayMember = "DisplayText";
                    comboBox1.ValueMember = "event_id";
                    comboBox1.DataSource = dt;
                    comboBox1.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading event_id: " + ex.Message);
            }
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

                    comboBox2.DisplayMember = "DisplayText";
                    comboBox2.ValueMember = "itec_id";
                    comboBox2.DataSource = dt;
                    comboBox2.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading itec_id: " + ex.Message);
            }
        }

        private void ShowTotalStudentFeeCollected(int itec_id, int event_id)
        {
            try
            {
                string query = $@"
                                SELECT COALESCE(SUM(ep.fee_amount), 0) AS total_fee_collected
                                FROM event_participants ep
                                INNER JOIN participants p ON ep.participant_id = p.participant_id
                                WHERE ep.event_id = {event_id} 
                                AND p.itec_id = {itec_id} 
                                AND ep.payment_status_id=14
                                AND p.role_id=9";

                using (MySqlDataReader reader = DatabaseHelper.Instance.getData(query))
                {
                    if (reader.Read())
                    {
                        decimal totalFee = Convert.ToDecimal(reader["total_fee_collected"]);
                        MessageBox.Show($"Total Fee Collected from students: {totalFee}", "Fee Summary", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error fetching total fee: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void ShowTotalFacultyFeeCollected(int itec_id, int event_id)
        {
            try
            {
                string query = $@"
                                SELECT COALESCE(SUM(ep.fee_amount), 0) AS total_fee_collected
                                FROM event_participants ep
                                INNER JOIN participants p ON ep.participant_id = p.participant_id
                                WHERE ep.event_id = {event_id} 
                                AND p.itec_id = {itec_id} 
                                AND ep.payment_status_id=14
                                AND p.role_id between 10 and 12";

                using (MySqlDataReader reader = DatabaseHelper.Instance.getData(query))
                {
                    if (reader.Read())
                    {
                        decimal totalFee = Convert.ToDecimal(reader["total_fee_collected"]);
                        MessageBox.Show($"Total Fee Collected from faculty: {totalFee}", "Fee Summary", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error fetching total fee: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void ShowTotalFeeCollected(int itec_id, int event_id)
        {
            try
            {
                string query = $@"
                                SELECT COALESCE(SUM(ep.fee_amount), 0) AS total_fee_collected
                                FROM event_participants ep
                                INNER JOIN participants p ON ep.participant_id = p.participant_id
                                WHERE ep.event_id = {event_id} 
                                AND ep.payment_status_id=14
                                AND p.itec_id = {itec_id}";

                using (MySqlDataReader reader = DatabaseHelper.Instance.getData(query))
                {
                    if (reader.Read())
                    {
                        decimal totalFee = Convert.ToDecimal(reader["total_fee_collected"]);
                        MessageBox.Show($"Total Fee Collected from event: {totalFee}", "Fee Summary", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error fetching total fee: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedValue == null)
            {
                MessageBox.Show("Please select an event.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            int event_id = Convert.ToInt32(comboBox1.SelectedValue);

            if (comboBox2.SelectedValue == null)
            {
                MessageBox.Show("Please select an ITEC.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            int itec_id = Convert.ToInt32(comboBox2.SelectedValue);
            ShowTotalStudentFeeCollected(itec_id, event_id);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedValue == null)
            {
                MessageBox.Show("Please select an event.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            int event_id = Convert.ToInt32(comboBox1.SelectedValue);

            if (comboBox2.SelectedValue == null)
            {
                MessageBox.Show("Please select an ITEC.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            int itec_id = Convert.ToInt32(comboBox2.SelectedValue);
            ShowTotalFacultyFeeCollected(itec_id, event_id);
        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedValue == null)
            {
                MessageBox.Show("Please select an event.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            int event_id = Convert.ToInt32(comboBox1.SelectedValue);

            if (comboBox2.SelectedValue == null)
            {
                MessageBox.Show("Please select an ITEC.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            int itec_id = Convert.ToInt32(comboBox2.SelectedValue);
            ShowTotalFeeCollected(itec_id, event_id);
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox2.SelectedIndex != -1)
            {
                int itec_id = Convert.ToInt32(comboBox2.SelectedValue);
                LoadEvent_ID(itec_id);
            }
        }
    }
}
