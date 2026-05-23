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
    public partial class AF8M2 : Form
    {
        public AF8M2()
        {
            InitializeComponent();
            LoadResults();
            LoadEventPositions();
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
        private void LoadResults()
        {
            try
            {
                string query = "SELECT result_id FROM event_results"; 

                using (MySqlDataReader reader = DatabaseHelper.Instance.getData(query))
                {
                    if (reader == null || !reader.HasRows)
                    {
                        MessageBox.Show("No result records found.");
                        return;
                    }

                    DataTable dt = new DataTable();
                    dt.Load(reader);

                    comboBox4.DisplayMember = "result_id"; 
                    comboBox4.ValueMember = "result_id";
                    comboBox4.DataSource = dt;
                    comboBox4.SelectedIndex = -1; 
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading result IDs: " + ex.Message);
            }
        }
        private void LoadEvents(int res_id)
        {
            try
            {
                string query = $@"SELECT e.event_id, e.event_name FROM itec_events e
                                INNER JOIN event_results r ON r.event_id=e.event_id
                                AND r.result_id={res_id}";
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
                MessageBox.Show("Error loading roles: " + ex.Message);
            }
        }

        private void LoadParticipants(int event_id)
        {
            try
            {
                string query = $@"
            SELECT p.participant_id, p.name 
            FROM participants p
            INNER JOIN event_participants ep ON p.participant_id = ep.participant_id
            WHERE ep.event_id = {event_id} AND p.role_id = 9";

                using (MySqlDataReader reader = DatabaseHelper.Instance.getData(query))
                {
                    if (reader == null || !reader.HasRows)
                    {
                        MessageBox.Show("No participants found for the selected event.");
                        return;
                    }

                    DataTable dt = new DataTable();
                    dt.Load(reader);

                    dt.Columns.Add("DisplayText", typeof(string));
                    foreach (DataRow row in dt.Rows)
                    {
                        row["DisplayText"] = $"{row["participant_id"]} - {row["name"]}";
                    }

                    comboBox2.SelectedIndexChanged -= comboBox2_SelectedIndexChanged;
                    comboBox2.DisplayMember = "DisplayText";
                    comboBox2.ValueMember = "participant_id";
                    comboBox2.DataSource = dt;
                    comboBox2.SelectedIndex = -1;
                    comboBox2.SelectedIndexChanged += comboBox2_SelectedIndexChanged;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading participants: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void LoadTeams(int event_id, int participant_id)
        {
            try
            {
                string query = $@"
            SELECT t.team_id, t.team_name 
            FROM teams t
            INNER JOIN team_participants tp ON t.team_id = tp.team_id
            WHERE t.event_id = {event_id} AND tp.participant_id = {participant_id}";

                using (MySqlDataReader reader = DatabaseHelper.Instance.getData(query))
                {
                    if (reader == null || !reader.HasRows)
                    {
                        MessageBox.Show("No teams found for the selected event and participant.");
                        return;
                    }

                    DataTable dt = new DataTable();
                    dt.Load(reader);

                    comboBox3.DisplayMember = "team_name";
                    comboBox3.ValueMember = "team_id";
                    comboBox3.DataSource = dt;
                    comboBox3.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading teams: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool IsResultAlreadyEntered(int event_id, int team_id, int participant_id, decimal score, int position, string remarks, int result_id = -1)
        {
            try
            {
                string query = $"SELECT COUNT(*) FROM event_results WHERE event_id = {event_id} AND team_id = {team_id} AND participant_id = {participant_id} AND result_id <> {result_id}";

                using (MySqlDataReader reader = DatabaseHelper.Instance.getData(query))
                {
                    if (reader.Read() && Convert.ToInt32(reader[0]) > 0)
                    {
                        return true; 
                    }
                }
                return false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error checking existing result: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private void LoadEventPositions()
        {
            try
            {
                string query = "SELECT lookup_id,value from lookup where category='EventPositions'";
                using (MySqlDataReader reader = DatabaseHelper.Instance.getData(query))
                {
                    if (reader == null || !reader.HasRows)
                    {
                        MessageBox.Show("No position records found.");
                        return;
                    }
                    DataTable dt = new DataTable();
                    dt.Load(reader);

                    comboBox5.DisplayMember = "value";
                    comboBox5.ValueMember = "lookup_id";
                    comboBox5.DataSource = dt;
                    comboBox5.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading positions: " + ex.Message);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (comboBox4.SelectedValue == null)
            {
                MessageBox.Show("Please select an result_id.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            int result_id = Convert.ToInt32(comboBox4.SelectedValue);

            if (comboBox1.SelectedValue == null)
            {
                MessageBox.Show("Please select an event_id.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            int event_id = Convert.ToInt32(comboBox1.SelectedValue);

            if (comboBox2.SelectedValue == null)
            {
                MessageBox.Show("Please select a participant.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            int participant_id = Convert.ToInt32(comboBox2.SelectedValue);

            if (comboBox3.SelectedValue == null)
            {
                MessageBox.Show("Please select a team.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            int team_id = Convert.ToInt32(comboBox3.SelectedValue);

            if (comboBox5.SelectedValue == null)
            {
                MessageBox.Show("Please select a position.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            int position = Convert.ToInt32(comboBox5.SelectedValue);


            decimal score = Convert.ToDecimal(textBox5.Text);
            string remarks = textBox2.Text;

            IsResultAlreadyEntered(event_id, team_id, participant_id, score, position, remarks, result_id);

            Event_Results er = new Event_Results(result_id, event_id, participant_id, team_id, position, score, remarks);
            er.EditEventResult();
            MessageBox.Show("Result edited successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox1.SelectedValue != null)
            {
                int event_id = Convert.ToInt32(comboBox1.SelectedValue);
                LoadParticipants(event_id);
            }
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox2.SelectedValue != null)
            {
                int event_id = Convert.ToInt32(comboBox1.SelectedValue);
                int participant_id = Convert.ToInt32(comboBox2.SelectedValue);
                LoadTeams(event_id, participant_id);
            }
        }

        private void comboBox4_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox4.SelectedValue != null)
            {
                int res_id = Convert.ToInt32(comboBox4.SelectedValue);
                LoadEvents(res_id);
            }
        }
    }
}
