using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Google.Protobuf.Reflection.SourceCodeInfo.Types;

namespace DbMid
{
    internal class Event
    {
        public int event_id { get; set; }
        public int itec_id { get; set; }
        public string event_name { get; set; }
        public int event_category_id { get; set; }
        public string description { get; set; }
        public string event_Date { get; set; }
        public int venue_id { get; set; }
        public int committee_id { get; set; }

        public Event() { }
        public Event(int event_id, int itec_id, string event_name, int event_category_id, string description, string event_Date, int venue_id, int committee_id)
        {
            this.event_id = event_id;
            this.itec_id = itec_id;
            this.event_name = event_name;
            this.event_category_id = event_category_id;
            this.description = description;
            this.event_Date = event_Date;
            this.venue_id = venue_id;
            this.committee_id = committee_id;
        }

        public void AddEvent()
        {
            string query = $"INSERT INTO itec_events  VALUES ('{event_id}', '{itec_id}', '{event_name}','{event_category_id}','{description}','{event_Date}','{venue_id}','{committee_id}')";
            DatabaseHelper.Instance.Update(query);
        }
        public void EditEvent()
        {
            string query = $"UPDATE itec_events SET event_id= '{event_id}', itec_id='{itec_id}',event_name='{event_name}',event_category_id='{event_category_id}',descripion='{description}',event_Date='{event_Date}',venue_id='{venue_id}',committee_id='{committee_id}' WHERE event_id = '{event_id}'";
            DatabaseHelper.Instance.Update(query);
        }

        public static void DeleteEvent(int event_id)
        {
            string query = $"DELETE FROM itec_events WHERE event_id = '{event_id}'";
            DatabaseHelper.Instance.Update(query);
        }
    }
}
