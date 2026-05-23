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
    public partial class StF1M4 : Form
    {
        public StF1M4()
        {
            InitializeComponent();

            comboBox1.SelectedIndexChanged -= comboBox1_SelectedIndexChanged;
            comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged;

            LoadParticipantID();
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
        private bool IsRegistrationIDExists(int registration_id)
        {
            try
            {
                string query = $"SELECT COUNT(*) FROM event_participants WHERE registration_id = {registration_id}";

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
                MessageBox.Show("Error checking registration ID: " + ex.Message);
            }
            return false;
        }

        private void LoadParticipantID()
        {
            try
            {
                string query = $"SELECT participant_id FROM participants where role_id=9  AND name='{LoggedInUser.userName}'";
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

        private void LoadParticipantEvents(int participant_id)
        {
            try
            {
                string query = $@"
                SELECT e.event_id, e.event_name 
                FROM itec_events e
                INNER JOIN participants p ON p.itec_id=e.itec_id
                WHERE p.participant_id={participant_id}"
            ;

                using (MySqlDataReader reader = DatabaseHelper.Instance.getData(query))
                {
                    DataTable dt = new DataTable();
                    dt.Load(reader);

                    if (dt.Rows.Count == 0)
                    {
                        MessageBox.Show("No registered events found for this participant.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        comboBox2.DataSource = null;
                        return;
                    }
                    comboBox2.DataSource = null;
                    comboBox2.DisplayMember = "event_name"; 
                    comboBox2.ValueMember = "event_id"; 
                    comboBox2.DataSource = dt;
                    comboBox2.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading events: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadPaymentStatus()
        {
            try
            {
                string query = "SELECT lookup_id,value FROM lookup where category='PaymentStatus' and lookup_id=13";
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

        private int GetEventCategoryId(int event_id)
        {
            int categoryId = 0;
            string query = $"SELECT event_category_id FROM itec_events WHERE event_id = {event_id}";

            using (MySqlDataReader reader = DatabaseHelper.Instance.getData(query))
            {
                if (reader.Read())
                {
                    categoryId = reader.GetInt32(0);
                }
            }

            return categoryId;
        }

        private string GetCategoryName(int categoryId)
        {
            string categoryName = "";
            string query = $"SELECT category_name FROM event_categories WHERE event_category_id = {categoryId}";

            using (MySqlDataReader reader = DatabaseHelper.Instance.getData(query))
            {
                if (reader.Read())
                {
                    categoryName = reader.GetString(0);
                }
            }

            return categoryName;
        }
        private bool IsEventParticipantAlreadyRegistered(int participant_id, int event_id, int payment_status_id, decimal fee_amount)
        {
            try
            {
                string query = $@"
            SELECT COUNT(*) FROM event_participants 
            WHERE participant_id = {participant_id} 
            AND event_id = {event_id} 
            AND payment_status_id = {payment_status_id} 
            AND fee_amount = {fee_amount}";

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
                MessageBox.Show("Error checking existing event participant record: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(textBox1.Text, out int registration_id))
            {
                MessageBox.Show("Invalid Registration ID! Please enter a valid number.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBox1.Focus();
                return;
            }
            if (IsRegistrationIDExists(registration_id))
            {
                MessageBox.Show("Registration ID already exists! Please enter a unique ID.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox1.Focus();
                return;
            }


            if (comboBox1.SelectedValue == null)
            {
                MessageBox.Show("Please select a participant_id.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            int participant_id = Convert.ToInt32(comboBox1.SelectedValue);



            if (comboBox2.SelectedValue == null)
            {
                MessageBox.Show("Please select an event_id.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            int event_id = Convert.ToInt32(comboBox2.SelectedValue);


            if (comboBox3.SelectedValue == null)
            {
                MessageBox.Show("Please select a payment_status_id.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            int payment_status_id = Convert.ToInt32(comboBox3.SelectedValue);

            decimal fee_amount = Convert.ToDecimal(textBox5.Text);
            if (IsEventParticipantAlreadyRegistered(participant_id, event_id, payment_status_id, fee_amount))
            {
                MessageBox.Show("This event participant is already registered with the same details!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Event_Participant ep = new Event_Participant(registration_id, event_id, participant_id, payment_status_id, fee_amount);
            ep.AddEventParticipant();

            MessageBox.Show("Student event Participant added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!comboBox1.Focused) 
                return;

            if (comboBox1.SelectedIndex != -1 && comboBox1.SelectedValue != null)
            {
                if (int.TryParse(comboBox1.SelectedValue.ToString(), out int participant_id) && participant_id > 0)
                {
                    LoadParticipantEvents(participant_id);
                }
            }
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!comboBox2.Focused)
                return;

            if (comboBox2.SelectedValue != null && int.TryParse(comboBox2.SelectedValue.ToString(), out int event_id) && event_id > 0)
            {
                int eventCategoryId = GetEventCategoryId(event_id);
                string categoryName = GetCategoryName(eventCategoryId);

                decimal fee_amount = 0;
                switch (eventCategoryId)
                {
                    case 5:
                        fee_amount = 5000;
                        break;
                    case 6:
                        fee_amount = 4000;
                        break;
                    case 7:
                        fee_amount = 3000;
                        break;
                    case 8:
                        fee_amount = 2000;
                        break;
                    default:
                        MessageBox.Show("Invalid Event Category! Fee cannot be determined.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                }

                textBox5.Text = fee_amount.ToString();
                textBox5.Enabled = false;

                MessageBox.Show($"This event is categorized as '{categoryName}', and the fee is Rs. {fee_amount}.",
                                "Event Fee Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}
