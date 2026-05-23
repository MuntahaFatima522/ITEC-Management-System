using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DbMid.UI;
using MySql.Data.MySqlClient;

namespace DbMid
{
    public partial class AF2M2 : Form
    {
        public AF2M2()
        {
            InitializeComponent();
            LoadEvent_ID();
            LoadITEC_ID();
            LoadVenues();
            LoadCategories();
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

            AF2M1 otherMenu = new AF2M1();
            this.Hide();
            otherMenu.ShowDialog();
        }

        private void label7_Click(object sender, EventArgs e)
        {

            AF2M2 otherMenu = new AF2M2();
            this.Hide();
            otherMenu.ShowDialog();
        }

        private void label8_Click(object sender, EventArgs e)
        {

            AF2M3 otherMenu = new AF2M3();
            this.Hide();
            otherMenu.ShowDialog();
        }

        private void label9_Click(object sender, EventArgs e)
        {
            AF2M4 otherMenu = new AF2M4();
            this.Hide();
            otherMenu.ShowDialog();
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

                    comboBox5.DisplayMember = "DisplayText";
                    comboBox5.ValueMember = "event_id";
                    comboBox5.DataSource = dt;
                    comboBox5.SelectedIndex = -1;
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

        private void LoadCommittees(int itecId)
        {
            try
            {
                string query = $"SELECT committee_id, committee_name FROM committees WHERE itec_id = {itecId}";
                using (MySqlDataReader reader = DatabaseHelper.Instance.getData(query))
                {
                    if (reader == null || !reader.HasRows)
                    {
                        MessageBox.Show("No committees found for the selected ITEC ID.");
                        comboBox4.DataSource = null;
                        return;
                    }

                    DataTable dt = new DataTable();
                    dt.Load(reader);
                    comboBox4.DataSource = null;
                    comboBox4.DisplayMember = "committee_name";
                    comboBox4.ValueMember = "committee_id";
                    comboBox4.DataSource = dt;
                    comboBox4.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading committees: " + ex.Message);
            }
        }
        private void LoadVenues()
        {
            try
            {
                string query = "SELECT venue_id, venue_name FROM venues";
                using (MySqlDataReader reader = DatabaseHelper.Instance.getData(query))
                {
                    if (reader == null || !reader.HasRows)
                    {
                        MessageBox.Show("No venue records found.");
                        return;
                    }

                    DataTable dt = new DataTable();
                    dt.Load(reader);
                    comboBox3.Items.Clear();
                    comboBox3.DisplayMember = "venue_name";
                    comboBox3.ValueMember = "venue_id";
                    comboBox3.DataSource = dt;
                    comboBox3.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading venues: " + ex.Message);
            }
        }

        private void LoadCategories()
        {
            try
            {
                string query = "SELECT * FROM event_categories";
                using (MySqlDataReader reader = DatabaseHelper.Instance.getData(query))
                {
                    if (reader == null || !reader.HasRows)
                    {
                        MessageBox.Show("No category records found.");
                        return;
                    }

                    DataTable dt = new DataTable();
                    dt.Load(reader);
                    comboBox2.Items.Clear();
                    comboBox2.DisplayMember = "category_name";
                    comboBox2.ValueMember = "event_category_id";
                    comboBox2.DataSource = dt;
                    comboBox2.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading categories: " + ex.Message);
            }
        }


        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox1.SelectedItem != null)
            {
                int itec_id = Convert.ToInt32(comboBox1.SelectedValue);
                LoadCommittees(itec_id);
            }
        }
        private bool IsEventAlreadyExists(int itec_id, string event_name, int category_id, string description, string formatted_date, int venue_id, int committee_id)
        {
            try
            {
                string query = $@"
            SELECT COUNT(*) FROM itec_events 
            WHERE itec_id = {itec_id} 
            AND event_name = '{event_name}' 
            AND event_category_id = {category_id} 
            AND description = '{description}'
            AND event_date = '{formatted_date}' 
            AND venue_id = {venue_id} 
            AND committee_id = {committee_id}";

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
                MessageBox.Show("Error checking existing event record: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }
        private void button3_Click(object sender, EventArgs e)
        {
            if (comboBox5.SelectedValue == null)
            {
                MessageBox.Show("Please select an event_id.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            int event_id = Convert.ToInt32(comboBox5.SelectedValue);

            if (comboBox1.SelectedValue == null)
            {
                MessageBox.Show("Please select an itec_id.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            int itec_id = Convert.ToInt32(comboBox1.SelectedValue);

            if (comboBox2.SelectedValue == null)
            {
                MessageBox.Show("Please select a category.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            int category_id = Convert.ToInt32(comboBox2.SelectedValue);


            if (comboBox3.SelectedValue == null)
            {
                MessageBox.Show("Please select a venue.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            int venue_id = Convert.ToInt32(comboBox3.SelectedValue);

            if (comboBox4.SelectedValue == null)
            {
                MessageBox.Show("Please select a committee.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            int committee_id = Convert.ToInt32(comboBox4.SelectedValue);

            if (string.IsNullOrWhiteSpace(textBox3.Text))
            {
                MessageBox.Show("Event name cannot be empty!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox3.Focus();
                return;
            }
            string event_name = textBox3.Text;
            string description = textBox7.Text;

            if (!DateTime.TryParse(textBox8.Text, out DateTime date_recorded))
            {
                MessageBox.Show("Invalid date format! Please enter a valid date(yyyy-mm-dd).", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            string formatted_date = date_recorded.ToString("yyyy-MM-dd");
            if (IsEventAlreadyExists(itec_id, event_name, category_id, description, formatted_date, venue_id, committee_id))
            {
                MessageBox.Show("An event with the same details already exists in the same ITEC!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            Event ev = new Event(event_id, itec_id, event_name, category_id, description, formatted_date, venue_id, committee_id);
            ev.EditEvent();
            MessageBox.Show("Event edited successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

        }

        private void button4_Click(object sender, EventArgs e)
        {
            AF2M5 otherMenu = new AF2M5();
            this.Hide();
            otherMenu.ShowDialog();
        }
    }
}
