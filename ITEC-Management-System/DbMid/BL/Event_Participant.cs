using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;
using System.Xml.Linq;

namespace DbMid.BL
{
    internal class Event_Participant
    {
        public int registration_id {  get; set; }
        public int event_id { get; set; }
        public int participant_id { get; set; }
        public int payment_status_id { get; set; }
        public decimal fee_amount { get; set; }
        public string participant_name { get; set; }
        public string role_name { get; set; }   

        public Event_Participant() { }
        public Event_Participant(int registration_id, int event_id, int participant_id, int payment_status_id, decimal fee_amount)
        {
            this.registration_id = registration_id;
            this.event_id = event_id;
            this.participant_id = participant_id;
            this.payment_status_id = payment_status_id;
            this.fee_amount = fee_amount;
        }

        public Event_Participant(int registration_id,int payment_status_id)
        {
            this.registration_id = registration_id;
            this .payment_status_id= payment_status_id;
        }
        public void AddEventParticipant()
        {
            string query = $"INSERT INTO event_participants  VALUES ('{registration_id}', '{event_id}', '{participant_id}','{payment_status_id}','{fee_amount}')";
            DatabaseHelper.Instance.Update(query);
        }
        public void EditPaymentStatus()
        {
            string query = $"UPDATE event_participants SET  payment_status_id='{payment_status_id}' WHERE registration_id= '{registration_id}'";
            DatabaseHelper.Instance.Update(query);
        }

        public static void DeleteRegistration(int reg_id)
        {
            string query = $"DELETE FROM event_participants WHERE registration_id = '{reg_id}'";
            DatabaseHelper.Instance.Update(query);
        }
    }
}
