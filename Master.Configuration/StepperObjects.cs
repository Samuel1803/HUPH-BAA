using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System.Xml.Linq;

namespace Master.Configuration
{
    public static class StepperObjects
    {
        public static Dictionary<Steppers, StepperWrapper> StepperMotorObj = new Dictionary<Steppers, StepperWrapper>();
        

        static StepperObjects()
        {
            LoadSteppersFromXml();
        }

        public static void LoadSteppersFromXml()
        {
            var doc = XDocument.Load(Path.Combine(Application.StartupPath, "Data", "Steppers.xml"));
            var stepXml = doc.Descendants("Stepper").ToList();
           
            if (stepXml.Count != Enum.GetNames(typeof(Steppers)).Length)
            {
                MessageBox.Show("Total Number of Stepper in XML does not match StepperEnum.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            foreach (var convEnum in Enum.GetValues(typeof(Steppers)).Cast<Steppers>())
            {
                string convStepName = convEnum.ToString();

                // Find the matching XML element by MotorName
                var elem = stepXml.FirstOrDefault(x =>
                    string.Equals(x.Attribute("MotorName")?.Value.Trim(), convStepName, StringComparison.OrdinalIgnoreCase));

                if (elem == null)
                {
                    // Optional: handle missing config
                    Console.WriteLine($"Config for {convStepName} not found in XML.");
                    continue;
                }

                try
                {
                    string MotorName = elem.Attribute("MotorName").Value;
                    bool isAxisEnabled = Boolean.Parse(elem.Attribute("AxisEnabled").Value);
                    if (isAxisEnabled)
                    {
                        var axisParam = ConfigGlobalClass.g_lstAxisConfig.Where(x => x.sAxisName == MotorName).FirstOrDefault();
                        StepperMotorObj[convEnum] = new StepperWrapper(MotorName, isAxisEnabled, axisParam.iCardNo, axisParam.iAxisNo, axisParam.pitch
                            , axisParam.pulse_mm, axisParam.PPR, axisParam.Acc, axisParam.DeAcc, axisParam.HomingSpeed, -1, -1, -1, -1);
                    }
                    else
                    {
                        var ioParam = IO_Stepper_Config.conveyorSteppers.Where(x => x.Name == MotorName).FirstOrDefault();
                        StepperMotorObj[convEnum] = new StepperWrapper(MotorName, isAxisEnabled, -1, -1, -1
                            , -1, -1, -1, -1, -1, ioParam.ForwardCommand, ioParam.ReverseCommand, ioParam.AlarmResetCommand, ioParam.AlarmSignal);
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error parsing config for {convStepName}: {ex.Message}");
                    MessageBox.Show($"Error parsing config for {convStepName}: {ex.Message}");
                }
            }
        }
    }
}
