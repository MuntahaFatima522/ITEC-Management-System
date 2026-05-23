using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DbMid.UI
{
    public partial class FF1M5 : Form
    {
        public FF1M5()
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

        private void FF1M5_Load(object sender, EventArgs e)
        {

            dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.LightSeaGreen;
            dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font("Arial", 12, FontStyle.Bold);
            dataGridView1.EnableHeadersVisualStyles = false;

            dataGridView1.AutoGenerateColumns = false;
            dataGridView1.DataSource = null;
            string query = "SELECT * FROM itec_events";
            var reader = DatabaseHelper.Instance.getData(query);

            List<Event> eventList = new List<Event>();

            while (reader.Read())
            {
                eventList.Add(new Event()
                {
                    event_id = Convert.ToInt32(reader["event_id"]),
                    itec_id = Convert.ToInt32(reader["itec_id"]),
                    event_name = reader["event_name"].ToString(),
                    event_category_id = Convert.ToInt32(reader["event_category_id"]),
                    description = reader["description"].ToString(),
                    event_Date = Convert.ToDateTime(reader["event_date"]).ToString("yyyy-MM-dd"),
                    venue_id = Convert.ToInt32(reader["venue_id"]),
                    committee_id = Convert.ToInt32(reader["committee_id"]),
                });
            }


            eventBindingSource.DataSource = eventList;
            dataGridView1.DataSource = eventBindingSource;
            dataGridView1.ClearSelection();
            dataGridView1.SelectionMode = DataGridViewSelectionMode.CellSelect;
        }

        private void label9_Click(object sender, EventArgs e)
        {
            FF1M7 otherMenu = new FF1M7();
            this.Hide();
            otherMenu.ShowDialog();
        }
    }
}
