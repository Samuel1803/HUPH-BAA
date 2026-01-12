using Master.AlarmHandler;
using Master.Configuration;
using Master.SequenceHandler;
using Master.SharedUtilities;
using System.Threading.Tasks;

namespace Master.Monitor
{
    public class SafetyMonitor : MonitorBase
    {
        protected override async Task ExecuteStep()
        {
            if (!GlobalClass.g_CardInitSucc)
                return;
            if (ConfigGlobalClass.DI[(int)EInput.Eme_Button_FB])//emergency button fb
            {
                GlobalClass.b_gHomingDone = false;
                AlarmHelper.TriggerAlarmAsync(ECode.Emg_Pressed_Error, true, 0);
            }
            else if (!GlobalClass.Safety_door_Bypass)
            {
                if (!ConfigGlobalClass.DI[(int)EInput.Safety_Door_Fb]) //Door switch safety fnt1
                {
                    AlarmHelper.TriggerAlarmAsync(ECode.SafetyDoor_open_Error, true, 0);
                }
                else if (!ConfigGlobalClass.DI[(int)EInput.Safety_Door_Fb]) //Door switch safety fnt2
                {
                    AlarmHelper.TriggerAlarmAsync(ECode.SafetyDoor_open_Error, true, 0);
                }
            }
            else if (!ConfigGlobalClass.DI[(int)EInput.Main_Air_Pres_FB])//Main Valve switch
            {
                AlarmHelper.TriggerAlarmAsync(ECode.MainAir_FB_Error, true, 0);
            }
            //need to add light cutting
        }

    }
}
