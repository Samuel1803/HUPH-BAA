using Master.SharedUtilities;
using Program;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System.Xml.Linq;
using static Program.Advantech_PCIE;

namespace Master.Configuration
{
    public static class ServoObjects
    {
        public static Dictionary<Servos, Advantech_PCIE> ServoMotorObj = new Dictionary<Servos, Advantech_PCIE>();
        

        static ServoObjects()
        {
            LoadServos();
        }

        public static void LoadServos()
        {
            var doc = XDocument.Load(Path.Combine(Application.StartupPath, "Data", "Servos.xml"));
            var servoChilds = doc.Descendants("Servo").ToList();
            if (servoChilds.Count != Enum.GetNames(typeof(Servos)).Length)
            {
                MessageBox.Show("Total Number of Servos in configuration does not match Servo Enum.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            foreach (var servoEnum in Enum.GetValues(typeof(Servos)).Cast<Servos>())
            {
                string servoEnumName = servoEnum.ToString();

                // Find the matching XML element by MotorName
                var elem = servoChilds.FirstOrDefault(x =>
                    string.Equals(x.Attribute("MotorName")?.Value.Trim(), servoEnumName, StringComparison.OrdinalIgnoreCase));

                if (elem == null)
                {
                    // Optional: handle missing config
                    Console.WriteLine($"Config for {servoEnumName} not found in XML.");
                    continue;
                }

                try
                {
                    string MotorName = elem.Attribute("MotorName").Value;
                    var axisParam = ConfigGlobalClass.g_lstAxisConfig.Where(x => x.sAxisName == MotorName).FirstOrDefault();
                    ServoMotorObj[servoEnum] = new Advantech_PCIE(0, axisParam.iAxisNo, MotorName, axisParam.pulse_mm, GlobalClass.axisErrorCodes) { Type = MotorType.Servo };
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error parsing config for {servoEnumName}: {ex.Message}");
                    MessageBox.Show($"Error parsing config for {servoEnumName}: {ex.Message}");
                }
            }
        }
    }
}