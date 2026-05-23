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

namespace DbMid.Reports
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            this.WindowState = FormWindowState.Maximized;
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            string query = @"SELECT 
                            e.event_name AS EventName, 
                            ec.category_name AS CategoryName, 
                            l.value AS ParticipantRole, 
                            p.name AS ParticipantName, 
                            p.email AS Email, 
                            p.contact AS Contact, 
                            p.institute AS Institute, 
                            ep.fee_amount AS FeeAmount
                         FROM event_participants ep
                         INNER JOIN participants p ON ep.participant_id = p.participant_id
                         INNER JOIN itec_events e ON ep.event_id = e.event_id
                         INNER JOIN event_categories ec ON e.event_category_id = ec.event_category_id
                         INNER JOIN lookup l ON p.role_id = l.lookup_id";

            var reader = DatabaseHelper.Instance?.getData(query);
            if (reader == null)
            {
                MessageBox.Show("Error: Unable to fetch data from the database.");
                return;
            }

            List<ParticipantReport> participantList = new List<ParticipantReport>();

            while (reader.Read())
            {
                participantList.Add(new ParticipantReport()
                {
                    EventCategory = reader["CategoryName"].ToString(),
                    EventName = reader["EventName"].ToString(),
                    ParticipantRole = reader["ParticipantRole"].ToString(),
                    ParticipantName = reader["ParticipantName"]?.ToString() ,
                    Email = reader["Email"].ToString(),
                    Contact = reader["Contact"].ToString(),
                    Institute = reader["Institute"].ToString(),
                    FeeAmount = Convert.ToDecimal(reader["FeeAmount"]),
                });
            }

            this.participantReportBindingSource.DataSource = participantList;

            this.reportViewer1.RefreshReport();
            this.reportViewer1.RefreshReport();
        }
    }
}
