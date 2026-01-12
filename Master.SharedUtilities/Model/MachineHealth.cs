using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Master.SharedUtilities
{
    public class MachineHealth
    {
        public decimal Runtime { get; set; }
        public decimal Downtime { get; set; }
        public decimal Idletime { get; set; }
        public decimal Totaltime
        {
            get
            {
                return Runtime + Downtime + Idletime;   
            }
        }
    }
}
