using Master.AlarmHandler;
using Master.Configuration;
using Master.Monitor;
using Master.SequenceHandler;
using Master.SharedUtilities;
using System.Threading.Tasks;

namespace Master.Monitor
{

    public class SystemMonitor : MonitorBase
    {
        public static System.Threading.Timer System_Monitor_thread;
        public static bool System_Monitor_thread_lock = false;
        public static ExceptionLib.ErrorManage er1 = new ExceptionLib.ErrorManage();

        protected override async Task ExecuteStep()
        {
            //await CheckMotionCardConnection();
        }

        public static async Task CheckMotionCardConnection()
        {
            if (!System_Monitor_thread_lock)
            {
                System_Monitor_thread_lock = true;

                //check card open if not dont check anything below that
                if (!GlobalClass.g_CardInitSucc)
                {
                    AlarmHelper.TriggerAlarmAsync(ECode.Motion_Card_not_open, true, 0);
                    System_Monitor_thread_lock = false;
                    return;
                }

                System_Monitor_thread_lock = false;
            }
        }
    }
}
