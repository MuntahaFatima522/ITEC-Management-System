using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySqlX.XDevAPI;
using System.Xml.Linq;

namespace DbMid
{
    internal class Edition
    {
        public int itec_id {  get; set; }   
        public int year { get; set; }
        public string theme { get; set; }
        public string description { get; set; }

        public Edition() { }
        public Edition(int itec_id,int year,string theme,string description)
        {
            this.itec_id = itec_id;
            this.year = year;
            this.theme = theme;
            this.description = description;
        }
        public void AddEdition()
        {
            string query = $"INSERT INTO itec_editions  VALUES ('{itec_id}', '{year}', '{theme}', '{description}')";
            DatabaseHelper.Instance.Update(query);
        }

        public void EditEdition()
        {
            string query = $"UPDATE itec_editions SET year = '{year}', theme='{theme}',description='{description}' WHERE itec_id = '{itec_id}'";
            DatabaseHelper.Instance.Update(query);
        }

        public static void DeleteEdition(int itec_id)
        {
            string query = $"DELETE FROM itec_editions WHERE itec_id = '{itec_id}'";
            DatabaseHelper.Instance.Update(query);
        }

    }
}
