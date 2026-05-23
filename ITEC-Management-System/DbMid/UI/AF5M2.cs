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

namespace DbMid
{
    public partial class AF5M2 : Form
    {
        public AF5M2()
        {
            InitializeComponent();
            LoadCommittees();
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

            AF5M1 otherMenu = new AF5M1();
            this.Hide();
            otherMenu.ShowDialog();
        }

        private void label7_Click(object sender, EventArgs e)
        {

            AF5M2 otherMenu = new AF5M2();
            this.Hide();
            otherMenu.ShowDialog();
        }

        private void label8_Click(object sender, EventArgs e)
        {

            AF5M3 otherMenu = new AF5M3();
            this.Hide();
            otherMenu.ShowDialog();
        }

        private void label9_Click(object sender, EventArgs e)
        {
            AF5M4 otherMenu = new AF5M4();
            this.Hide();
            otherMenu.ShowDialog();
        }
        private void LoadCommittees()
        {
            try
            {
                string query = "SELECT committee_id,committee_name from committees";
                using (MySqlDataReader reader = DatabaseHelper.Instance.getData(query))
                {
                    if (reader == null || !reader.HasRows)
                    {
                        MessageBox.Show("No committee records found.");
                        return;
                    }
                    DataTable dt = new DataTable();
                    dt.Load(reader);

                    dt.Columns.Add("DisplayText", typeof(string));

                    foreach (DataRow row in dt.Rows)
                    {
                        row["DisplayText"] = $"{row["committee_id"]} - {row["committee_name"]}";
                    }

                    comboBox1.DisplayMember = "DisplayText";
                    comboBox1.ValueMember = "committee_id";
                    comboBox1.DataSource = dt;
                    comboBox1.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading committee_id: " + ex.Message);
            }
        }
        private void LoadRecords(int committee_id)
        {
            try
            {
                dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.LightSeaGreen;
                dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                dataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font("Arial", 12, FontStyle.Bold);
                dataGridView1.EnableHeadersVisualStyles = false;
                dataGridView1.AutoGenerateColumns = false;
                dataGridView1.DataSource = null;

                string query = $"SELECT * FROM duties WHERE committee_id = {committee_id}";

                using (MySqlDataReader reader = DatabaseHelper.Instance.getData(query))
                {
                    if (reader == null || !reader.HasRows)
                    {
                        MessageBox.Show("No duties found for the selected committee.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }

                    List<Duty> dutyList = new List<Duty>();

                    while (reader.Read())
                    {
                        dutyList.Add(new Duty()
                        {
                            duty_id = Convert.ToInt32(reader["duty_id"]),
                            committee_id = Convert.ToInt32(reader["committee_id"]),
                            assignedTo = reader["assigned_to"].ToString(),
                            taskDescription = reader["task_description"].ToString(),
                            deadline = Convert.ToDateTime(reader["deadline"]).ToString("yyyy-MM-dd"),
                            status_id = Convert.ToInt32(reader["status_id"])
                        });
                    }

                    dutyBindingSource.DataSource = dutyList;
                    dataGridView1.DataSource = dutyBindingSource;
                    dataGridView1.ClearSelection();
                    dataGridView1.SelectionMode = DataGridViewSelectionMode.CellSelect;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading duties: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedValue == null)
            {
                MessageBox.Show("Please select a committee ID.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            int committee_id = Convert.ToInt32(comboBox1.SelectedValue);
            LoadRecords(committee_id);
        }
    }
}
