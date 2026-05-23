using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DbMid.UI
{
    public partial class StF1 : Form
    {
        public StF1()
        {
            InitializeComponent();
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
            StudentForm otherMenu = new StudentForm();
            this.Hide();
            otherMenu.ShowDialog();
        }
        private void label5_Click(object sender, EventArgs e)
        {
            StF1M1 otherMenu = new StF1M1();
            this.Hide();
            otherMenu.ShowDialog();
        }

        private void label6_Click(object sender, EventArgs e)
        {
            StF1M4 otherMenu = new StF1M4();
            this.Hide();
            otherMenu.ShowDialog();
        }

        private void label7_Click(object sender, EventArgs e)
        {
            StF1M3 otherMenu = new StF1M3();
            this.Hide();
            otherMenu.ShowDialog();
        }

        private void label2_Click(object sender, EventArgs e)
        {
            StF1M5 otherMenu = new StF1M5();
            this.Hide();
            otherMenu.ShowDialog();
        }

        private void label3_Click(object sender, EventArgs e)
        {
            StF1M2 otherMenu = new StF1M2();
            this.Hide();
            otherMenu.ShowDialog();
        }

        private void label4_Click(object sender, EventArgs e)
        {
            StF1M6 otherMenu = new StF1M6();
            this.Hide();
            otherMenu.ShowDialog();
        }

        private void label8_Click(object sender, EventArgs e)
        {
            StF1M7 otherMenu = new StF1M7();
            this.Hide();
            otherMenu.ShowDialog();
        }
    }
}
