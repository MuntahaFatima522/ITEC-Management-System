using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using DbMid.BL;
using DbMid.UI;
using MySql.Data.MySqlClient;

namespace DbMid
{
    public partial class SF1M2 : Form
    {
        public SF1M2()
        {
            InitializeComponent();
            LoadSponsors();
            textBox2.Text=LoggedInUser.userName;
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

        private bool IsSponsorAlreadyEntered(string sponsor_name, string contact)
        {
            try
            {
                string query = $"SELECT COUNT(*) FROM sponsors WHERE sponsor_name = '{sponsor_name}' AND contact = '{contact}'";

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
                MessageBox.Show("Error checking existing sponsor: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }
        private void button3_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedValue == null)
            {
                MessageBox.Show("Please select a sponsor ID.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            int sponsor_id = Convert.ToInt32(comboBox1.SelectedValue);

            string sponsor_name = textBox2.Text;
            string contact = textBox3.Text;
            if (!IsValidContact(contact))
            {
                MessageBox.Show("Invalid contact number! Please enter exactly 11 digits starting with 0 or +92.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (IsSponsorAlreadyEntered(sponsor_name, contact))
            {
                MessageBox.Show("This sponsor with the same name and contact has already been entered!", "Duplicate Entry", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            Sponsor s = new Sponsor(sponsor_id, sponsor_name, contact);
            s.EditSponsor();
            MessageBox.Show("Your Sponsorship records have successfully updated!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

        }
        static bool IsValidContact(string contact)
        {
            return Regex.IsMatch(contact, @"^(\+92|0)\d{10}$");
        }
    }
}
