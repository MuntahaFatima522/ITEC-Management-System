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
    public partial class SF2M2 : Form
    {
        public SF2M2()
        {
            InitializeComponent();
            LoadTransactionIDs();

            comboBox1.SelectedIndexChanged -= comboBox1_SelectedIndexChanged;
            comboBox5.SelectedIndexChanged -= comboBox5_SelectedIndexChanged;

            comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            comboBox5.SelectedIndexChanged += comboBox5_SelectedIndexChanged;

            LoadITEC_ID();
            LoadTypeIDs();
            LoadFromEntityType();
            LoadFromEntityID();
            LoadToEntityType();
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
        private void LoadITEC_ID()
        {
            try
            {
                string query = "SELECT itec_id, year FROM itec_editions";
                using (MySqlDataReader reader = DatabaseHelper.Instance.getData(query))
                {
                    if (reader == null || !reader.HasRows)
                    {
                        MessageBox.Show("No edition records found.");
                        return;
                    }
                    DataTable dt = new DataTable();
                    dt.Load(reader);

                    dt.Columns.Add("DisplayText", typeof(string));

                    foreach (DataRow row in dt.Rows)
                    {
                        row["DisplayText"] = $"{row["itec_id"]} - {row["year"]}";
                    }

                    comboBox1.DisplayMember = "DisplayText";
                    comboBox1.ValueMember = "itec_id";
                    comboBox1.DataSource = dt;
                    comboBox1.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading itec_id: " + ex.Message);
            }
        }
        private void LoadEventIDs(int selectedITECID)
        {
            try
            {
                string query = $"SELECT event_id, event_name FROM itec_events WHERE itec_id = {selectedITECID}";
                using (MySqlDataReader reader = DatabaseHelper.Instance.getData(query))
                {
                    if (reader == null || !reader.HasRows)
                    {
                        comboBoxEvent.DataSource = null;
                        comboBoxEvent.Items.Clear();
                        MessageBox.Show("No event records found.");
                        return;
                    }
                    DataTable dt = new DataTable();
                    dt.Load(reader);

                    dt.Columns.Add("DisplayText", typeof(string));

                    foreach (DataRow row in dt.Rows)
                    {
                        row["DisplayText"] = $"{row["event_id"]} - {row["event_name"]}";
                    }

                    comboBoxEvent.DisplayMember = "DisplayText";
                    comboBoxEvent.ValueMember = "event_id";
                    comboBoxEvent.DataSource = dt;
                    comboBoxEvent.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading Event IDs: " + ex.Message);
            }
        }
    
        private void LoadTypeIDs()
        {
            try
            {
                string query = "SELECT lookup_id,value FROM lookup where category='FinanceTypes' and lookup_id=22";
                using (MySqlDataReader reader = DatabaseHelper.Instance.getData(query))
                {
                    if (reader == null || !reader.HasRows)
                    {
                        MessageBox.Show("No type records found.");
                        return;
                    }
                    DataTable dt = new DataTable();
                    dt.Load(reader);
                    comboBox3.Items.Clear();
                    comboBox3.DisplayMember = "value";
                    comboBox3.ValueMember = "lookup_id";
                    comboBox3.DataSource = dt;
                    comboBox3.SelectedIndex = -1;
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading type IDs: " + ex.Message);
            }
        }

        private void LoadFromEntityType()
        {
            try
            {
                string query = "SELECT value FROM lookup WHERE category = 'EntityTypes' AND value = 'Sponsor'";
                using (MySqlDataReader reader = DatabaseHelper.Instance.getData(query))
                {

                    DataTable dt = new DataTable();
                    dt.Load(reader);

                    comboBox2.Items.Clear();
                    comboBox2.DisplayMember = "value";
                    comboBox2.ValueMember = "value";
                    comboBox2.DataSource = dt;
                    comboBox2.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading from entity type: " + ex.Message);
            }
        }


        private void LoadToEntityType()
        {
            try
            {
                string query = "SELECT lookup_id, value FROM lookup WHERE category = 'EntityTypes' AND value='User'";
                using (MySqlDataReader reader = DatabaseHelper.Instance.getData(query))
                {
                    DataTable dt = new DataTable();
                    dt.Load(reader);

                    comboBox5.Items.Clear();
                    comboBox5.DisplayMember = "value";
                    comboBox5.ValueMember = "value";
                    comboBox5.DataSource = dt;
                    comboBox5.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading to entity type: " + ex.Message);
            }
        }

        private void LoadFromEntityID()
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

                    comboBox4.DisplayMember = "DisplayText";
                    comboBox4.ValueMember = "sponsor_id";
                    comboBox4.DataSource = dt;

                    comboBox4.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading Sponsor IDs: " + ex.Message);
            }
        }

        private void LoadToEntityID(string entityType, int selectedITECID)
        {
            try
            {
                string query = "";

                if (entityType == "User")
                {
                    query = "SELECT user_id, username FROM users WHERE role_id = 1";
                }
                else
                {
                    MessageBox.Show("No valid entity type selected.");
                    return;
                }

                using (MySqlDataReader reader = DatabaseHelper.Instance.getData(query))
                {
                    if (reader == null || !reader.HasRows)
                    {
                        MessageBox.Show("No records found for the selected entity.");
                        return;
                    }

                    DataTable dt = new DataTable();
                    dt.Load(reader);

                    dt.Columns.Add("DisplayText", typeof(string));
                    foreach (DataRow row in dt.Rows)
                    {
                        row["DisplayText"] = $"{row[0]} - {row[1]}";
                    }

                    comboBox6.DataSource = null;
                    comboBox6.DisplayMember = "DisplayText";
                    comboBox6.ValueMember = dt.Columns[0].ColumnName;
                    comboBox6.DataSource = dt;
                    comboBox6.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading Entity IDs: " + ex.Message);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (comboBoxTransaction.SelectedValue == null)
            {
                MessageBox.Show("Please select an transaction_id.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            int transaction_id = Convert.ToInt32(comboBoxTransaction.SelectedValue);


            if (comboBox1.SelectedValue == null)
            {
                MessageBox.Show("Please select an itec_id.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            int itec_id = Convert.ToInt32(comboBox1.SelectedValue);


            if (comboBoxEvent.SelectedValue == null)
            {
                MessageBox.Show("Please select an event_id.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            int event_id = Convert.ToInt32(comboBoxEvent.SelectedValue);


            if (comboBox3.SelectedValue == null)
            {
                MessageBox.Show("Please select a type_id.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            int type_id = Convert.ToInt32(comboBox3.SelectedValue);


            if (!decimal.TryParse(textBox6.Text, out decimal amount) || amount <= 0)
            {
                MessageBox.Show("Invalid Amount! Please enter a valid number.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBox6.Focus();
                return;
            }

            if (comboBox2.SelectedValue == null)
            {
                MessageBox.Show("Please select a from_entity_type.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string from_entity_type = comboBox2.SelectedValue.ToString();

            if (comboBox4.SelectedValue == null)
            {
                MessageBox.Show("Please select a from_entity_id.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            int from_entity_id = Convert.ToInt32(comboBox4.SelectedValue);

            if (comboBox5.SelectedValue == null)
            {
                MessageBox.Show("Please select a to_entity_type.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            string to_entity_type = comboBox5.SelectedValue.ToString();

            if (comboBox6.SelectedValue == null)
            {
                MessageBox.Show("Please select a to_entity_id.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            int to_entity_id = Convert.ToInt32(comboBox6.SelectedValue);


            string description = textBox9.Text;
            if (!DateTime.TryParse(textBox12.Text, out DateTime timestamp))
            {
                MessageBox.Show("Invalid date format! Please enter a valid date(yyyy-mm-dd).", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            string date_recorded = timestamp.ToString("yyyy-MM-dd");
            Finance f = new Finance(transaction_id, itec_id, event_id, type_id, amount, from_entity_type, from_entity_id, to_entity_type, to_entity_id, description, date_recorded);
            f.EditFinance();
            MessageBox.Show("Sponsorship edited successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox1.SelectedValue != null && int.TryParse(comboBox1.SelectedValue.ToString(), out int itec_id))
            {
                LoadEventIDs(itec_id);
            }
        }

        private void comboBox5_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox5.SelectedValue == null || comboBox1.SelectedValue == null)
                return;

            string to_entity_type = comboBox5.SelectedValue.ToString();

            if (int.TryParse(comboBox1.SelectedValue.ToString(), out int itec_id))
            {
                MessageBox.Show($"to_entity_type: {to_entity_type}, itec_id: {itec_id}");
                LoadToEntityID(to_entity_type, itec_id);
            }
        }
    }
}
