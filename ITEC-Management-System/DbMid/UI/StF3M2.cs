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
    public partial class StF3M2 : Form
    {
        public StF3M2()
        {
            InitializeComponent();
            LoadMemberID();
            LoadCommittees();
            LoadRoles();
            textBox3.Text = LoggedInUser.userName;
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

        private void LoadRoles()
        {
            try
            {
                string query = "SELECT role_id, role_name FROM roles where role_id=17 Or role_id=18";
                using (MySqlDataReader reader = DatabaseHelper.Instance.getData(query))
                {
                    if (reader == null || !reader.HasRows)
                    {
                        MessageBox.Show("No role records found.");
                        return;
                    }
                    DataTable dt = new DataTable();
                    dt.Load(reader);
                    comboBoxRoles.Items.Clear();
                    comboBoxRoles.DisplayMember = "role_name";
                    comboBoxRoles.ValueMember = "role_id";
                    comboBoxRoles.DataSource = dt;
                    comboBoxRoles.SelectedIndex = -1;
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading roles: " + ex.Message);
            }
        }

        private void LoadMemberID()
        {
            try
            {
                string query = $@"SELECT cm.member_id As member_id,c.committee_name As committee_name
                                FROM committee_members cm 
                                INNER JOIN committees c ON c.committee_id=cm.committee_id 
                                where (cm.role_id=17 or cm.role_id=18) AND cm.name='{LoggedInUser.userName}'";
                using (MySqlDataReader reader = DatabaseHelper.Instance.getData(query))
                {
                    if (reader == null || !reader.HasRows)
                    {
                        MessageBox.Show("No member records found.");
                        return;
                    }
                    DataTable dt = new DataTable();
                    dt.Load(reader);
                    dt.Columns.Add("DisplayText", typeof(string));

                    foreach (DataRow row in dt.Rows)
                    {
                        row["DisplayText"] = $"{row["member_id"]} - {row["committee_name"]}";
                    }

                    comboBox2.Items.Clear();
                    comboBox2.DisplayMember = "DisplayText";
                    comboBox2.ValueMember = "member_id";
                    comboBox2.DataSource = dt;
                    comboBox2.SelectedIndex = -1;
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading member IDs: " + ex.Message);
            }
        }

        private bool IsCommitteeMemberAlreadyRegistered(int committee_id, string name, int role_id)
        {
            try
            {
                string query = $@"
            SELECT COUNT(*) FROM committee_members 
            WHERE committee_id = {committee_id} 
            AND name = '{name}' 
            AND role_id = {role_id}";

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
                MessageBox.Show("Error checking existing committee member record: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }
        private void button3_Click(object sender, EventArgs e)
        {
            if (comboBox2.SelectedValue == null)
            {
                MessageBox.Show("Please select a member_id.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            int member_id = Convert.ToInt32(comboBox2.SelectedValue);


            if (comboBox1.SelectedValue == null)
            {
                MessageBox.Show("Please select a committee_id.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            int committee_id = Convert.ToInt32(comboBox1.SelectedValue);


            string name = textBox3.Text;


            if (comboBoxRoles.SelectedValue == null)
            {
                MessageBox.Show("Please select a role_id.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            int role_id = Convert.ToInt32(comboBoxRoles.SelectedValue);
            if (IsCommitteeMemberAlreadyRegistered(committee_id, name, role_id))
            {
                MessageBox.Show("This student is already registered in the selected committee with the same details!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            Committe_Member cm = new Committe_Member(member_id, committee_id, name, role_id);
            cm.EditCommitteeMember();
            MessageBox.Show("Student committee registration edited successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

        }

        private void label9_Click(object sender, EventArgs e)
        {
            StF3M4 otherMenu = new StF3M4();
            this.Hide();
            otherMenu.ShowDialog();
        }
    }
}
