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
    public partial class AF7M3 : Form
    {
        public AF7M3()
        {
            InitializeComponent();
            LoadVenueAllocation_ID();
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
        private void LoadVenueAllocation_ID()
        {
            try
            {
                string query = "SELECT venue_allocation_id FROM venue_allocations"; 

                using (MySqlDataReader reader = DatabaseHelper.Instance.getData(query))
                {
                    if (reader == null || !reader.HasRows)
                    {
                        MessageBox.Show("No venue allocation records found.");
                        return;
                    }

                    DataTable dt = new DataTable();
                    dt.Load(reader);

                    comboBox1.DisplayMember = "venue_allocation_id"; 
                    comboBox1.ValueMember = "venue_allocation_id";
                    comboBox1.DataSource = dt;
                    comboBox1.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading venue allocation IDs: " + ex.Message);
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedValue == null)
            {
                MessageBox.Show("Please select a venue_allocation_id.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            int venue_allocation_id = Convert.ToInt32(comboBox1.SelectedValue);
            VenueAllocation.RemoveVenueAllocation(venue_allocation_id);
            MessageBox.Show("Venue Disallocated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
