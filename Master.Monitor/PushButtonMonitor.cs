using ExceptionLib;
using Master.Configuration;
using Master.SequenceHandler;
using Master.SharedUtilities;
using System.Threading.Tasks;

namespace Master.Monitor
{
    public class PushButtonMonitor : MonitorBase
    {
        private static ErrorManage er1 = new ErrorManage();
        private static bool resetExecuting = false;

        protected override async Task ExecuteStep()
        {
            ConfigGlobalClass.DI = ConfigGlobalClass.ComObj.DI_RefreshValue(ConfigGlobalClass.DI.Length, ConfigGlobalClass.InputPortCfg);

            HandleStartButton();
            HandleResetButton();
            HandleStopButton();
        }

        private void HandleStartButton()
        {
            if (ConfigGlobalClass.DI[(int)EInput.Start_PB_FB])  //**devchange: Start Pushbutton enum
            {
                GlobalAutoSequenceExecutor.Start();
            }
        }

        private void HandleResetButton()
        {
            if (ConfigGlobalClass.DI[(int)EInput.Res_PB_FB]) //**devchange: Reset Pushbutton enum
            {
                if (resetExecuting)
                {
                    return;
                }
                resetExecuting = true;
                er1.ResetAlarm();
                ConfigGlobalClass.ComObj.ResetAxisError_All_Axis();
                ConfigGlobalClass.ComObj.ServoOn_All_Axis(true);
                ConfigGlobalClass.ComObj.ResetAxisError_All_Axis();
                Task.Run(() => Robot.RbtResetProgram());
                GlobalAutoSequenceExecutor.Reset();
                resetExecuting = false;
            }
        }

        private void HandleStopButton()
        {
            if (ConfigGlobalClass.DI[(int)EInput.Start_PB_FB])  //**devchange: Stop Pushbutton enum
            {
                if (GlobalClass.current_MCStatus != MachineStatus.Pause &&
                    GlobalClass.current_MCStatus == MachineStatus.Running)
                {
                    GlobalAutoSequenceExecutor.Pause();
                }
                else
                {
                    Logger.WriteLogasTask(Logger.LogType.RunningLog, "Pause", "", "Auto Sequence already Paused", "");
                }
            }
        }
    }
}
