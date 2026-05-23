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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace DbMid.UI
{
    public partial class SF2M3 : Form
    {
        public SF2M3()
        {
            InitializeComponent();
            LoadTransactionIDs();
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

            SF2M1 otherMenu = new SF2M1();
            this.Hide();
            otherMenu.ShowDialog();
        }

        private void label7_Click(object sender, EventArgs e)
        {

            SF2M2 otherMenu = new SF2M2();
            this.Hide();
            otherMenu.ShowDialog();
        }

        private void label8_Click(object sender, EventArgs e)
        {

            SF2M3 otherMenu = new SF2M3();
            this.Hide();
            otherMenu.ShowDialog();
        }

        private void label9_Click(object sender, EventArgs e)
        {
            SF2M4 otherMenu = new SF2M4();
            this.Hide();
            otherMenu.ShowDialog();
        }
        private void LoadTransactionIDs()
        {
            try
            {
                string query = $"SELECT transaction_id FROM finances where from_entity_type='Sponsor' AND from_entity_id IN (SELECT sponsor_id FROM sponsors where sponsor_name='{LoggedInUser.userName}')"; 

                using (MySqlDataReader reader = DatabaseHelper.Instance.getData(query))
                {
                    if (reader == null || !reader.HasRows)
                    {
                        MessageBox.Show("No transaction records found.");
                        return;
                    }

                    DataTable dt = new DataTable();
                    dt.Load(reader);

                    comboBoxTransaction.DataSource = null; 
                    comboBoxTransaction.DisplayMember = "transaction_id";
                    comboBoxTransaction.ValueMember = "transaction_id";
                    comboBoxTransaction.DataSource = dt;
                    comboBoxTransaction.SelectedIndex = -1; 
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading transaction IDs: " + ex.Message);
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (comboBoxTransaction.SelectedValue == null)
            {
                MessageBox.Show("Please select an transaction_id.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            int transaction_id = Convert.ToInt32(comboBoxTransaction.SelectedValue);
            Finance.DeleteFinance(transaction_id);
            MessageBox.Show("Event unsponsored successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

        }
    }
}
