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
    public partial class AF6M1 : Form
    {
        public AF6M1()
        {
            InitializeComponent();
            LoadITEC_ID();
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

            AF6M1 otherMenu = new AF6M1();
            this.Hide();
            otherMenu.ShowDialog();
        }

        private void label7_Click(object sender, EventArgs e)
        {

            AF6M2 otherMenu = new AF6M2();
            this.Hide();
            otherMenu.ShowDialog();
        }

        private void label8_Click(object sender, EventArgs e)
        {

            AF6M3 otherMenu = new AF6M3();
            this.Hide();
            otherMenu.ShowDialog();
        }

        private void label9_Click(object sender, EventArgs e)
        {
            AF6M4 otherMenu = new AF6M4();
            this.Hide();
            otherMenu.ShowDialog();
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
        private void LoadRecords(int itec_id)
        {
            try
            {
                dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.LightSeaGreen;
                dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                dataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font("Arial", 12, FontStyle.Bold);
                dataGridView1.EnableHeadersVisualStyles = false;
                dataGridView1.AutoGenerateColumns = false;
                dataGridView1.DataSource = null;

                string query = $"SELECT * FROM finances WHERE itec_id = {itec_id} AND from_entity_type='Sponsor'";

                using (MySqlDataReader reader = DatabaseHelper.Instance.getData(query))
                {
                    if (reader == null || !reader.HasRows)
                    {
                        MessageBox.Show("No transactions found for the selected itec.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                            from_entity_type = reader["from_entity_type"].ToString(),
                            from_entity_id = Convert.ToInt32(reader["from_entity_id"]),
                            to_entity_type = reader["to_entity_type"].ToString(),
                            to_entity_id = Convert.ToInt32(reader["to_entity_id"]),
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
                MessageBox.Show("Please select an itec.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            int itec_id = Convert.ToInt32(comboBox1.SelectedValue);
            LoadRecords(itec_id);
        }
        private void ShowTotalFund(int itec_id)
        {
            try
            {
                string query = $"SELECT SUM(amount) AS total_fund FROM finances WHERE from_entity_type = 'Sponsor' AND itec_id='{itec_id}'";

                using (MySqlDataReader reader = DatabaseHelper.Instance.getData(query))
                {
                    if (reader != null && reader.Read())
                    {
                        decimal total_fund = reader.IsDBNull(0) ? 0 : reader.GetDecimal(0);
                        MessageBox.Show("Total Funds From Sponsors: " + total_fund.ToString(), "Total Funds", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("Total Funds From Sponsors: 0.00", "Total Funds", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading total fund: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void button4_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedValue == null)
            {
                MessageBox.Show("Please select an itec.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            int itec_id = Convert.ToInt32(comboBox1.SelectedValue);
            ShowTotalFund(itec_id);
        }

        private void button5_Click(object sender, EventArgs e)
        {
            AF6M5 otherMenu = new AF6M5();
            this.Hide();
            otherMenu.ShowDialog();
        }
    }
}
