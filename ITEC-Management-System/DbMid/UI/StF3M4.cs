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

namespace DbMid.UI
{
    public partial class StF3M4 : Form
    {
        public StF3M4()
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

            StudentForm otherMenu = new StudentForm();
            this.Hide();
            otherMenu.ShowDialog();
        }
        private void label5_Click(object sender, EventArgs e)
        {
            StF3M1 otherMenu = new StF3M1();
            this.Hide();
            otherMenu.ShowDialog();
        }

        private void label6_Click(object sender, EventArgs e)
        {
            StF3M2 otherMenu = new StF3M2();
            this.Hide();
            otherMenu.ShowDialog();
        }

        private void label7_Click(object sender, EventArgs e)
        {
            StF3M3 otherMenu = new StF3M3();
            this.Hide();
            otherMenu.ShowDialog();
        }

        private void label2_Click(object sender, EventArgs e)
        {
            StF3M4 otherMenu = new StF3M4();
            this.Hide();
            otherMenu.ShowDialog();
        }

        private void LoadCommittees()
        {
            try
            {
                string query = $@"SELECT c.committee_id,c.committee_name FROM committees c
                                INNER JOIN committee_members cm ON c.committee_id=cm.committee_id
                                WHERE cm.name='{LoggedInUser.userName}'";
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

                    comboBox2.Items.Clear();
                    comboBox2.DisplayMember = "DisplayText";
                    comboBox2.ValueMember = "committee_id";
                    comboBox2.DataSource = dt;
                    comboBox2.SelectedIndex = -1;
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading committees IDs: " + ex.Message);
            }
        }
        private void LoadRecords(int committee_id)
        {
            dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.LightSeaGreen;
            dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font("Arial", 12, FontStyle.Bold);
            dataGridView1.EnableHeadersVisualStyles = false;
            dataGridView1.AutoGenerateColumns = false;
            dataGridView1.DataSource = null;


            string query = $@"SELECT d.duty_id, d.committee_id, d.assigned_to, d.task_description, d.deadline ,d.status_id
                 FROM duties d 
                 WHERE committee_id={committee_id} AND d.status_id=19 AND d.assigned_to='{LoggedInUser.userName}'";


            using (MySqlDataReader reader = DatabaseHelper.Instance.getData(query))
            {
                if (reader == null || !reader.HasRows)
                {
                    MessageBox.Show("No pending duties found for the selected committee member.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                        status_id = Convert.ToInt32(reader["status_id"]),
                    });
                }


                dutyBindingSource.DataSource = dutyList;
                dataGridView1.DataSource = dutyBindingSource;
                dataGridView1.ClearSelection();
                dataGridView1.SelectionMode = DataGridViewSelectionMode.CellSelect;
            }
        }
        private void button3_Click(object sender, EventArgs e)
        {
            if (comboBox2.SelectedValue == null)
            {
                MessageBox.Show("Please select a committee.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            int committee_id = Convert.ToInt32(comboBox2.SelectedValue);
            LoadRecords(committee_id);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            StF3M5 otherMenu = new StF3M5();
            this.Hide();
            otherMenu.ShowDialog();
        }
    }
}
