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
    public partial class Form4 : Form
    {
        public Form4()
        {
            this.WindowState = FormWindowState.Maximized;
            InitializeComponent();
        }

        private void Form4_Load(object sender, EventArgs e)
        {
            string query = @"SELECT 
                        e.event_name AS EventName,
                        v.venue_name AS Venue,
                        va.assigned_date AS EventDate,
                        va.assigned_time AS EventTime
                     FROM venue_allocations va
                     JOIN itec_events e ON va.event_id = e.event_id
                     JOIN venues v ON va.venue_id = v.venue_id;";

            var reader = DatabaseHelper.Instance.getData(query);
            if (reader == null)
            {
                MessageBox.Show("Error: Unable to fetch data from the database.");
                return;
            }

            List<EventReport> scheduleList = new List<EventReport>();

            while (reader.Read())
            {
                scheduleList.Add(new EventReport()
                {
                    EventName = reader["EventName"].ToString(),
                    VenueName = reader["Venue"].ToString(),
                    EventDate = Convert.ToDateTime(reader["EventDate"]).ToString("yyyy-MM-dd"),
                    EventTime = reader["EventTime"].ToString()
                });
            }

            this.eventReportBindingSource.DataSource = scheduleList;
            this.reportViewer1.RefreshReport();
        }
    }
}
