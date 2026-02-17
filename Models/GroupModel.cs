using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EventApp.Models
{
    public class GroupModel
    {
        public int Id { get; set; }
        public string GroupName { get; set; }
        public decimal Price { get; set; }
        public string EventName { get; set; }
        public int VisitorsCount { get; set; } 
    }
}
