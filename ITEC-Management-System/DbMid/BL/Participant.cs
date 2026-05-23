using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DbMid.BL
{
    internal class Participant
    {
        public int participant_id {  get; set; }
        public int itec_id { get; set; }
        public string name { get; set; }
        public string email { get; set; }
        public string contact { get; set; }
        public string institute { get; set; }
        public int role_id { get; set; }

        public Participant() { }
        public Participant(int participant_id, int itec_id, string name, string email, string contact, string institute, int role_id)
        {
            this.participant_id = participant_id;
            this.itec_id = itec_id;
            this.name = name;
            this.email = email;
            this.contact = contact;
            this.institute = institute;
            this.role_id = role_id;
        }

        public void AddParticipant()
        {
            string query = $"INSERT INTO participants  VALUES ('{participant_id}', '{itec_id}', '{name}','{email}','{contact}','{institute}','{role_id}')";
            DatabaseHelper.Instance.Update(query);
        }

        public static void DeleteParticipant(int partID)
        {
            string query = $"DELETE FROM participants WHERE participant_id = '{partID}'";
            DatabaseHelper.Instance.Update(query);
        }
    }
}
