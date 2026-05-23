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
using MySql.Data.MySqlClient;

namespace DbMid.UI
{
    public partial class SF3M1 : Form
    {
        public SF3M1()
        {
            InitializeComponent();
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

            SF3M1 otherMenu = new SF3M1();
            this.Hide();
            otherMenu.ShowDialog();
        }

        private void label7_Click(object sender, EventArgs e)
        {

            SF3M2 otherMenu = new SF3M2();
            this.Hide();
            otherMenu.ShowDialog();
        }

        private void label8_Click(object sender, EventArgs e)
        {

            SF3M3 otherMenu = new SF3M3();
            this.Hide();
            otherMenu.ShowDialog();
        }

        private void label9_Click(object sender, EventArgs e)
        {
            SF3M4 otherMenu = new SF3M4();
            this.Hide();
            otherMenu.ShowDialog();
        }
        private bool IsVendorIDExists(int vendor_id)
        {
            try
            {
                string query = $"SELECT COUNT(*) FROM vendors WHERE vendor_id = {vendor_id}";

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
                MessageBox.Show("Error checking vendor ID: " + ex.Message);
            }
            return false;
        }
        private bool IsVendorAlreadyEntered(string vendor_name, string contact, string service_type)
        {
            try
            {
                string query = $"SELECT COUNT(*) FROM vendors WHERE vendor_name = '{vendor_name}' AND contact = '{contact}' AND service_type = '{service_type}'";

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
                MessageBox.Show("Error checking existing vendor: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(textBox1.Text, out int vendor_id))
            {
                MessageBox.Show("Invalid Vendor ID! Please enter a valid number.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBox1.Focus();
                return;
            }
            if (IsVendorIDExists(vendor_id))
            {
                MessageBox.Show("Vendor ID already exists! Please enter a unique ID.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox1.Focus();
                return;
            }

            string vendor_name = textBox2.Text;
            string contact = textBox3.Text;
            if (!IsValidContact(contact))
            {
                MessageBox.Show("Invalid contact number! Please enter exactly 11 digits starting with 0 or +92.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            string service_type=textBox4.Text;
            if (IsVendorAlreadyEntered(vendor_name, contact, service_type))
            {
                MessageBox.Show("This vendor with the same name, contact, and service type has already been entered!", "Duplicate Entry", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            Vendor v = new Vendor(vendor_id,vendor_name,contact,service_type);
            v.AddVendor();
            MessageBox.Show("Vendor added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

        }

        static bool IsValidContact(string contact)
        {
            return Regex.IsMatch(contact, @"^(\+92|0)\d{10}$");
        }
    }
}
