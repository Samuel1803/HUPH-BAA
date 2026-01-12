using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Master.Repository
{
    public class HealthRecord
    {
        public int Id { get; set; }
        public DateTime LoggedDateTime { get; set; }
        public string Category { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public string TotalTime { get; set; }
        public string Shift { get; set; }
    }
}
