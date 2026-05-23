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
    public partial class SF2M4 : Form
    {
        public SF2M4()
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
        private void LoadRecords(int sponsor_id)
        {
            try
            {
                dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.LightSeaGreen;
                dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                dataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font("Arial", 12, FontStyle.Bold);
                dataGridView1.EnableHeadersVisualStyles = false;
                dataGridView1.AutoGenerateColumns = false;
                dataGridView1.DataSource = null;

                string query = $"SELECT transaction_id, itec_id, event_id,type_id, amount, to_entity_type, to_entity_id, description, date_recorded FROM finances WHERE from_entity_id = {sponsor_id}";

                using (MySqlDataReader reader = DatabaseHelper.Instance.getData(query))
                {
                    if (reader == null || !reader.HasRows)
                    {
                        MessageBox.Show("No transactions found for the selected sponsor.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }

                    List<Finance> financeList = new List<Finance>();

                    while (reader.Read())
                    {
                        financeList.Add(new Finance()
                        {
                            transaction_id = Convert.ToInt32(reader["transaction_id"]),
                            itec_id = Convert.ToInt32(reader["itec_id"]),
                            event_id = Convert.ToInt32(reader["event_id"]),
                            type_id = Convert.ToInt32(reader["type_id"]),
                            amount = Convert.ToDecimal(reader["amount"]),
                            to_entity_type = reader["to_entity_type"].ToString(),
                            to_entity_id= Convert.ToInt32(reader["to_entity_id"]),
                            description = reader["description"].ToString(),
                            date_recorded = Convert.ToDateTime(reader["date_recorded"]).ToString("yyyy-MM-dd")
                        });
                    }

                    financeBindingSource.DataSource = financeList;
                    dataGridView1.DataSource = financeBindingSource;
                    dataGridView1.ClearSelection();
                    dataGridView1.SelectionMode = DataGridViewSelectionMode.CellSelect;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading transactions: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedValue == null)
            {
                MessageBox.Show("Please select a sponsor.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            int sponsor_id = Convert.ToInt32(comboBox1.SelectedValue);
            LoadRecords(sponsor_id);
        }
    }
}
