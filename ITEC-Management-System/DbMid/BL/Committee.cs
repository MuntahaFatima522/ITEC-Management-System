using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DbMid
{
    internal class Committee
    {
        public int committee_id {  get; set; }
        public int itec_id { get; set; }
        public string committee_name { get; set; }

        public Committee() { }
        public Committee(int committee_id, int itec_id, string committee_name)
        {
            this.committee_id = committee_id;
            this.itec_id = itec_id;
            this.committee_name = committee_name;
        }

        public void AddCommitte()
        {
            string query = $"INSERT INTO committees  VALUES ('{committee_id}', '{itec_id}', '{committee_name}')";
            DatabaseHelper.Instance.Update(query);
        }

        public void EditCommittee()
        {
            string query = $"UPDATE committees SET  itec_id='{itec_id}',committee_name='{committee_name}' WHERE committee_id='{committee_id}'";
            DatabaseHelper.Instance.Update(query);
        }

        public static void DeleteCommittee(int committee_id)
        {
            string query = $"DELETE FROM committees WHERE committee_id = '{committee_id}'";
            DatabaseHelper.Instance.Update(query);
        }
    }
}
