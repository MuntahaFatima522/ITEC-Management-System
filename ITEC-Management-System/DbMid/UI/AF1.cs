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
    public partial class AF1 : Form
    {
        public AF1()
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
            AF1M1 otherMenu = new AF1M1();
            this.Hide();
            otherMenu.ShowDialog();
        }

        private void label7_Click(object sender, EventArgs e)
        {
            AF1M2 otherMenu = new AF1M2();
            this.Hide();
            otherMenu.ShowDialog();
        }

        private void label8_Click(object sender, EventArgs e)
        {
            AF1M3 otherMenu = new AF1M3();
            this.Hide();
            otherMenu.ShowDialog();
        }

        private void label9_Click(object sender, EventArgs e)
        {
            AF1M4 otherMenu = new AF1M4();
            this.Hide();
            otherMenu.ShowDialog();
        }
    }
}
