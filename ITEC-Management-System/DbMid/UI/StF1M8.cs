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
    public partial class StF1M8 : Form
    {
        public StF1M8()
        {
            InitializeComponent();
            LoadRegistrations();
            LoadPaymentStatus();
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

        private void LoadRegistrations()
        {
            try
            {
                string query = $@"SELECT ep.registration_id,e.event_name FROM event_participants ep 
                                INNER JOIN participants p ON ep.participant_id = p.participant_id 
                                INNER JOIN itec_events e ON e.event_id=ep.event_id
                                WHERE p.role_id=9  AND name='{LoggedInUser.userName}' AND ep.payment_status_id=13";
                using (MySqlDataReader reader = DatabaseHelper.Instance.getData(query))
                {
                    if (reader == null || !reader.HasRows)
                    {
                        MessageBox.Show("No registration records found.");
                        return;
                    }
                    DataTable dt = new DataTable();
                    dt.Load(reader);

                    dt.Columns.Add("DisplayText", typeof(string));

                    foreach (DataRow row in dt.Rows)
                    {
                        row["DisplayText"] = $"{row["registration_id"]} - {row["event_name"]}";
                    }
                    comboBox1.DisplayMember = "DisplayText";
                    comboBox1.ValueMember = "registration_id";
                    comboBox1.DataSource = dt;
                    comboBox1.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading Registration IDs: " + ex.Message);
            }
        }

        private void LoadPaymentStatus()
        {
            try
            {
                string query = "SELECT lookup_id,value FROM lookup where category='PaymentStatus' and lookup_id<>13";
                using (MySqlDataReader reader = DatabaseHelper.Instance.getData(query))
                {
                    if (reader == null || !reader.HasRows)
                    {
                        MessageBox.Show("No payment records found.");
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
                MessageBox.Show("Error loading payment status: " + ex.Message);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedValue == null)
            {
                MessageBox.Show("Please select a registration.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            int registration_id = Convert.ToInt32(comboBox1.SelectedValue);
            if (comboBox3.SelectedValue == null)
            {
                MessageBox.Show("Please select a payment_status_id.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            int payment_status_id = Convert.ToInt32(comboBox3.SelectedValue);
            Event_Participant ep = new Event_Participant(registration_id,payment_status_id);
            ep.EditPaymentStatus();
            MessageBox.Show("Payment Status Updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
