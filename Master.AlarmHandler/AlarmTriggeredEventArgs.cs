using Master.SharedUtilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Master.AlarmHandler
{
    public class AlarmTriggeredEventArgs : EventArgs
    {
        public ECode Ecode { get; set; }
    }
}
