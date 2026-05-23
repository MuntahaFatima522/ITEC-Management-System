using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DbMid.Reports;

namespace DbMid.UI
{
    public partial class AF9 : Form
    {
        public AF9()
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
            AdminForm mainMenu = new AdminForm();
            mainMenu.Show();
            this.Hide();
        }
        private void label6_Click(object sender, EventArgs e)
        {
            Form1  otherMenu = new Form1();
            this.Hide();
            otherMenu.FormClosed += (s, args) => this.Show();
            otherMenu.ShowDialog();
        }

        private void label7_Click(object sender, EventArgs e)
        {
            Form2 otherMenu = new Form2();
            this.Hide();
            otherMenu.FormClosed += (s, args) => this.Show();
            otherMenu.ShowDialog();
        }

        private void label8_Click(object sender, EventArgs e)
        {
            Form3 otherMenu = new Form3();
            this.Hide();
            otherMenu.FormClosed += (s, args) => this.Show();
            otherMenu.ShowDialog();
        }

        private void label9_Click(object sender, EventArgs e)
        {
            Form4 otherMenu = new Form4();
            this.Hide();
            otherMenu.FormClosed += (s, args) => this.Show();
            otherMenu.ShowDialog();
        }
    }
}
