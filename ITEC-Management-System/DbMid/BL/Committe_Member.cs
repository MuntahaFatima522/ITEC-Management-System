using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DbMid
{
    internal class Committe_Member
    {
        public int member_id { get; set; }
        public int committee_id { get; set; }
        public string name { get; set; }
        public int role_id { get; set; }
        public string role_name { get; set; }

        public Committe_Member() { }
        public Committe_Member(int member_id, int committee_id, string name, int role_id)
        {
            this.member_id = member_id;
            this.committee_id = committee_id;
            this.name = name;
            this.role_id = role_id;
        }

        public void AddCommitteeMember()
        {
            string query = $"INSERT INTO committee_members  VALUES ('{member_id}','{committee_id}', '{name}', '{role_id}')";
            DatabaseHelper.Instance.Update(query);
        }

        public void EditCommitteeMember()
        {
            string query = $"UPDATE committee_members SET   committee_id='{committee_id}',name= '{name}',role_id='{role_id}' WHERE member_id= '{member_id}'";
            DatabaseHelper.Instance.Update(query);
        }

        public static void DeleteCommitteeMember(int memberid)
        {
            string query = $"DELETE FROM committee_members WHERE member_id = '{memberid}'";
            DatabaseHelper.Instance.Update(query);
        }
    }
}
