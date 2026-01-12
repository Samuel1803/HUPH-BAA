using ExceptionLib;
using Master.Configuration;
using Master.Monitor;
using Master.SequenceHandler;
using Master.SharedUtilities;
using System;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Master.Scheduler;
using Master.Repository;
using Master.AlarmHandler;
namespace Master.UI
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            bool isNewInstance;
           
            using (Mutex mutex = new Mutex(true, "MyUniqueAppMutexName1", out isNewInstance))
            {
                ErrorManage errorManage = new ErrorManage();
                
                if (isNewInstance)
                {                    
                    Application.EnableVisualStyles();

                    //ALARM ERROR HANDLER
                    CommonAlarmHandler.OnErrorRaised += AlarmHelper.HandleGlobalError;

                    //LOADING INITIAL CONFIGS
                    //**devchange: change machine details: \Data\Config.txt
                    UIHelper.LoadMachineDetails();
                    AlarmHelper.LoadAlarmCode();

                    if (UIGlobalVariable.IsCSVSource)
                    {
                        GlobalClass.DataAccess = new CsvDataAccess(UIGlobalVariable.csvFilePath);
                    }
                    else
                    {
                        GlobalClass.DataAccess = new SQLDataAccess(UIGlobalVariable.SQLConnectionString);
                    }

                    ConfigGlobalClass.DIDO.LoadConfig();
                    ConfigGlobalClass.DIDO.Card_Init();
                    ConfigGlobalClass.DIDO.AxisLoad();

                    //**devchange: decide to connect all objects 
                    ObjectList.ConnectAllObj();
                    UIGlobalVariable.Update_Settings();

                    ServoObjects.LoadServos();
                    StepperObjects.LoadSteppersFromXml();


                    //Task.Run(ScheduleJobs.Schedule);    //schedule a file deletion job

                    Application.SetCompatibleTextRenderingDefault(false);

                    

                     Application.Run(new Login("User Login"));
                }
                else
                {
                    MessageBox.Show("Application is already running.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

    }
}
