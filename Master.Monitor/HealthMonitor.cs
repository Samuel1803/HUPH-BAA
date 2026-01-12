using HelperClassLib;
using Master.SharedUtilities;
using System;
using System.Diagnostics;
using System.Threading.Tasks;

namespace Master.Monitor
{
    public class HealthMonitor : MonitorBase
    {
        private double _lastRuntimeSeconds = 0;
        private double _lastDowntimeSeconds = 0;
        private double _lastIdleTimeSeconds = 0;

        private readonly Stopwatch _runtimeStopwatch = new Stopwatch();
        private readonly Stopwatch _downtimeStopwatch = new Stopwatch();
        private readonly Stopwatch _idleStopwatch = new Stopwatch();

        private DateTime _runtimeStartTime;
        private DateTime _downtimeStartTime;
        private DateTime _idleStartTime;

        protected override async Task ExecuteStep()
        {
            if ((GlobalClass.current_MCStatus == MachineStatus.Running ||
                GlobalClass.current_MCStatus == MachineStatus.Homing)
                 && !_runtimeStopwatch.IsRunning)
            {
                StopAllStatusTimers();
                StartRuntimeTracking();
            }
            else if (GlobalClass.current_MCStatus == MachineStatus.Alarm
                && !_downtimeStopwatch.IsRunning)
            {
                StopAllStatusTimers();
                StartDowntimeTracking();
            }
            else if ((GlobalClass.current_MCStatus == MachineStatus.Idle ||
                    GlobalClass.current_MCStatus == MachineStatus.Pause ||
                    GlobalClass.current_MCStatus == MachineStatus.Stop ||
                    GlobalClass.current_MCStatus == MachineStatus.Waiting) && !_idleStopwatch.IsRunning)
            {
                StopAllStatusTimers();
                StartIdleTracking();
            }

            // Runtime
            if (_runtimeStopwatch != null && _runtimeStopwatch.IsRunning)
            {
                double currentSeconds = _runtimeStopwatch.Elapsed.TotalSeconds;
                double deltaSeconds = currentSeconds - _lastRuntimeSeconds;

                if (deltaSeconds > 0)
                    GlobalClass.Health.Runtime += (decimal)(deltaSeconds / 3600); // Convert to hours

                _lastRuntimeSeconds = currentSeconds;
            }

            // Downtime
            if (_downtimeStopwatch != null && _downtimeStopwatch.IsRunning)
            {
                double currentSeconds = _downtimeStopwatch.Elapsed.TotalSeconds;
                double deltaSeconds = currentSeconds - _lastDowntimeSeconds;

                if (deltaSeconds > 0)
                    GlobalClass.Health.Downtime += (decimal)(deltaSeconds / 3600);

                _lastDowntimeSeconds = currentSeconds;
            }

            // Idletime
            if (_idleStopwatch != null && _idleStopwatch.IsRunning)
            {
                double currentSeconds = _idleStopwatch.Elapsed.TotalSeconds;
                double deltaSeconds = currentSeconds - _lastIdleTimeSeconds;

                if (deltaSeconds > 0)
                    GlobalClass.Health.Idletime += (decimal)(deltaSeconds / 3600);

                _lastIdleTimeSeconds = currentSeconds;
            }

            var currentShift = SqlUtility.GetCurrentShift();
            if (GlobalClass.CurrentShift != currentShift)
            {
                StopAllStatusTimers();
                GlobalClass.CurrentShift = currentShift;
                //SQLHelper.GetInstance().GetLiveOEEValuesAndCurrentShift();
                // Runtime
                if (_runtimeStopwatch != null && _runtimeStopwatch.IsRunning)
                {
                    StartRuntimeTracking();
                }

                // Downtime
                if (_downtimeStopwatch != null && _downtimeStopwatch.IsRunning)
                {
                    StartDowntimeTracking();
                }

                // Idletime
                if (_idleStopwatch != null && _idleStopwatch.IsRunning)
                {
                    StartIdleTracking();
                }
            }
        }

        // Runtime
        private void StartRuntimeTracking()
        {
            try
            {
                if (_runtimeStopwatch.IsRunning) return;

                _runtimeStopwatch.Restart(); // Automatically resets and starts
                _runtimeStartTime = DateTime.Now;
            }
            catch (Exception ex)
            {

            }
        }

        private void StopRuntimeTracking()
        {
            try
            {
                if (!_runtimeStopwatch.IsRunning) return;
                _runtimeStopwatch.Stop();
                DateTime endTime = DateTime.Now;
                TimeSpan duration = _runtimeStopwatch.Elapsed;
            }
            catch (Exception ex)
            {

            }
        }

        // Idletime
        private void StartIdleTracking()
        {
            try
            {
                if (_idleStopwatch.IsRunning) return;

                _idleStopwatch.Restart();
                _idleStartTime = DateTime.Now;
            }
            catch (Exception ex)
            {
            }
        }

        private void StopIdleTracking()
        {
            try
            {
                if (!_idleStopwatch.IsRunning) return;
                _idleStopwatch.Stop();
                DateTime endTime = DateTime.Now;
                TimeSpan duration = _idleStopwatch.Elapsed;
            }
            catch (Exception ex)
            {

            }
        }

        // Downtime
        private void StartDowntimeTracking()
        {
            try
            {
                if (_downtimeStopwatch.IsRunning) return;
                _downtimeStopwatch.Restart();
                _downtimeStartTime = DateTime.Now;
            }
            catch (Exception ex)
            {

            }
        }

        private void StopDowntimeTracking()
        {
            try
            {
                if (!_downtimeStopwatch.IsRunning) return;
                _downtimeStopwatch.Stop();
                DateTime endTime = DateTime.Now;
                TimeSpan duration = _downtimeStopwatch.Elapsed;
            }
            catch (Exception ex)
            {

            }
        }

        private void StopAllStatusTimers()
        {
            StopRuntimeTracking();
            StopDowntimeTracking();
            StopIdleTracking();
        }
    }
}
