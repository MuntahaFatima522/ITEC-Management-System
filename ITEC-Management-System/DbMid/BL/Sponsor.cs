using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DbMid
{
    internal class Sponsor
    {
        public int sponsor_id {  get; set; }
        public string sponsor_name { get; set; }
        public string contact { get; set; }

        public Sponsor() { }
        public Sponsor(int sponsor_id, string sponsor_name, string contact)
        {
            this.sponsor_id = sponsor_id;
            this.sponsor_name = sponsor_name;
            this.contact = contact;
        }

        public void AddSponsor()
        {
            string query = $"INSERT INTO sponsors VALUES ('{sponsor_id}', '{sponsor_name}', '{contact}')";
            DatabaseHelper.Instance.Update(query);
        }

        public void EditSponsor()
        {
            string query = $"UPDATE sponsors SET  sponsor_name= '{sponsor_name}', contact='{contact}' WHERE sponsor_id= '{sponsor_id}'";
            DatabaseHelper.Instance.Update(query);
        }

        public static void DeleteSponsor(int sponsorid)
        {
            string query = $"DELETE FROM sponsors WHERE sponsor_id = '{sponsorid}'";
            DatabaseHelper.Instance.Update(query);
        }
    }
}
