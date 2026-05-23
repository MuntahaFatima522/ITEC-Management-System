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
    public partial class AF2M5 : Form
    {
        public AF2M5()
        {
            InitializeComponent();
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
        private void AF2M5_Load(object sender, EventArgs e)
        {
            dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.LightSeaGreen;
            dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font("Arial", 12, FontStyle.Bold);
            dataGridView1.EnableHeadersVisualStyles = false;

            dataGridView1.AutoGenerateColumns = false;
            dataGridView1.DataSource = null;

            string query = "SELECT * FROM venues";

            var reader = DatabaseHelper.Instance.getData(query);
            List<Venue> venueList = new List<Venue>();

            while (reader.Read())
            {
                venueList.Add(new Venue()
                {
                    venue_id = Convert.ToInt32(reader["venue_id"]),
                    venue_name = reader["venue_name"].ToString(),
                    capacity = Convert.ToInt32(reader["capacity"]),
                    location = reader["location"].ToString()
                });
            }

            venueBindingSource.DataSource = venueList;
            dataGridView1.DataSource = venueBindingSource;
            dataGridView1.ClearSelection();
            dataGridView1.SelectionMode = DataGridViewSelectionMode.CellSelect;
        }  
    }
}
