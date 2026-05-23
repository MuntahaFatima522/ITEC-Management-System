using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DbMid
{
    internal class Duty
    {
        public int duty_id { get; set; }
        public int committee_id { get; set; }
        public string assignedTo { get; set; }
        public string taskDescription { get; set; }
        public string deadline {get;set; }
        public int status_id {  get; set; }

        public Duty(int duty_id, int committee_id, string assignedTo, string taskDescription,string deadline,int status_id)
        {
            this.duty_id = duty_id;
            this.committee_id = committee_id;
            this.assignedTo = assignedTo;
            this.taskDescription = taskDescription;
            this.deadline = deadline;
            this.status_id = status_id;
        }
        public Duty() { }

        public Duty(int committee_id,int duty_id,int status_id)
        {
            this.committee_id=committee_id;
            this.duty_id=duty_id;
            this.status_id=status_id;
        }
        public void AddDuty()
        {
            string query = $"INSERT INTO duties  VALUES ('{duty_id}', '{committee_id}', '{assignedTo}', '{taskDescription}', '{deadline}', '{status_id}')";
            DatabaseHelper.Instance.Update(query);
        }
        public void EditStatus()
        {
            string query = $"UPDATE duties SET  status_id='{status_id}' WHERE committee_id= '{committee_id}' AND duty_id='{duty_id}'";
            DatabaseHelper.Instance.Update(query);
        }
        public static void DeleteDuty(int duty_id)
        {
            string query = $"DELETE FROM duties WHERE duty_id= '{duty_id}' ";
            DatabaseHelper.Instance.Update(query);
        }


    }
}
