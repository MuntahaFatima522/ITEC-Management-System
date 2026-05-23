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
    public partial class StF3M3 : Form
    {
        public StF3M3()
        {
            InitializeComponent();
            LoadMemberID();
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

        private void button3_Click(object sender, EventArgs e)
        {
            if (comboBox2.SelectedValue == null)
            {
                MessageBox.Show("Please select a member_id.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            int member_id = Convert.ToInt32(comboBox2.SelectedValue);
            Committe_Member.DeleteCommitteeMember(member_id);
            MessageBox.Show("Student registration cancelled successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void label2_Click(object sender, EventArgs e)
        {
            StF3M4 otherMenu = new StF3M4();
            this.Hide();
            otherMenu.ShowDialog();
        }
    }
}
