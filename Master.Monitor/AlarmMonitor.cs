using Master.AlarmHandler;
using Master.Configuration;
using Master.SequenceHandler;
using Master.SharedUtilities;
using Program;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Master.Monitor
{

    public class AlarmMonitor : MonitorBase
    {
        private void Trigger(ECode code, string axisName)
        {
            AlarmHelper.TriggerAlarmAsync(code, true, 0, axisName);
        }
        protected override Task ExecuteStep()
        {
            if (!GlobalClass.g_CardInitSucc)
                return Task.CompletedTask;
            //**devchange: Rewrite MotorObj in ObjectList code for machine specific servo/stepper; need not write here
            foreach (var currentAxis in ServoObjects.ServoMotorObj.Values)
            {
                if (currentAxis.ToGetStatus() != "ERROR")
                {
                    if (currentAxis.GetSingleMotionIOBit(Advantech_PCIE.MotionIOBit.LMT_N))
                    {
                        Trigger(ECode.NegLimit_Error, currentAxis.motor_Params.name);
                        break;
                    }
                    if (currentAxis.GetSingleMotionIOBit(Advantech_PCIE.MotionIOBit.LMT_P))
                    {
                        Trigger(ECode.PosLimit_Error, currentAxis.motor_Params.name);
                        break;
                    }
                }
            }

            foreach (var item in StepperObjects.StepperMotorObj.Values.Where(x => x.AxisEnabled == true))
            {
                var currentAxis = (Advantech_PCIE)item.StepperInstance;

                if (currentAxis.ToGetStatus() != "ERROR")
                {
                    if (currentAxis.GetSingleMotionIOBit(Advantech_PCIE.MotionIOBit.LMT_N))
                    {
                        Trigger(ECode.NegLimit_Error, currentAxis.motor_Params.name);
                        break;
                    }
                    if (currentAxis.GetSingleMotionIOBit(Advantech_PCIE.MotionIOBit.LMT_P))
                    {
                        Trigger(ECode.PosLimit_Error, currentAxis.motor_Params.name);
                        break;
                    }
                }
            }
            return Task.CompletedTask;
        }

    }
}
