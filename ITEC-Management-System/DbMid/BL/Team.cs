using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace DbMid
{
    internal class Team
    {
        public int team_id { get; set; }
        public int event_id { get; set; }
        public string team_name { get; set; }

        public Team () { }
        public Team(int team_id, int event_id,string team_name)
        {
            this.team_id = team_id;
            this.event_id = event_id;
            this.team_name = team_name;
        }

        public void AddTeam()
        {
            string query = $"INSERT INTO teams VALUES ('{team_id}', '{event_id}', '{team_name}')";
            DatabaseHelper.Instance.Update(query);
        }
    }
}
