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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using DbMid.BL;

namespace DbMid.UI
{
    public partial class StF2M2 : Form
    {
        public StF2M2()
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
        private void label4_Click(object sender, EventArgs e)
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
                INNER JOIN event_participants ep ON t.event_id = ep.event_id
                WHERE ep.participant_id = {participant_id}";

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

        private bool IsTeamParticipantAlreadyRegistered(int team_id, int participant_id)
        {
            try
            {
                string query = $@"
            SELECT COUNT(*) FROM team_participants 
            WHERE team_id = {team_id} 
            AND participant_id = {participant_id}";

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
                MessageBox.Show("Error checking existing team participant record: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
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
            if (IsTeamParticipantAlreadyRegistered(team_id, participant_id))
            {
                MessageBox.Show("This participant is already added to the selected team!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            Team_Participant tp =new Team_Participant(team_id,participant_id);
            tp.AddTeamParticipant();
            MessageBox.Show("Student added in team successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox1.SelectedValue != null && int.TryParse(comboBox1.SelectedValue.ToString(), out int participant_id))
            {
                LoadTeamsForParticipant(participant_id);
            }
        }
    }
}
