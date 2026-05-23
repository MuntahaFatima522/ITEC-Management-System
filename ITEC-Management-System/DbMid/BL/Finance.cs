using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Google.Protobuf.WellKnownTypes;

namespace DbMid.BL
{
    internal class Finance
    {
        public int transaction_id { get; set; }
        public int itec_id {  get; set; }
        public int event_id { get; set; }
        public int type_id { get; set; }
        public decimal amount { get; set; }
        public string from_entity_type { get; set; }
        public int from_entity_id { get; set; }
        public string to_entity_type { get;set; }
        public int to_entity_id { get; set; }
        public string description { get; set; }
        public string date_recorded { get; set; }

        public Finance (int transaction_id, int itec_id, int event_id, int type_id, decimal amount, string from_entity_type, int from_entity_id, string to_entity_type, int to_entity_id, string description, string date_recorded)
        {
            this.transaction_id = transaction_id;
            this.itec_id = itec_id;
            this.event_id = event_id;
            this.type_id = type_id;
            this.amount = amount;
            this.from_entity_type = from_entity_type;
            this.from_entity_id = from_entity_id;
            this.to_entity_type = to_entity_type;
            this.to_entity_id = to_entity_id;
            this.description = description;
            this.date_recorded = date_recorded;
        }

        public Finance() { }

        public void AddFinance()
        {
            string query = $"INSERT INTO finances  VALUES ('{transaction_id}', '{itec_id}', '{event_id}','{type_id}','{amount}','{from_entity_type}','{from_entity_id}','{to_entity_type}','{to_entity_id}','{description}','{date_recorded}')";
            DatabaseHelper.Instance.Update(query);
        }

        public void EditFinance()
        {
            string query = $"UPDATE finances SET  itec_id='{itec_id}', event_id='{event_id}',type_id='{type_id}',amount='{amount}',from_entity_type='{from_entity_type}',from_entity_id='{from_entity_id}',to_entity_type='{to_entity_type}',to_entity_id='{to_entity_id}',description='{description}',date_recorded='{date_recorded}' WHERE transaction_id= '{transaction_id}'";
            DatabaseHelper.Instance.Update(query);
        }

        public static void DeleteFinance(int transactionid)
        {
            string query = $"DELETE FROM finances WHERE transaction_id = '{transactionid}'";
            DatabaseHelper.Instance.Update(query);
        }
    }
}
