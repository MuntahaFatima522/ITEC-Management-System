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
using DbMid.Reports;
using MySql.Data.MySqlClient;

namespace DbMid.UI
{
    public partial class StF2M5 : Form
    {
        public StF2M5()
        {
            InitializeComponent();
            LoadParticipants();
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

        private void label2_Click(object sender, EventArgs e)
        {
            StF2M4 otherMenu = new StF2M4();
            this.Hide();
            otherMenu.ShowDialog();
        }

        private void label3_Click(object sender, EventArgs e)
        {
            StF2M5 otherMenu = new StF2M5();
            this.Hide();
            otherMenu.ShowDialog();
        }
        private void LoadParticipants()
        {
            try
            {
                string query = $"SELECT participant_id, name FROM participants where role_id=9 AND name='{LoggedInUser.userName}'";
                using (MySqlDataReader reader = DatabaseHelper.Instance.getData(query))
                {
                    if (reader == null || !reader.HasRows)
                    {
                        MessageBox.Show("No participant records found.");
                        return;
                    }
                    DataTable dt = new DataTable();
                    dt.Load(reader);

                    dt.Columns.Add("DisplayText", typeof(string));
                    foreach (DataRow row in dt.Rows)
                    {
                        row["DisplayText"] = $"{row["participant_id"]} - {row["name"]}";
                    }

                    comboBox1.DisplayMember = "DisplayText";
                    comboBox1.ValueMember = "participant_id";
                    comboBox1.DataSource = dt;
                    comboBox1.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading Participant IDs: " + ex.Message);
            }
        }

        private void LoadTeamsForParticipant(int participant_id)
        {
            try
            {
                string query = $@"
                                SELECT t.team_id, t.team_name 
                                FROM teams t
                                INNER JOIN team_participants tp ON t.team_id = tp.team_id
                                WHERE tp.participant_id = {participant_id}";

                using (MySqlDataReader reader = DatabaseHelper.Instance.getData(query))
                {
                    DataTable dt = new DataTable();
                    dt.Load(reader);

                    if (dt.Rows.Count == 0)
                    {
                        comboBox2.DataSource = null;
                        comboBox2.Items.Clear();
                        MessageBox.Show("No teams found for this participant's event.");
                        return;
                    }

                    comboBox2.DataSource = null;
                    comboBox2.Items.Clear();
                    comboBox2.DisplayMember = "team_name";
                    comboBox2.ValueMember = "team_id";
                    comboBox2.DataSource = dt;
                    comboBox2.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading teams: " + ex.Message);
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox1.SelectedValue != null && int.TryParse(comboBox1.SelectedValue.ToString(), out int participant_id))
            {
                LoadTeamsForParticipant(participant_id);
            }
        }

        private void LoadRecords(int participant_id,int team_id)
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
                SELECT er.result_id,er.event_id, er.participant_id, er.team_id, er.score, 
                l.value AS position_name, er.remarks 
                FROM event_results er
                LEFT JOIN lookup l ON er.position = l.lookup_id 
                WHERE l.category = 'EventPositions' AND er.participant_id = {participant_id} AND er.team_id={team_id}";

                using (MySqlDataReader reader = DatabaseHelper.Instance.getData(query))
                {
                    if (reader == null || !reader.HasRows)
                    {
                        MessageBox.Show("No result found for the selected IDs.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }

                    List<Event_Results> resultList = new List<Event_Results>();

                    while (reader.Read())
                    {
                        resultList.Add(new Event_Results()
                        {
                            result_id = Convert.ToInt32(reader["result_id"]),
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
            catch (Exception ex)
            {
                MessageBox.Show("Error loading Events: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void button3_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedValue == null)
            {
                MessageBox.Show("Please select a participant.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            int participant_id = Convert.ToInt32(comboBox1.SelectedValue);

            if (comboBox2.SelectedValue == null)
            {
                MessageBox.Show("Please select a team.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int team_id = Convert.ToInt32(comboBox2.SelectedValue);

            LoadRecords(participant_id,team_id);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Form5 otherMenu = new Form5();
            this.Hide();
            otherMenu.FormClosed += (s, args) => this.Show();
            otherMenu.ShowDialog();
        }
    }
}
