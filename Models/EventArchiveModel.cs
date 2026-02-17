using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EventApp.Models
{
    public class EventArchiveModel
    {
        public int Id { get; set; }
        public string Name_ { get; set; }
        public string Type_ { get; set; }
        public byte[] Image_ { get; set; } 
        public int LocationId { get; set; }
        public DateTime Date_ { get; set; }
        public DateTime ArchiveDate { get; set; }
    }
}
