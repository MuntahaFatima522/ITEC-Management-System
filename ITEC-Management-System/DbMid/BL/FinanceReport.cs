using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DbMid.BL
{
    internal class IncomeReport
    {
        public string IncomeSource { get; set; }
        public double TotalIncome { get; set; }
    }

    internal class ExpenseReport
    {
        public string ExpenseType { get; set; }
        public double TotalExpense { get; set; }
    }

    internal class ProfitLossReport
    {
        public double TotalIncome { get; set; }
        public double TotalExpense { get; set; }
        public double NetProfitOrLoss { get; set; }
    }
}