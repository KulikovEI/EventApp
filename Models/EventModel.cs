using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EventApp.Models
{
    public class EventModel
    {
        public int Id { get; set; }          
        public int ScheduleId { get; set; }   
        public string Name_ { get; set; }
        public string Type_ { get; set; }
        public byte[] Image_ { get; set; } 
        public string Country { get; set; }
        public string City { get; set; }
        public string Place { get; set; }
        public DateTime Date_ { get; set; }
        public TimeSpan Time_ { get; set; }
    }
}
