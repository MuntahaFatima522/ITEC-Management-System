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

namespace DbMid
{
    public partial class AF3M4 : Form
    {
        public AF3M4()
        {
            InitializeComponent();
            LoadITEC_ID();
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

            AF3M1 otherMenu = new AF3M1();
            this.Hide();
            otherMenu.ShowDialog();
        }

        private void label7_Click(object sender, EventArgs e)
        {

            AF3M2 otherMenu = new AF3M2();
            this.Hide();
            otherMenu.ShowDialog();
        }

        private void label8_Click(object sender, EventArgs e)
        {

            AF3M3 otherMenu = new AF3M3();
            this.Hide();
            otherMenu.ShowDialog();
        }

        private void label9_Click(object sender, EventArgs e)
        {
            AF3M4 otherMenu = new AF3M4();
            this.Hide();
            otherMenu.ShowDialog();
        }
        private void LoadEvent_ID(int itec_id)
        {
            try
            {
                string query = $"SELECT event_id, event_name FROM itec_events WHERE itec_id = {itec_id}";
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

                    comboBox2.DisplayMember = "DisplayText";
                    comboBox2.ValueMember = "itec_id";
                    comboBox2.DataSource = dt;
                    comboBox2.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading itec_id: " + ex.Message);
            }
        }
        private void LoadRecords(int itec_id, int event_id)
        {
            try
            {
                dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.LightSeaGreen;
                dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                dataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font("Arial", 12, FontStyle.Bold);
                dataGridView1.EnableHeadersVisualStyles = false;
                dataGridView1.AutoGenerateColumns = false;
                dataGridView1.DataSource = null;

                string query = $@"
                          SELECT 
                         t.team_id, 
                         t.team_name, 
                         p.participant_id, 
                         p.name as participant_name
                         FROM teams t
                         INNER JOIN team_participants tp ON t.team_id = tp.team_id
                         INNER JOIN event_participants ep ON tp.participant_id = ep.participant_id AND t.event_id=ep.event_id
                         INNER JOIN participants p ON ep.participant_id = p.participant_id
                         WHERE p.itec_id = {itec_id} AND ep.event_id = {event_id}
                         Order by team_id";


                using (MySqlDataReader reader = DatabaseHelper.Instance.getData(query))
                {
                    if (reader == null || !reader.HasRows)
                    {
                        MessageBox.Show("No teams found for the selected event_id.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }

                    List<Team_Participant> teamList = new List<Team_Participant>();

                    while (reader.Read())
                    {
                        teamList.Add(new Team_Participant()
                        {
                            team_id = Convert.ToInt32(reader["team_id"]),
                            team_name = reader["team_name"].ToString(),
                            participant_id = Convert.ToInt32(reader["participant_id"]),
                            participant_name = reader["participant_name"].ToString()
                        });
                    }

                    teamParticipantBindingSource.DataSource = teamList;
                    dataGridView1.DataSource = teamParticipantBindingSource;
                    dataGridView1.ClearSelection();
                    dataGridView1.SelectionMode = DataGridViewSelectionMode.CellSelect;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading participants: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox2.SelectedIndex != -1)
            {
                int itec_id = Convert.ToInt32(comboBox2.SelectedValue);
                LoadEvent_ID(itec_id);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedValue == null)
            {
                MessageBox.Show("Please select an event.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            int event_id = Convert.ToInt32(comboBox1.SelectedValue);

            if (comboBox2.SelectedValue == null)
            {
                MessageBox.Show("Please select an ITEC.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            int itec_id = Convert.ToInt32(comboBox2.SelectedValue);
            LoadRecords(itec_id, event_id);
        }
    }
}
