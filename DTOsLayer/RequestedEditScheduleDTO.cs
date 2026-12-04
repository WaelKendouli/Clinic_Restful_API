using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTOsLayer
{
    public class RequestedEditScheduleDTO : ScheduelDTO
    {
        public int ReqID { get; set; } = -1;
        public string Reason { get; set; }

        public RequestedEditScheduleDTO()
        {
            
        }
        public RequestedEditScheduleDTO( int doctorID, int dayOfWeek, TimeSpan startTime, TimeSpan endTime, string reason)
         : base( doctorID, dayOfWeek, startTime, endTime) 
        {
            Reason = reason;
        }
    }
}
