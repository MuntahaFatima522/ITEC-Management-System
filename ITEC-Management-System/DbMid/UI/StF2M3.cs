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
    public partial class StF2M3 : Form
    {
        public StF2M3()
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

            StudentForm otherMenu = new StudentForm();
            this.Hide();
            otherMenu.ShowDialog();
        }
        private void label5_Click(object sender, EventArgs e)
        {
            StF2M1 otherMenu = new StF2M1();
            this.Hide();
            otherMenu.ShowDialog();
        }

        private void label6_Click(object sender, EventArgs e)
        {
            StF2M2 otherMenu = new StF2M2();
            this.Hide();
            otherMenu.ShowDialog();
        }

        private void label7_Click(object sender, EventArgs e)
        {
            StF2M3 otherMenu = new StF2M3();
            this.Hide();
            otherMenu.ShowDialog();
        }
        private void label3_Click(object sender, EventArgs e)
        {
            StF2M5 otherMenu = new StF2M5();
            this.Hide();
            otherMenu.ShowDialog();
        }
        private void StF2M3_Load(object sender, EventArgs e)
        {
            dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.LightSeaGreen;
            dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font("Arial", 12, FontStyle.Bold);
            dataGridView1.EnableHeadersVisualStyles = false;

            dataGridView1.AutoGenerateColumns = false;
            dataGridView1.DataSource = null;
            string query = "SELECT * FROM teams";
            var reader = DatabaseHelper.Instance.getData(query);

            List<Team> teamList = new List<Team>();

            while (reader.Read())
            {
                teamList.Add(new Team()
                {
                    team_id = Convert.ToInt32(reader["team_id"]),
                    event_id = Convert.ToInt32(reader["event_id"]),
                    team_name = reader["team_name"].ToString(),
                });
            }


            teamBindingSource.DataSource = teamList;
            dataGridView1.DataSource = teamBindingSource;
            dataGridView1.ClearSelection();
            dataGridView1.SelectionMode = DataGridViewSelectionMode.CellSelect;
        }

        private void label2_Click(object sender, EventArgs e)
        {
            StF2M4 otherMenu = new StF2M4();
            this.Hide();
            otherMenu.ShowDialog();
        }
    }
}
