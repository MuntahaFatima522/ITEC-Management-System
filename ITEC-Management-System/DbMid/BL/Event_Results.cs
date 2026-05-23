using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DbMid.BL
{
    internal class Event_Results
    {
        public int result_id {  get; set; }
        public int event_id { get; set; }
        public int participant_id { get; set; }
        public int team_id {  get; set; }
        public int position { get; set; }
        public decimal score { get; set; }
        public string remarks { get; set; }
        public int Rank {  get; set; }  
        public string position_name {  get; set; }

        public Event_Results() { }
        public Event_Results(int result_id, int event_id, int participant_id, int team_id, int position, decimal score, string remarks)
        {
            this.result_id = result_id;
            this.event_id = event_id;
            this.participant_id = participant_id;
            this.team_id = team_id;
            this.position = position;
            this.score = score;
            this.remarks = remarks;
        }
    
        public void AddEventResult()
        {
            string query = $"INSERT INTO event_results  VALUES ('{result_id}', '{event_id}', '{participant_id}','{team_id}','{position}','{score}','{remarks}')";
            DatabaseHelper.Instance.Update(query);
        }

        public void EditEventResult()
        {
            string query = $"UPDATE event_results SET  event_id='{event_id}',participant_id='{participant_id}',team_id='{team_id}',position='{position}',score='{score}',remarks='{remarks}' WHERE result_id= '{result_id}'";
            DatabaseHelper.Instance.Update(query);
        }

        public static void DeleteEventResult(int result_id)
        {
            string query = $"DELETE FROM event_results WHERE result_id = '{result_id}'";
            DatabaseHelper.Instance.Update(query);
        }
    }
}
