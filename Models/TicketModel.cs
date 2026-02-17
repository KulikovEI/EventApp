using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EventApp.Models
{
   public class TicketModel
    {
        public int Id { get; set; }
        public int ScheduleId { get; set; }
        public string Name_ { get; set; }
        public DateTime Date_ { get; set; }
        public TimeSpan Time_ { get; set; }
        public decimal Price_ { get; set; }
        public int Count_ { get; set; }
        public byte[] Image { get; set; }
    }
}
