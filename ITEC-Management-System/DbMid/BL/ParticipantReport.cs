using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DbMid.BL
{
    internal class ParticipantReport
    {
        public string EventCategory { get; set; }
        public string EventName { get; set; }
        public string ParticipantRole { get; set; }
        public string ParticipantName { get; set; }
        public string Email { get; set; }
        public string Contact { get; set; }
        public string Institute { get; set; }
        public Decimal FeeAmount { get; set; }
    }
}
