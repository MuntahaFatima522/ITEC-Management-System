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
    public partial class AF1M4 : Form
    {
        public AF1M4()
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
            AF1M1 otherMenu = new AF1M1();
            this.Hide();
            otherMenu.ShowDialog();
        }

        private void label7_Click(object sender, EventArgs e)
        {
            AF1M2 otherMenu = new AF1M2();
            this.Hide();
            otherMenu.ShowDialog();
        }

        private void label8_Click(object sender, EventArgs e)
        {
            AF1M3 otherMenu = new AF1M3();
            this.Hide();
            otherMenu.ShowDialog();
        }

        private void label9_Click(object sender, EventArgs e)
        {
            AF1M4 otherMenu = new AF1M4();
            this.Hide();
            otherMenu.ShowDialog();
        }

        private void M1S4_Load(object sender, EventArgs e)
        {
            dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.LightSeaGreen;
            dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font("Arial", 12, FontStyle.Bold);
            dataGridView1.EnableHeadersVisualStyles = false;

            dataGridView1.AutoGenerateColumns = false;
            dataGridView1.DataSource = null;
            string query = "SELECT * FROM itec_editions";
            var reader = DatabaseHelper.Instance.getData(query);

            List<Edition> editionList = new List<Edition>();

            while (reader.Read())
            {
                editionList.Add(new Edition()
                {
                    itec_id = Convert.ToInt32(reader["itec_id"]),
                    year = Convert.ToInt32(reader["year"]),
                    theme = reader["theme"].ToString(),
                    description = reader["description"].ToString()
                });
            }


            editionBindingSource.DataSource = editionList;
            dataGridView1.DataSource = editionBindingSource;
            dataGridView1.ClearSelection();
            dataGridView1.SelectionMode = DataGridViewSelectionMode.CellSelect;
        }
    }
}
