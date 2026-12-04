using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTOsLayer
{
    public class ScheduelDTO
    {
        public int ScheduleID { get; set; }
        public int DoctorID { get; set; }
        public int DayOfWeek { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }

        // Parameterless constructor
        public ScheduelDTO()
        {
        }

        // Parameterized constructor
        public ScheduelDTO(int scheduleID, int doctorID, int dayOfWeek, TimeSpan startTime, TimeSpan endTime)
        {
            ScheduleID = scheduleID;
            DoctorID = doctorID;
            DayOfWeek = dayOfWeek;
            StartTime = startTime;
            EndTime = endTime;
        }

        public ScheduelDTO( int doctorID, int dayOfWeek, TimeSpan startTime, TimeSpan endTime)
        {
          
            DoctorID = doctorID;
            DayOfWeek = dayOfWeek;
            StartTime = startTime;
            EndTime = endTime;
        }

    }
}
