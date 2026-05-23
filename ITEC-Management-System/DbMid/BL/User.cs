using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;
using Org.BouncyCastle.Crypto.Generators;
using System.Windows.Forms;

namespace DbMid
{
    internal class User
    {
        public int user_id {  get; set; }
        public string username { get; set; }
        public string email { get; set; }
        public string password_hash { get; set; }
        public int role_id { get; set; }

        public User() { }
        public User(int user_id, string username, string email, string password_hash, int role_id)
        {
            this.user_id = user_id;
            this.username = username;
            this.email = email;
            this.password_hash = password_hash;
            this.role_id = role_id;
        }
        public void AddUser()
        {
            string query = $"INSERT INTO users VALUES ('{user_id}', '{username}', '{email}','{password_hash}','{role_id}')";
            DatabaseHelper.Instance.Update(query);
        }

        public (bool, int,string) Login(string username, string password)
        {
            string query = $"SELECT password_hash,email, role_id FROM Users WHERE username = '{username}'";

            using (MySqlDataReader reader = DatabaseHelper.Instance.getData(query))
            {
                if (reader.Read())
                {
                    string storedHash = reader["password_hash"].ToString();
                    int storedRoleID = Convert.ToInt32(reader["role_id"]);
                    string email = reader["email"].ToString();

                    if (BCrypt.Net.BCrypt.Verify(password, storedHash))
                    {
                        return (true, storedRoleID,email);
                    }
                    else
                    {
                        MessageBox.Show("Invalid Password!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    MessageBox.Show("User Not Found!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

            return (false, -1,""); 
        }


          
        }

    }

