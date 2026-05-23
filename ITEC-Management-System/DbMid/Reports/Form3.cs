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
    public partial class Form3 : Form
    {
        public Form3()
        {
            this.WindowState = FormWindowState.Maximized;
            InitializeComponent();
        }

        private void Form3_Load(object sender, EventArgs e)
        {
            string incomeQuery = @"
            SELECT 'Participant Fee' AS IncomeSource, SUM(fee_amount) AS TotalIncome FROM event_participants 
            WHERE payment_status_id=14
            UNION ALL
            SELECT 'Sponsorship' AS IncomeSource, SUM(amount) AS TotalIncome 
            FROM finances WHERE from_entity_type = 'Sponsor' AND to_entity_type = 'User'";

            var incomeReader = DatabaseHelper.Instance.getData(incomeQuery);
            if (incomeReader == null)
            {
                MessageBox.Show("Error: Unable to fetch income data.");
                return;
            }

            List<IncomeReport> incomeList = new List<IncomeReport>();

            while (incomeReader.Read())
            {
                incomeList.Add(new IncomeReport()
                {
                    IncomeSource = incomeReader["IncomeSource"].ToString(),
                    TotalIncome = Convert.ToDouble(incomeReader["TotalIncome"])
                });
            }

            this.incomeReportBindingSource.DataSource = incomeList;

            string expenseQuery = @"
            SELECT 'Admin Expenses' AS ExpenseType, SUM(amount) AS TotalExpense
            FROM finances WHERE from_entity_type = 'User' AND to_entity_type <> 'User'";

            var expenseReader = DatabaseHelper.Instance.getData(expenseQuery);
            if (expenseReader == null)
            {
                MessageBox.Show("Error: Unable to fetch expense data.");
                return;
            }

            List<ExpenseReport> expenseList = new List<ExpenseReport>();

            while (expenseReader.Read())
            {
                expenseList.Add(new ExpenseReport()
                {
                    ExpenseType = expenseReader["ExpenseType"].ToString(),
                    TotalExpense = Convert.ToDouble(expenseReader["TotalExpense"])
                });
            }

            this.expenseReportBindingSource.DataSource = expenseList;

            string profitLossQuery = @"
                    SELECT 
                    (SELECT SUM(fee_amount) FROM event_participants WHERE payment_status_id=14) 
                    + (SELECT SUM(amount) FROM finances WHERE from_entity_type = 'Sponsor' AND to_entity_type = 'User') 
                    AS TotalIncome,
                    (SELECT SUM(amount) FROM finances WHERE from_entity_type = 'User' AND to_entity_type <> 'User') 
                    AS TotalExpense,
                    ((SELECT SUM(fee_amount) FROM event_participants  WHERE payment_status_id=14) 
                    + (SELECT SUM(amount) FROM finances WHERE from_entity_type = 'Sponsor' AND to_entity_type = 'User')) 
                    - (SELECT SUM(amount) FROM finances WHERE from_entity_type = 'User' AND to_entity_type <> 'User') 
                    AS NetProfitOrLoss";

            var profitLossReader = DatabaseHelper.Instance.getData(profitLossQuery);
            if (profitLossReader == null)
            {
                MessageBox.Show("Error: Unable to fetch profit/loss data.");
                return;
            }

            List<ProfitLossReport> profitLossList = new List<ProfitLossReport>();

            while (profitLossReader.Read())
            {
                profitLossList.Add(new ProfitLossReport()
                {
                    TotalIncome = Convert.ToDouble(profitLossReader["TotalIncome"]),
                    TotalExpense = Convert.ToDouble(profitLossReader["TotalExpense"]),
                    NetProfitOrLoss = Convert.ToDouble(profitLossReader["NetProfitOrLoss"])
                });
            }

            this.profitLossReportBindingSource.DataSource = profitLossList;
            this.reportViewer1.RefreshReport();
        }
    }
}
