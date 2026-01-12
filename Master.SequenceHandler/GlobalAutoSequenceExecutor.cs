using ExceptionLib;
using HelperClassLib;
using Master.AlarmHandler;
using Master.AutoSequences;
using Master.SharedUtilities;
using Master.UI.Library;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Master.SequenceHandler
{
    public static class GlobalAutoSequenceExecutor
    {
        private static System.Threading.Timer _timer;
        private static readonly object _lock = new object();
        private static List<Func<Task>> _methodsToRun;
        private static bool _isRunning = false;
        private static CancellationTokenSource _cts;
        private static bool bhomeseq_running = false;
        private static bool bautoseq_running = false;

        public static event Action OnMachineStatusChanged;

        static GlobalAutoSequenceExecutor()
        {
            AlarmHelper.OnAlarmTriggered += AlarmHelper_OnAlarmTriggered;
        }

        public static void SetMethods(params Func<Task>[] methods)
        {
            lock (_lock)
            {
                _methodsToRun = methods.ToList();
            }
        }

        public async static void Start()
        {
            if (GlobalClass.g_lstAlarmInfo.Any(a => a.alarmHappen))
            {
                MessageBox.Show("Machine in Alarm State. Clear Alarms then Start the Sequence", " Unable to start Auto sequence ! ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (!GlobalClass.b_gHomingDone)
            {
                MessageBox.Show(" Make sure homing is done properly ", " Unable to start Auto sequence ! ", MessageBoxButtons.OK, MessageBoxIcon.Error);

                return;
            }

            if (GlobalClass.current_MCStatus == MachineStatus.Pause)
            {
                DialogResult resumeResult = DialogResult.No;

                Application.OpenForms[0].Invoke((MethodInvoker)delegate
                {
                    resumeResult = MessageBox.Show($"Do you want to resume the auto sequence process in {GlobalClass.g_bMachineMode.ToString()} mode.", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                });

                if (resumeResult == DialogResult.No)
                {
                    return;
                }

                Resume();
                
                return;
            }

            if (bautoseq_running)
            {
                MessageBox.Show("Sequence is already running", " Unable to start Auto sequence ! ", MessageBoxButtons.OK, MessageBoxIcon.Error);

                return;
            }

            DialogResult startResult = DialogResult.No;

            Application.OpenForms[0].Invoke((MethodInvoker)delegate
            {
                startResult = MessageBox.Show($"Do you want to start the auto sequence process in {GlobalClass.g_bMachineMode.ToString()} mode.", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
            });

            if (startResult == DialogResult.No)
            {
                return;
            }

            if (_cts == null)
            {
                _cts = new CancellationTokenSource();
            }

            bautoseq_running = true;

            GlobalClass.current_MCStatus = MachineStatus.Running;
            RaiseMachineStatusChanged();

            await AutoSequence.RunSequence(_cts);

            Logger.WriteLogasTask(Logger.LogType.RunningLog, "Start", "", "Auto Sequence Started", "");
        }

        public static void Stop()
        {
            GlobalClass.b_gHomingDone = false;

            if(GlobalClass.current_MCStatus != MachineStatus.Alarm)
            {
                GlobalClass.current_MCStatus = MachineStatus.Stop;
                RaiseMachineStatusChanged();
            }
            
            if (bautoseq_running)
            {
                if (_cts != null)
                {
                    try
                    {
                        _cts?.Cancel();
                        _cts?.Dispose();
                        _cts = null;
                    }
                    catch (Exception)
                    {
                    }
                }
                GlobalClass.PauseEvent.Dispose();  // Dispose the event
                GlobalClass.PauseEvent = new ManualResetEvent(true); // Or reset it for reuse

                bautoseq_running = false;
                Logger.WriteLogasTask(Logger.LogType.RunningLog, "Stop", "", "Auto Sequence Stopped", "");
            }
            if (bhomeseq_running)
            {
                GlobalClass.g_HomingStopped = true;
                bhomeseq_running = false;
                GlobalClass.PauseHomingEvent.Dispose();  // Dispose the event
                GlobalClass.PauseHomingEvent = new ManualResetEvent(true); // Or reset it for reuse
                Logger.WriteLogasTask(Logger.LogType.RunningLog, "Stop", "", "Homing Sequence Stopped", "");
            }
        }

        public static void Pause()
        {
            bautoseq_running = false;
            GlobalClass.current_MCStatus = MachineStatus.Pause;
            RaiseMachineStatusChanged();
            GlobalClass.PauseEvent.Reset(); // Pause all threads
            Logger.WriteLogasTask(Logger.LogType.RunningLog, "Pause", "", "Auto Sequence Paused", "");
        }



        public static void Resume()
        {
            GlobalClass.current_MCStatus = MachineStatus.Running;
            RaiseMachineStatusChanged();
            GlobalClass.PauseEvent.Set(); // Resume all threads
            Logger.WriteLogasTask(Logger.LogType.RunningLog, "Resume", "", "Auto Sequence Resumed", "");
        }

        public async static Task Homing()
        {
            bhomeseq_running = true;

            GlobalClass.g_HomingStopped = false;
            
            GlobalClass.current_MCStatus = MachineStatus.Homing;
            RaiseMachineStatusChanged();
            //**devchange:comment this and uncomment line below this after connecting to machine
            //await Task.Delay(5000);
            GlobalClass.b_gHomingDone = false;
            await HomingSequence.StartHomingSequence();
            if (GlobalClass.g_HomingStopped)
            {
                MessageBox.Show("Homing Process Stopped", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            bhomeseq_running = false;
            MessageBox.Show("Homing Process Completed", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
 #region Running Log
            Logger.WriteLogasTask(Logger.LogType.Running, "Homing", "OverAll Homing", "Homing Process Completed", "");
            #endregion
            GlobalClass.current_MCStatus = MachineStatus.Idle;
            RaiseMachineStatusChanged();
        }

        public static void Reset()
        {
            GlobalClass.g_bAlarm = false;
            AlarmHelper.ResetAllAlarms();
            if (GlobalClass.current_MCStatus == MachineStatus.Alarm ||
                GlobalClass.current_MCStatus == MachineStatus.Stop)
            {
                GlobalClass.current_MCStatus = MachineStatus.Idle;
                RaiseMachineStatusChanged();
            }
            Logger.WriteLogasTask(Logger.LogType.RunningLog, "Reset", "", "Reset Pressed", "");
        }

        private static void RaiseMachineStatusChanged()
        {
            OnMachineStatusChanged?.Invoke();
        }

        private static void AlarmHelper_OnAlarmTriggered(object sender, AlarmTriggeredEventArgs e)
        {
            if (GlobalClass.current_MCStatus != MachineStatus.Alarm)
            {
                GlobalClass.current_MCStatus = MachineStatus.Alarm;
                RaiseMachineStatusChanged();
            }

            if (e.Ecode == ECode.Emg_Pressed_Error)
            {
                Stop();
            }
            else
            {
                Pause();
            }
        }
    }
}
