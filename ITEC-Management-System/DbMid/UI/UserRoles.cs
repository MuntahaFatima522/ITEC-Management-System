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
    public partial class UserRoles : Form
    {
        public UserRoles()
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
        private void UserRoles_Load(object sender, EventArgs e)
        {
            dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.LightSeaGreen;
            dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font("Arial", 12, FontStyle.Bold);
            dataGridView1.EnableHeadersVisualStyles = false;

            dataGridView1.AutoGenerateColumns = false;
            dataGridView1.DataSource = null;
            string query = "SELECT * FROM roles where role_id between 2 and 4";
            var reader = DatabaseHelper.Instance.getData(query);

            List<Role> roleList = new List<Role>();

            while (reader.Read())
            {
                roleList.Add(new Role()
                {
                    role_id = Convert.ToInt32(reader["role_id"]),
                    role_name = reader["role_name"].ToString(),
                });
            }


            roleBindingSource.DataSource = roleList;
            dataGridView1.DataSource = roleBindingSource;
            dataGridView1.ClearSelection();
            dataGridView1.SelectionMode = DataGridViewSelectionMode.CellSelect;
        }
    }
}
