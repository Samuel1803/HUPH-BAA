using System;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Master.Monitor
{
    public abstract class MonitorBase : IMonitor
    {
        private CancellationTokenSource _cts;
        protected int Step = 0;
        protected bool HasError = false;
        protected virtual int IntervalMs => 10;

        public void Start()
        {
            _cts = new CancellationTokenSource();

            Task.Run(() => MonitorLoop(_cts.Token));
        }

        public void Stop()
        {
            _cts?.Cancel();
        }

        private async Task MonitorLoop(CancellationToken token)
        {
            while (!token.IsCancellationRequested)
            {
                try
                {
                    await ExecuteStep();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
                await Task.Delay(IntervalMs, token);
            }
        }

        protected abstract Task ExecuteStep();
    }
}

