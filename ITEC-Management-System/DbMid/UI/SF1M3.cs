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
using DbMid.UI;
using MySql.Data.MySqlClient;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace DbMid
{
    public partial class SF1M3 : Form
    {
        public SF1M3()
        {
            InitializeComponent();
            LoadSponsors();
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

            SponsorForm otherMenu = new SponsorForm();
            this.Hide();
            otherMenu.ShowDialog();
        }

        private void label6_Click(object sender, EventArgs e)
        {

            SF1M1 otherMenu = new SF1M1();
            this.Hide();
            otherMenu.ShowDialog();
        }

        private void label7_Click(object sender, EventArgs e)
        {

            SF1M2 otherMenu = new SF1M2();
            this.Hide();
            otherMenu.ShowDialog();
        }

        private void label8_Click(object sender, EventArgs e)
        {

            SF1M3 otherMenu = new SF1M3();
            this.Hide();
            otherMenu.ShowDialog();
        }

        
        private void LoadSponsors()
        {
            try
            {
                string query = $"SELECT sponsor_id, sponsor_name FROM sponsors where sponsor_name='{LoggedInUser.userName}'";

                using (MySqlDataReader reader = DatabaseHelper.Instance.getData(query))
                {
                    if (reader == null || !reader.HasRows)
                    {
                        MessageBox.Show("No sponsor records found.");
                        return;
                    }
                    DataTable dt = new DataTable();
                    dt.Load(reader);

                    dt.Columns.Add("DisplayText", typeof(string));
                    foreach (DataRow row in dt.Rows)
                    {
                        row["DisplayText"] = $"{row["sponsor_id"]} - {row["sponsor_name"]}";
                    }

                    comboBox1.DisplayMember = "DisplayText";
                    comboBox1.ValueMember = "sponsor_id";
                    comboBox1.DataSource = dt;
                    comboBox1.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading Sponsor IDs: " + ex.Message);
            }
        }
        private void button4_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedValue == null)
            {
                MessageBox.Show("Please select a sponsor.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            int sponsor_id = Convert.ToInt32(comboBox1.SelectedValue);
            Sponsor.DeleteSponsor(sponsor_id);
            MessageBox.Show("You have Successfully unregistered from sponsorship!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
