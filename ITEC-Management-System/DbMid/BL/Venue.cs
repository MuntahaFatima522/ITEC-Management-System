using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DbMid
{
    internal class Venue
    {
        public int venue_id {  get; set; }
        public string venue_name { get; set; }
        public int capacity { get; set; }
        public string location { get; set; }

        public Venue() { }  
        public Venue(int venue_id, string venue_name, int capacity, string location)
        {
            this.venue_id = venue_id;
            this.venue_name = venue_name;
            this.capacity = capacity;
            this.location = location;
        }

        public void AddVenue()
        {
            string query = $"INSERT INTO venues  VALUES ('{venue_id}', '{venue_name}', '{capacity}','{location}')";
            DatabaseHelper.Instance.Update(query);
        }
    }
}
