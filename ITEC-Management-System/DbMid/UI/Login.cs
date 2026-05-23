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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace DbMid.UI
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {
            Login otherMenu = new Login();
            this.Hide();
            otherMenu.ShowDialog();
        }

        private void label7_Click(object sender, EventArgs e)
        {
            Signup otherMenu = new Signup();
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

        private void button2_Click(object sender, EventArgs e)
        {
            UserRoles otherMenu = new UserRoles();
            this.Hide();
            otherMenu.ShowDialog();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            string username = textBox1.Text;  
            string password = textBox2.Text;

            User user = new User();
            (bool isLoggedIn, int roleID,string email) = user.Login(username, password);

            if (isLoggedIn)
            {
                LoggedInUser.userName= username;
                LoggedInUser.email= email;
                switch (roleID)
                {
                    case 1:
                        MessageBox.Show(LoggedInUser.userName + " !! Your Login Is Successful As Admin!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        new AdminForm().Show();
                        break;
                    case 2:
                        MessageBox.Show(LoggedInUser.userName + " !! Your Login Is Successful As Faculty!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        new FacultyForm().Show();
                        break;
                    case 3:
                        MessageBox.Show(LoggedInUser.userName + " !! Your Login Is Successful As Student!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        new StudentForm().Show();
                        break;
                    case 4:
                        MessageBox.Show(LoggedInUser.userName + " !! Your Login Is Successful As Sponsor!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        new SponsorForm().Show();
                        break;
                    default:
                        MessageBox.Show("Invalid Role!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                }

                this.Hide();
            }
        }

        private bool isPasswordVisible = false;

        private void btnTogglePassword_Click(object sender, EventArgs e)
        {
            if (isPasswordVisible)
            {
                textBox2.UseSystemPasswordChar = true;
                btnTogglePassword.Text = "👁";
            }
            else
            {
                textBox2.UseSystemPasswordChar = false;
                btnTogglePassword.Text = "👁‍🗨";
            }

            isPasswordVisible = !isPasswordVisible;
        }
    }
}

