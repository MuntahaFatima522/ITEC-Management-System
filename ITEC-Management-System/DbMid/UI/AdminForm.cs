using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DbMid.UI;

namespace DbMid
{
    public partial class AdminForm : Form
    {
        public AdminForm()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {
            AF1 otherMenu = new AF1();
            this.Hide();
            otherMenu.ShowDialog();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you sure you want to exit?", "Exit Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void label3_Click(object sender, EventArgs e)
        {
            AF2 otherMenu = new AF2();
            this.Hide();
            otherMenu.ShowDialog();
        }

        private void label4_Click(object sender, EventArgs e)
        {
            AF3 otherMenu = new AF3();
            this.Hide();
            otherMenu.ShowDialog();
        }

        private void label5_Click(object sender, EventArgs e)
        {
            AF4 otherMenu = new AF4();
            this.Hide();
            otherMenu.ShowDialog();
        }

        private void label6_Click(object sender, EventArgs e)
        {
            AF5 otherMenu = new AF5();
            this.Hide();
            otherMenu.ShowDialog();
        }

        private void label7_Click(object sender, EventArgs e)
        {
            AF6 otherMenu = new AF6();
            this.Hide();
            otherMenu.ShowDialog();
        }

        private void label8_Click(object sender, EventArgs e)
        {
            AF7 otherMenu = new AF7();
            this.Hide();
            otherMenu.ShowDialog();
        }

        private void label9_Click(object sender, EventArgs e)
        {
            AF8 otherMenu = new AF8();
            this.Hide();
            otherMenu.ShowDialog();
        }

        private void label10_Click(object sender, EventArgs e)
        {
            AF9 otherMenu = new AF9();
            this.Hide();
            otherMenu.ShowDialog();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            MainForm otherMenu = new MainForm();
            this.Hide();
            otherMenu.ShowDialog();
        }
    }
}
