using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace DbMid
{
    internal class Team_Participant
    {
        public int team_id {  get; set; }
        public int participant_id { get; set; }
        public string team_name { get; set; }
        public string participant_name { get; set; }

        public Team_Participant(int team_id, int participant_id)
        {
            this.team_id = team_id;
            this.participant_id = participant_id;
        }

        public Team_Participant() { }

        public void AddTeamParticipant()
        {
            string query = $"INSERT INTO team_participants VALUES ('{team_id}', '{participant_id}')";
            DatabaseHelper.Instance.Update(query);
        }
        public static void DeleteTeamParticipant(int team_id,int participant_id)
        {
            string query = $"Delete FROM team_participants where team_id='{team_id}' AND participant_id='{participant_id}'";
            DatabaseHelper.Instance.Update(query);
        }
    }
}
