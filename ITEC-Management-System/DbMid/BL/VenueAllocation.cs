using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DbMid
{
    internal class VenueAllocation
    {
        public int venue_allocation_id { get; set; }
        public int event_id { get; set; }
        public int venue_id {  get; set; }
        public string assignedDate { get; set; }
        public string assignedTime { get; set; }

        public VenueAllocation() { }
        public VenueAllocation(int venue_allocation_id, int event_id, int venue_id, string assignedDate, string assignedTime)
        {
            this.venue_allocation_id = venue_allocation_id;
            this.event_id = event_id;
            this.venue_id = venue_id;
            this.assignedDate = assignedDate;
            this.assignedTime = assignedTime;
        }

        public void AddVenueAllocation()
        {
            string query = $"INSERT INTO venue_allocations VALUES ('{venue_allocation_id}', '{event_id}', '{venue_id}', '{assignedDate}', '{assignedTime}')";
            DatabaseHelper.Instance.Update(query);
        }

        public static void RemoveVenueAllocation(int venue_allocation_id)
        {
            string query = $"DELETE FROM venue_allocations WHERE venue_allocation_id='{venue_allocation_id}'";
            DatabaseHelper.Instance.Update(query);
        }
    }
}
