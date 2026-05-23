using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DbMid.BL;
using MySql.Data.MySqlClient;
using MySqlX.XDevAPI.Common;

namespace DbMid
{
    public partial class AF8M4 : Form
    {
        public AF8M4()
        {
            InitializeComponent();
            LoadEvents();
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

            AF8M1 otherMenu = new AF8M1();
            this.Hide();
            otherMenu.ShowDialog();
        }

        private void label7_Click(object sender, EventArgs e)
        {

            AF8M2 otherMenu = new AF8M2();
            this.Hide();
            otherMenu.ShowDialog();
        }

        private void label8_Click(object sender, EventArgs e)
        {

            AF8M3 otherMenu = new AF8M3();
            this.Hide();
            otherMenu.ShowDialog();
        }

        private void label9_Click(object sender, EventArgs e)
        {
            AF8M4 otherMenu = new AF8M4();
            this.Hide();
            otherMenu.ShowDialog();
        }

        private void LoadEvents()
        {
            try
            {
                string query = "SELECT event_id, event_name FROM itec_events";
                using (MySqlDataReader reader = DatabaseHelper.Instance.getData(query))
                {
                    if (reader == null || !reader.HasRows)
                    {
                        MessageBox.Show("No event records found.");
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
                MessageBox.Show("Error loading rank: " + ex.Message);
            }
        }
        private void LoadRecords(int event_id)
        {
            dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.LightSeaGreen;
            dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font("Arial", 12, FontStyle.Bold);
            dataGridView1.EnableHeadersVisualStyles = false;

            dataGridView1.AutoGenerateColumns = false;
            dataGridView1.DataSource = null;
            string query = $@"
            SELECT er.event_id, er.participant_id, er.team_id, er.score, 
            l.value AS position_name, er.remarks 
            FROM event_results er
            LEFT JOIN lookup l ON er.position = l.lookup_id 
            WHERE l.category = 'EventPositions' AND er.event_id = {event_id}
            ORDER BY er.position ASC, er.score DESC";

            using (MySqlDataReader reader = DatabaseHelper.Instance.getData(query))
            {
                if (reader == null || !reader.HasRows)
                {
                    MessageBox.Show("No leaderboard data available.");
                    return;
                }

                List<Event_Results> resultList = new List<Event_Results>();

                while (reader.Read())
                {
                    resultList.Add(new Event_Results()
                    {
                        event_id = Convert.ToInt32(reader["event_id"]),
                        participant_id = Convert.ToInt32(reader["participant_id"]),
                        team_id = Convert.ToInt32(reader["team_id"]),
                        position_name = reader["position_name"].ToString(),
                        score = Convert.ToDecimal(reader["score"]),
                        remarks = reader["remarks"].ToString()
                    });
                }

                eventResultsBindingSource.DataSource = resultList;
                dataGridView1.DataSource = eventResultsBindingSource;
                dataGridView1.ClearSelection();
                dataGridView1.SelectionMode = DataGridViewSelectionMode.CellSelect;
            }
        }



        private void button3_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedValue == null)
            {
                MessageBox.Show("Please select an event_id.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            int event_id = Convert.ToInt32(comboBox1.SelectedValue);
            LoadRecords(event_id);
        }
    }
}
