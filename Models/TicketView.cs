using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EventApp.Models
{
    public class TicketView
    {
        public int TicketId { get; set; }
        public string EventName { get; set; }
        public string EventType { get; set; }
        public string Country { get; set; }
        public string City { get; set; }
        public string Place { get; set; }
        public DateTime Date_ { get; set; }
        public TimeSpan Time_ { get; set; }
        public decimal Price { get; set; }
        public int Count_ { get; set; }
        public byte[] Image { get; set; }

    }
}
