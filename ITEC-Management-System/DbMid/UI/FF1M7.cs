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
    public partial class FF1M7 : Form
    {
        public FF1M7()
        {
            InitializeComponent();
            LoadParticipantID();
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
            FF1M1 otherMenu = new FF1M1();
            this.Hide();
            otherMenu.ShowDialog();
        }

        private void label6_Click(object sender, EventArgs e)
        {
            FF1M4 otherMenu = new FF1M4();
            this.Hide();
            otherMenu.ShowDialog();
        }

        private void label7_Click(object sender, EventArgs e)
        {
            FF1M3 otherMenu = new FF1M3();
            this.Hide();
            otherMenu.ShowDialog();
        }

        private void label2_Click(object sender, EventArgs e)
        {
            FF1M5 otherMenu = new FF1M5();
            this.Hide();
            otherMenu.ShowDialog();
        }

        private void label3_Click(object sender, EventArgs e)
        {
            FF1M2 otherMenu = new FF1M2();
            this.Hide();
            otherMenu.ShowDialog();
        }

        private void label4_Click(object sender, EventArgs e)
        {
            FF1M6 otherMenu = new FF1M6();
            this.Hide();
            otherMenu.ShowDialog();
        }

        private void label9_Click(object sender, EventArgs e)
        {
            FF1M7 otherMenu = new FF1M7();
            this.Hide();
            otherMenu.ShowDialog();
        }
        private void LoadParticipantID()
        {
            try
            {
                string query = $@"SELECT p.participant_id FROM participants p
                                INNER JOIN event_participants ep ON ep.participant_id=p.participant_id
                                where p.role_id between 10 and 12 AND p.name='{LoggedInUser.userName}'";
                using (MySqlDataReader reader = DatabaseHelper.Instance.getData(query))
                {
                    if (reader == null || !reader.HasRows)
                    {
                        MessageBox.Show("No participant records found.");
                        return;
                    }
                    DataTable dt = new DataTable();
                    dt.Load(reader);
                    comboBox1.Items.Clear();
                    comboBox1.DisplayMember = "participant_id";
                    comboBox1.ValueMember = "participant_id";
                    comboBox1.DataSource = dt;
                    comboBox1.SelectedIndex = -1;
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading participant ID: " + ex.Message);
            }
        }
        public decimal GetTotalFee(int participantId,int eventId)
        {
            decimal totalFee = 0;
            try
            {
                string query = $"SELECT SUM(fee_amount) FROM event_participants WHERE participant_id = {participantId} AND event_id={eventId} AND payment_status_id IN (13)";
                using (MySqlDataReader reader = DatabaseHelper.Instance.getData(query))
                {
                    if (reader != null && reader.Read() && !reader.IsDBNull(0))
                    {
                        totalFee = reader.GetDecimal(0);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error calculating total fee: " + ex.Message);
            }

            return totalFee;
        }

        private void LoadEventIDs(int participantID)
        {
            try
            {
                string query = $@"SELECT e.event_id, e.event_name 
                                  FROM itec_events e
                                  INNER JOIN event_participants ep ON e.event_id=ep.event_id 
                                  WHERE ep.participant_id = {participantID}";
                using (MySqlDataReader reader = DatabaseHelper.Instance.getData(query))
                {
                    if (reader == null || !reader.HasRows)
                    {
                        comboBox2.DataSource = null;
                        comboBox2.Items.Clear();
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

                    comboBox2.DisplayMember = "DisplayText";
                    comboBox2.ValueMember = "event_id";
                    comboBox2.DataSource = dt;
                    comboBox2.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading Event IDs: " + ex.Message);
            }
        }
        private void button3_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedValue == null)
            {
                MessageBox.Show("Please select a Participant_id.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            int participant_id = Convert.ToInt32(comboBox1.SelectedValue);
            if (comboBox2.SelectedValue == null)
            {
                MessageBox.Show("Please select an Event.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            int event_id = Convert.ToInt32(comboBox2.SelectedValue);
            decimal totalFee = GetTotalFee(participant_id, event_id);
            MessageBox.Show($"Total Fee: {totalFee}");
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox1.SelectedValue != null && int.TryParse(comboBox1.SelectedValue.ToString(), out int participant_id))
            {
                LoadEventIDs(participant_id);
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            FF1M8 otherMenu = new FF1M8();
            this.Hide();
            otherMenu.ShowDialog();
        }
    }
}
