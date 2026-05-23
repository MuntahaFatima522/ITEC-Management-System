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
    public partial class AF1M1 : Form
    {
        public AF1M1()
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
            AdminForm mainMenu = new AdminForm();
            mainMenu.Show();
            this.Hide();
        }
        private void label6_Click(object sender, EventArgs e)
        {
            AF1M1 otherMenu = new AF1M1();
            this.Hide();
            otherMenu.ShowDialog();
        }

        private void label7_Click(object sender, EventArgs e)
        {
            AF1M2 otherMenu = new AF1M2();
            this.Hide();
            otherMenu.ShowDialog();
        }

        private void label8_Click(object sender, EventArgs e)
        {
            AF1M3 otherMenu = new AF1M3();
            this.Hide();
            otherMenu.ShowDialog();
        }

        private void label9_Click(object sender, EventArgs e)
        {
            AF1M4 otherMenu = new AF1M4();
            this.Hide();
            otherMenu.ShowDialog();
        }
        private bool IsEditionAlreadyRegistered(int year, string theme, string description)
        {
            try
            {
                string query = $@"
            SELECT COUNT(*) FROM itec_editions 
            WHERE year = {year} 
            AND theme = '{theme}' 
            AND description = '{description}'";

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
                MessageBox.Show("Error checking existing edition record: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }


        private bool IsITECIDExists(int itec_id)
        {
            try
            {
                string query = $"SELECT COUNT(*) FROM itec_editions WHERE itec_id = {itec_id}";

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
                MessageBox.Show("Error checking ITEC ID: " + ex.Message);
            }
            return false;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(textBox1.Text, out int itec_id))
            {
                MessageBox.Show("Invalid ITEC ID! Please enter a valid number.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBox1.Focus();
                return;
            }
            if (IsITECIDExists(itec_id))
            {
                MessageBox.Show("ITEC ID already exists! Please enter a unique ID.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox1.Focus();
                return;
            }


            if (!int.TryParse(textBox2.Text, out int year))
            {
                MessageBox.Show("Invalid Year! Please enter a valid number.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBox2.Focus();
                return;
            }
           
            string theme=textBox3.Text;
            string description=Convert.ToString(textBox6.Text);
            if (IsEditionAlreadyRegistered(year, theme, description))
            {
                MessageBox.Show("This ITEC edition is already registered with the same details!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Edition ed =new Edition(itec_id, year, theme, description);
            ed.AddEdition();
            MessageBox.Show("ITEC edition added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
