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

namespace DbMid.UI
{
    public partial class StF2M1 : Form
    {
        public StF2M1()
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
        private bool IsTeamIDExists(int team_id)
        {
            try
            {
                string query = $"SELECT COUNT(*) FROM teams WHERE team_id = {team_id}";

                using (MySqlDataReader reader = DatabaseHelper.Instance.getData(query))
                {
                    if (reader.Read() && Convert.ToInt32(reader[0]) > 0)
                    {
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error checking team ID: " + ex.Message);
            }
            return false;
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
                MessageBox.Show("Error loading roles: " + ex.Message);
            }
        }
        private bool IsTeamAlreadyRegistered(int event_id, string team_name)
        {
            try
            {
                string query = $@"
            SELECT COUNT(*) FROM teams 
            WHERE event_id = {event_id} 
            AND team_name = '{team_name}'";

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
                MessageBox.Show("Error checking existing team record: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(textBox1.Text, out int team_id))
            {
                MessageBox.Show("Invalid Team_ID! Please enter a valid number.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBox1.Focus();
                return;
            }
            if (IsTeamIDExists(team_id))
            {
                MessageBox.Show("Team ID already exists! Please enter a unique ID.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox1.Focus();
                return;
            }
            if (comboBox1.SelectedValue == null)
            {
                MessageBox.Show("Please select an event_id.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            int event_id = Convert.ToInt32(comboBox1.SelectedValue);

            string team_name = textBox3.Text;
            if (IsTeamAlreadyRegistered(event_id, team_name))
            {
                MessageBox.Show("This team is already registered in the same event!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            Team t =new Team(team_id,event_id,team_name);
            t.AddTeam();
            MessageBox.Show("Team added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

        }
    }
}
