using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace DbMid
{
    public partial class AF7M1 : Form
    {
        public AF7M1()
        {
            InitializeComponent();
            LoadVenues();
            textBox4.Text = "UET Lahore";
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

        private bool IsVenueIDExists(int venue_id)
        {
            try
            {
                string query = $"SELECT COUNT(*) FROM venues WHERE venue_id = {venue_id}";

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
                MessageBox.Show("Error checking Venue ID: " + ex.Message);
            }
            return false;
        }

        private void LoadVenues()
        {
            try
            {
                comboBox1.Items.Clear(); 

                comboBox1.Items.Add("Auditorium");
                comboBox1.Items.Add("Classrooms");
                comboBox1.Items.Add("Open Areas");
                comboBox1.Items.Add("Labs");
                comboBox1.Items.Add("JJ Ground");
                comboBox1.Items.Add("Transportation Hall");
                comboBox1.Items.Add("Lecture Theatre");

                comboBox1.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading venues: " + ex.Message);
            }
        }

        private bool IsVenueAlreadyExists(string venueName, int capacity, string location)
        {
            try
            {
                string query = $"SELECT COUNT(*) FROM venues WHERE venue_name = '{venueName}' AND capacity = {capacity} AND location = '{location}'";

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
                MessageBox.Show("Error checking venue: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(textBox1.Text, out int venue_id))
            {
                MessageBox.Show("Invalid Venue_ID! Please enter a valid number.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBox1.Focus();
                return;
            }
            if (IsVenueIDExists(venue_id))
            {
                MessageBox.Show("Venue ID already exists! Please enter a unique ID.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox1.Focus();
                return;
            }

            if (comboBox1.SelectedItem == null)
            {
                MessageBox.Show("Please select a venue.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            string venue_name = comboBox1.SelectedItem.ToString();

            if (!int.TryParse(textBox3.Text, out int capacity))
            {
                MessageBox.Show("Invalid capacity! Please enter a valid number.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBox3.Focus();
                return;
            }

            string location = textBox4.Text; 

            if (IsVenueAlreadyExists(venue_name, capacity, location))
            {
                MessageBox.Show("This venue already exists!", "Duplicate Venue", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Venue v = new Venue(venue_id, venue_name, capacity, location);
            v.AddVenue();

            MessageBox.Show("New venue added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
