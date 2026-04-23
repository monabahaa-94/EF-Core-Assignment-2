using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Text;
using System.Threading.Tasks;

namespace EF_Core_Assignment_2.Models
{
    public class Badge
    {
        public int Id { get; set; }
        public string NumberOfAttendee { get; set; }
        public DateTime StampedDate { get; set; }
        public AssignedTier Tier { get; set; }

        public Attendee Attendee { get; set; }
        public int AttendeeId { get; set; }


    }
}
