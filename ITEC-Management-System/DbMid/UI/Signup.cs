using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace DbMid.UI
{
    public partial class Signup : Form
    {
        public Signup()
        {
            InitializeComponent();
            LoadRoles();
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

        private void LoadRoles()
        {
            try
            {
                string query = "SELECT role_id, role_name FROM roles where role_id between 2 and 4";  
                using (MySqlDataReader reader = DatabaseHelper.Instance.getData(query))
                {
                        DataTable dt = new DataTable();
                        dt.Load(reader);
                        comboBoxRoles.Items.Clear();
                        comboBoxRoles.DisplayMember = "role_name";
                        comboBoxRoles.ValueMember = "role_id";
                        comboBoxRoles.DataSource = dt;
                        comboBoxRoles.SelectedIndex = -1;
                }
                
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading roles: " + ex.Message);
            }
        }
        private bool IsUserIDExists(int user_id)
        {
            try
            {
                string query = $"SELECT COUNT(*) FROM users WHERE user_id = {user_id}";

                using (MySqlDataReader reader = DatabaseHelper.Instance.getData(query))
                {
                    if (reader.Read() && Convert.ToInt32(reader[0]) > 0)
                    {
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error checking user ID: " + ex.Message);
            }
            return false;
        }

        private bool IsUserNameExists(string user_name)
        {
            try
            {
                string query = $"SELECT COUNT(*) FROM users WHERE username = '{user_name}'";

                using (MySqlDataReader reader = DatabaseHelper.Instance.getData(query))
                {
                    if (reader.Read() && Convert.ToInt32(reader[0]) > 0)
                    {
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error checking user name: " + ex.Message);
            }
            return false;
        }


        private bool IsEmailExists(string email)
        {
            try
            {
                string query = $"SELECT COUNT(*) FROM users WHERE email = '{email}'";

                using (MySqlDataReader reader = DatabaseHelper.Instance.getData(query))
                {
                    if (reader.Read() && Convert.ToInt32(reader[0]) > 0)
                    {
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error checking email: " + ex.Message);
            }
            return false;
        }




        private void button3_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(textBox1.Text, out int user_id))
            {
                MessageBox.Show("Invalid User ID! Please enter a valid number.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBox1.Focus();
                return;
            }
            if (IsUserIDExists(user_id))
            {
                MessageBox.Show("User ID already exists! Please enter a unique ID.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox1.Focus();
                return;
            }


            string user_name= textBox2.Text;
            if (IsUserNameExists(user_name))
            {
                MessageBox.Show("User name already exists! Please choose a different one.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox2.Focus();
                return;
            }


            string password= textBox3.Text;
            if (!checkPassword(password))
            {
                MessageBox.Show("Invalid Password! Must contain at least one letter, one number, and one special character.");
                return;
            }

            string email= textBox4.Text;

            if (IsEmailExists(email))
            {
                MessageBox.Show("Email already exists! Please enter a different one.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox4.Focus();
                return;
            }
            if (!email.EndsWith("@gmail.com"))
            {
                MessageBox.Show("Invalid Email! Please enter a valid Gmail address.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (comboBoxRoles.SelectedValue == null)
            {
                MessageBox.Show("Please select a role.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int role_id = Convert.ToInt32(comboBoxRoles.SelectedValue);


            string hashedPassword = BCrypt.Net.BCrypt.HashPassword(password);


            User u=new User(user_id,user_name,email,hashedPassword,role_id);
            u.AddUser();
            MessageBox.Show("Your account has been created successfully. You can now log in!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private bool isPasswordVisible = false;

        private void btnTogglePassword_Click(object sender, EventArgs e)
        {
            if (isPasswordVisible)
            {
                textBox3.UseSystemPasswordChar = true;
                btnTogglePassword.Text = "👁";
            }
            else
            {
                textBox3.UseSystemPasswordChar = false;
                btnTogglePassword.Text = "👁‍🗨";
            }

            isPasswordVisible = !isPasswordVisible;
        }
        static bool checkPassword(string Pass)
        {
            bool hasDigit = false;
            bool hasAlphabet = false;
            bool hasCharacter = false;
            for (int i = 0; i < Pass.Length; i++)
            {
                if (Pass[i] >= '0' && Pass[i] <= '9')
                {
                    hasDigit = true;
                }
                if ((Pass[i] >= 'A' && Pass[i] <= 'Z') || (Pass[i] >= 'a' && Pass[i] <= 'z'))
                {
                    hasAlphabet = true;
                }
                if (Pass[i] == '/' || Pass[i] == '_' || Pass[i] == '.' || Pass[i] == '@' || Pass[i] == '*' || Pass[i] == '+' || Pass[i] == '-' || Pass[i] == '&' || Pass[i] == '^' || Pass[i] == '!' || Pass[i] == '%' || Pass[i] == '#' || Pass[i] == ';' || Pass[i] == '>' || Pass[i] == '<')
                {
                    hasCharacter = true;
                }
            }
            return (hasDigit && hasAlphabet && hasCharacter);
        }
    }
}
