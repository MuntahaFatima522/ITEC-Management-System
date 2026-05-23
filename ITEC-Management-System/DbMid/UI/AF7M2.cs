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
using MySql.Data.MySqlClient;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace DbMid
{
    public partial class AF7M2 : Form
    {
        public AF7M2()
        {
            InitializeComponent();
            LoadEvent_ID();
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

            AF7M1 otherMenu = new AF7M1();
            this.Hide();
            otherMenu.ShowDialog();
        }

        private void label7_Click(object sender, EventArgs e)
        {

            AF7M2 otherMenu = new AF7M2();
            this.Hide();
            otherMenu.ShowDialog();
        }

        private void label8_Click(object sender, EventArgs e)
        {

            AF7M3 otherMenu = new AF7M3();
            this.Hide();
            otherMenu.ShowDialog();
        }

        private void label9_Click(object sender, EventArgs e)
        {
            AF7M4 otherMenu = new AF7M4();
            this.Hide();
            otherMenu.ShowDialog();
        }
        private bool IsVenueAlreadyAllocated(int event_id, int venue_id, string assigned_date, string assigned_time)
        {
            try
            {
                string query = $"SELECT COUNT(*) FROM venue_allocations WHERE event_id = {event_id} AND venue_id = {venue_id} AND assigned_date = '{assigned_date}' AND assigned_time = '{assigned_time}'";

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
                MessageBox.Show("Error checking venue allocation: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }
        private bool IsVenueAllocated(int venue_id, int event_id, string assigned_date, string assigned_time)
        {
            try
            {
                string query = $@"
            SELECT COUNT(*) FROM venue_allocations va
            JOIN itec_events ie ON va.event_id = ie.event_id
            WHERE va.venue_id = {venue_id}
            AND va.assigned_date = '{assigned_date}'
            AND va.assigned_time = '{assigned_time}'
            AND ie.itec_id = (SELECT itec_id FROM itec_events WHERE event_id = {event_id})";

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
                MessageBox.Show("Error checking venue allocation: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return true; 
            }
        }


        private void LoadEvent_ID()
        {
            try
            {
                string query = "SELECT event_id, event_name FROM itec_events";
                using (MySqlDataReader reader = DatabaseHelper.Instance.getData(query))
                {
                    if (reader == null || !reader.HasRows)
                    {
                        MessageBox.Show("No events records found.");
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

        private void LoadVenue_ID(int event_id)
        {
            try
            {
                string query = $@"SELECT v.venue_id, v.venue_name FROM venues v 
                               JOIN itec_events e ON v.venue_id = e.venue_id 
                               WHERE e.event_id = {event_id}";

                using (MySqlDataReader reader = DatabaseHelper.Instance.getData(query))
                {
                    if (reader == null || !reader.HasRows)
                    {
                        MessageBox.Show("No venues found for the selected event.");
                        return;
                    }

                    DataTable dt = new DataTable();
                    dt.Load(reader);

                    dt.Columns.Add("DisplayText", typeof(string));

                    foreach (DataRow row in dt.Rows)
                    {
                        row["DisplayText"] = $"{row["venue_id"]} - {row["venue_name"]}";
                    }

                    comboBox2.DisplayMember = "DisplayText";
                    comboBox2.ValueMember = "venue_id";
                    comboBox2.DataSource = dt;
                    comboBox2.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading venues: " + ex.Message);
            }
        }
        private void LoadEvent_Date(int event_id,int venue_id)
        {
            try
            {
                string query = $@"SELECT event_date FROM itec_events 
                          WHERE event_id = {event_id} and venue_id='{venue_id}'";

                using (MySqlDataReader reader = DatabaseHelper.Instance.getData(query))
                {
                    if (reader == null || !reader.HasRows)
                    {
                        MessageBox.Show("No event date found for the selected event.");
                        return;
                    }

                    DataTable dt = new DataTable();
                    dt.Load(reader);

                    dt.Columns.Add("DisplayText", typeof(string));

                    foreach (DataRow row in dt.Rows)
                    {
                        row["DisplayText"] = Convert.ToDateTime(row["event_date"]).ToString("yyyy-MM-dd");
                    }

                    comboBox3.DisplayMember = "DisplayText"; 
                    comboBox3.ValueMember = "event_date";
                    comboBox3.DataSource = dt;
                    comboBox3.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading event date: " + ex.Message);
            }
        }


        private void button3_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(textBox1.Text, out int venue_allocation_id))
            {
                MessageBox.Show("Invalid Venue_Allocation_ID! Please enter a valid number.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBox1.Focus();
                return;
            }


            if (comboBox1.SelectedItem == null)
            {
                MessageBox.Show("Please select an event.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            int event_id = Convert.ToInt32(comboBox1.SelectedValue);

            if (comboBox2.SelectedItem == null)
            {
                MessageBox.Show("Please select a venue.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            int venue_id = Convert.ToInt32(comboBox2.SelectedValue);



            if (comboBox3.SelectedItem == null)
            {
                MessageBox.Show("Please select a date.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            string formattedAssignedDate = comboBox3.Text;




            bool isValidTime = DateTime.TryParseExact(textBox5.Text, "HH:mm:ss",
            CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime assigned_time);

            if (!isValidTime)
            {
                MessageBox.Show("Invalid Time! Please enter time in HH:MM:SS format (24-hour).",
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBox5.Clear();
                textBox5.Focus();
                return;
            }
            string formattedAssignedTime = assigned_time.ToString("hh:mm:ss");

            if (IsVenueAlreadyAllocated(event_id, venue_id, formattedAssignedDate, formattedAssignedTime))
            {
                MessageBox.Show("This venue is already allocated for the selected event, date, and time. Please choose another slot.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (IsVenueAllocated(venue_id, event_id, formattedAssignedDate, formattedAssignedTime))
            {
                MessageBox.Show("Venue is already allocated for another event of the same ITEC ID at this date and time.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }


            VenueAllocation va = new VenueAllocation(venue_allocation_id, event_id, venue_id, formattedAssignedDate, formattedAssignedTime);
            va.AddVenueAllocation();
            MessageBox.Show("Venue allocated to event successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox1.SelectedValue != null)
            {
                int event_id = Convert.ToInt32(comboBox1.SelectedValue);
                LoadVenue_ID(event_id);
            }
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox2.SelectedValue != null)
            {
                int event_id = Convert.ToInt32(comboBox1.SelectedValue);
                int venue_id = Convert.ToInt32(comboBox2.SelectedValue);
                LoadEvent_Date(event_id,venue_id);
            }
        }
    }
}
