using System;
using System.Collections;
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
    public partial class Form2 : Form
    {
        public Form2()
        {
            this.WindowState = FormWindowState.Maximized;
            InitializeComponent();
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            string query = @"SELECT 
                c.committee_name AS CommitteeName, 
                l.value AS RoleName, 
                m.name AS MemberName
             FROM committee_members m
             INNER JOIN committees c ON m.committee_id = c.committee_id
             INNER JOIN lookup l ON m.role_id = l.lookup_id
             WHERE l.category = 'CommitteeRoles'";

            var reader = DatabaseHelper.Instance?.getData(query);
            if (reader == null)
            {
                MessageBox.Show("Error: Unable to fetch data from the database.");
                return;
            }

            List<CommitteeReport> committeeList = new List<CommitteeReport>();

            while (reader.Read())
            {
                committeeList.Add(new CommitteeReport()
                {
                    CommitteeName = reader["CommitteeName"].ToString(),
                    RoleName = reader["RoleName"].ToString(),
                    MemberName = reader["MemberName"].ToString()
                });
            }

            this.committeeReportBindingSource.DataSource = committeeList;

            this.reportViewer1.RefreshReport();
        }
    }
}
