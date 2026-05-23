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
    public partial class SF3M4 : Form
    {
        public SF3M4()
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

            SponsorForm otherMenu = new SponsorForm();
            this.Hide();
            otherMenu.ShowDialog();
        }

        private void label6_Click(object sender, EventArgs e)
        {

            SF3M1 otherMenu = new SF3M1();
            this.Hide();
            otherMenu.ShowDialog();
        }

        private void label7_Click(object sender, EventArgs e)
        {

            SF3M2 otherMenu = new SF3M2();
            this.Hide();
            otherMenu.ShowDialog();
        }

        private void label8_Click(object sender, EventArgs e)
        {

            SF3M3 otherMenu = new SF3M3();
            this.Hide();
            otherMenu.ShowDialog();
        }

        private void label9_Click(object sender, EventArgs e)
        {
            SF3M4 otherMenu = new SF3M4();
            this.Hide();
            otherMenu.ShowDialog();
        }

        private void SF3M4_Load(object sender, EventArgs e)
        {
            dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.LightSeaGreen;
            dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font("Arial", 12, FontStyle.Bold);
            dataGridView1.EnableHeadersVisualStyles = false;
            dataGridView1.AutoGenerateColumns = false;
            dataGridView1.DataSource = null;
            string query = "SELECT * FROM vendors";
            var reader = DatabaseHelper.Instance.getData(query);

            List<Vendor> vendorList = new List<Vendor>();

            while (reader.Read())
            {
                vendorList.Add(new Vendor()
                {
                    vendor_id = Convert.ToInt32(reader["vendor_id"]),
                    vendor_name = reader["vendor_name"].ToString(),
                    contact = reader["contact"].ToString(),
                    service_type = reader["service_type"].ToString(),
                });
            }


            vendorBindingSource.DataSource = vendorList;
            dataGridView1.DataSource = vendorBindingSource;
            dataGridView1.ClearSelection();
            dataGridView1.SelectionMode = DataGridViewSelectionMode.CellSelect;
        }
    }
}
