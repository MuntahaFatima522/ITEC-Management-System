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
    public partial class AF4M4 : Form
    {
        public AF4M4()
        {
            InitializeComponent();
            LoadCommittees();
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

            AF4M1 otherMenu = new AF4M1();
            this.Hide();
            otherMenu.ShowDialog();
        }

        private void label7_Click(object sender, EventArgs e)
        {

            AF4M2 otherMenu = new AF4M2();
            this.Hide();
            otherMenu.ShowDialog();
        }

        private void label8_Click(object sender, EventArgs e)
        {

            AF4M3 otherMenu = new AF4M3();
            this.Hide();
            otherMenu.ShowDialog();
        }

        private void label9_Click(object sender, EventArgs e)
        {
            AF4M4 otherMenu = new AF4M4();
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

                string query = $"SELECT cm.member_id,cm.committee_id,cm.name,cm.role_id,r.role_name FROM committee_members cm INNER JOIN roles r ON cm.role_id = r.role_id WHERE cm.committee_id = {committee_id}";


                using (MySqlDataReader reader = DatabaseHelper.Instance.getData(query))
                {
                    if (reader == null || !reader.HasRows)
                    {
                        MessageBox.Show("No members found for the selected committee_id.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }

                    List<Committe_Member> memberList = new List<Committe_Member>();

                    while (reader.Read())
                    {
                        memberList.Add(new Committe_Member()
                        {
                            member_id = Convert.ToInt32(reader["member_id"]),
                            committee_id = Convert.ToInt32(reader["committee_id"]),
                            name = reader["name"].ToString(),
                            role_id = Convert.ToInt32(reader["role_id"]),
                            role_name = reader["role_name"].ToString(),
                        });
                    }

                    committeMemberBindingSource.DataSource = memberList;
                    dataGridView1.DataSource = committeMemberBindingSource;
                    dataGridView1.ClearSelection();
                    dataGridView1.SelectionMode = DataGridViewSelectionMode.CellSelect;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading participants: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
