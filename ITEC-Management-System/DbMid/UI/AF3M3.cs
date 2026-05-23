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

namespace DbMid
{
    public partial class AF3M3 : Form
    {
        public AF3M3()
        {
            InitializeComponent();
            LoadITEC_ID();
            LoadStatus();
        }
        private void button2_Click(object sender, EventArgs e)
        {

            AdminForm mainMenu = new AdminForm();
            mainMenu.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you sure you want to exit?", "Exit Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
        private void label6_Click(object sender, EventArgs e)
        {

            AF3M1 otherMenu = new AF3M1();
            this.Hide();
            otherMenu.ShowDialog();
        }

        private void label7_Click(object sender, EventArgs e)
        {

            AF3M2 otherMenu = new AF3M2();
            this.Hide();
            otherMenu.ShowDialog();
        }

        private void label8_Click(object sender, EventArgs e)
        {

            AF3M3 otherMenu = new AF3M3();
            this.Hide();
            otherMenu.ShowDialog();
        }

        private void label9_Click(object sender, EventArgs e)
        {
            AF3M4 otherMenu = new AF3M4();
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
        private void LoadStatus()
        {
            try
            {
                string query = "SELECT lookup_id,value from lookup where category='PaymentStatus'";
                using (MySqlDataReader reader = DatabaseHelper.Instance.getData(query))
                {
                    if (reader == null || !reader.HasRows)
                    {
                        MessageBox.Show("No status records found.");
                        return;
                    }
                    DataTable dt = new DataTable();
                    dt.Load(reader);

                    comboBox2.DisplayMember = "value";
                    comboBox2.ValueMember = "lookup_id";
                    comboBox2.DataSource = dt;
                    comboBox2.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading status_id: " + ex.Message);
            }
        }
        private void LoadRecords(int itec_id, int status_id)
        {
            try
            {
                dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.LightSeaGreen;
                dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                dataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font("Arial", 12, FontStyle.Bold);
                dataGridView1.EnableHeadersVisualStyles = false;
                dataGridView1.AutoGenerateColumns = false;
                dataGridView1.DataSource = null;

                string query = $@"
                SELECT ep.registration_id, ep.event_id, ep.participant_id, p.name AS participant_name, 
                       ro.role_name, ep.payment_status_id, ep.fee_amount
                FROM event_participants ep
                JOIN participants p ON ep.participant_id = p.participant_id
                JOIN roles ro ON p.role_id = ro.role_id
                JOIN itec_events e ON ep.event_id = e.event_id
                WHERE e.itec_id = {itec_id} AND ep.payment_status_id = {status_id}";


                using (MySqlCommand cmd = new MySqlCommand(query, DatabaseHelper.Instance.getConnection()))
                {

                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader == null || !reader.HasRows)
                        {
                            MessageBox.Show("No records found for the selected ITEC ID and status.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            return;
                        }

                        List<Event_Participant> registrationList = new List<Event_Participant>();

                        while (reader.Read())
                        {
                            registrationList.Add(new Event_Participant()
                            {
                                registration_id = reader.GetInt32("registration_id"),
                                event_id = reader.GetInt32("event_id"),
                                participant_id = reader.GetInt32("participant_id"),
                                participant_name = reader["participant_name"].ToString(),
                                role_name = reader["role_name"].ToString(),
                                fee_amount = reader.GetDecimal("fee_amount")
                            });
                        }

                        eventParticipantBindingSource.DataSource = registrationList;
                        dataGridView1.DataSource = eventParticipantBindingSource;
                        dataGridView1.ClearSelection();
                        dataGridView1.SelectionMode = DataGridViewSelectionMode.CellSelect;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading records: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void button3_Click(object sender, EventArgs e)
        {

            if (comboBox1.SelectedValue == null)
            {
                MessageBox.Show("Please select an ITEC ID.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            int itec_id = Convert.ToInt32(comboBox1.SelectedValue);


            if (comboBox2.SelectedValue == null)
            {
                MessageBox.Show("Please select a status ID.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            int status_id = Convert.ToInt32(comboBox2.SelectedValue);
            LoadRecords(itec_id, status_id);
        }
    }
}
