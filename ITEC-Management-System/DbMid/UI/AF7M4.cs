using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DbMid
{
    public partial class AF7M4 : Form
    {
        public AF7M4()
        {
            InitializeComponent();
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

        private void AF7M4_Load(object sender, EventArgs e)
        {
            dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.LightSeaGreen;
            dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font("Arial", 12, FontStyle.Bold);
            dataGridView1.EnableHeadersVisualStyles = false;

            dataGridView1.AutoGenerateColumns = false;
            dataGridView1.DataSource = null;

            string query = "SELECT venue_allocation_id, event_id, venue_id, assigned_date, assigned_time FROM venue_allocations";
            var reader = DatabaseHelper.Instance.getData(query);

            List<VenueAllocation> venueAllocationList = new List<VenueAllocation>();

            while (reader.Read())
            {
                venueAllocationList.Add(new VenueAllocation()
                {
                    venue_allocation_id = Convert.ToInt32(reader["venue_allocation_id"]),
                    event_id = Convert.ToInt32(reader["event_id"]),
                    venue_id = Convert.ToInt32(reader["venue_id"]),
                    assignedDate = Convert.ToDateTime(reader["assigned_date"]).ToString("yyyy-MM-dd"),
                    assignedTime = reader["assigned_time"].ToString()  
                });
            }

            venueAllocationBindingSource.DataSource = venueAllocationList;
            dataGridView1.DataSource = venueAllocationBindingSource;
            dataGridView1.ClearSelection();
            dataGridView1.SelectionMode = DataGridViewSelectionMode.CellSelect;

        }
    }
}
