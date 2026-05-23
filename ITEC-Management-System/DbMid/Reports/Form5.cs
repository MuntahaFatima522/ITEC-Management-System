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
    public partial class Form5 : Form
    {
        public Form5()
        {
            this.WindowState = FormWindowState.Maximized;
            InitializeComponent();
        }

        private void Form5_Load(object sender, EventArgs e)
        {
            string query = $@"
                        SELECT 
                            e.event_name AS EventName,
                            t.team_name AS TeamName,
                            p.name AS ParticipantName,
                            r.score AS Score,
                            l.value AS PositionName,
                            r.remarks AS Remarks
                        FROM event_results r
                        INNER JOIN itec_events e ON r.event_id = e.event_id
                        INNER JOIN teams t ON r.team_id = t.team_id
                        INNER JOIN participants p ON r.participant_id = p.participant_id
                        INNER JOIN lookup l ON l.lookup_id=r.position
                        WHERE p.name='{LoggedInUser.userName}'";

            var reader = DatabaseHelper.Instance?.getData(query);
            if (reader == null)
            {
                MessageBox.Show("Error: Unable to fetch data from the database.");
                return;
            }

            List<ResultReport> resultList = new List<ResultReport>();

            while (reader.Read())
            {
                resultList.Add(new ResultReport()
                {
                    EventName = reader["EventName"].ToString(),
                    TeamName = reader["TeamName"].ToString(),
                    ParticipantName = reader["ParticipantName"].ToString(),
                    Position = reader["PositionName"].ToString(),
                    Score = Convert.ToDouble(reader["Score"]),
                    Remarks = reader["Remarks"].ToString()
                });
            }

            this.resultReportBindingSource.DataSource = resultList;
            this.reportViewer1.RefreshReport();
        }
    }
}
