using ExceptionLib;
using HelperClassLib;
using Master.SharedUtilities;
using Program;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Windows.Forms;
using System.Xml;

namespace Master.Configuration
{
    public static class ConfigGlobalClass
    {
        public static DIDO DIDO = new DIDO();

        public static Advantech_PCIE ComObj = new Advantech_PCIE(0, 0, "ComObj");

        public static int InputPortCfg = 0;
        public static int OutputPortCfg = 0;

        public static List<IOParam> lstInputConfig = new List<IOParam>();
        public static List<IOParam> lstOutputConfig = new List<IOParam>();
        public static List<IOParam> lstAnalogIntputConfig = new List<IOParam>();

        public static List<AxisParam> g_lstAxisConfig = new List<AxisParam>();

        public static List<RobotInputs> lst_RobotInput = new List<RobotInputs>();
        public static List<RobotOutputs> lst_RobotOutput = new List<RobotOutputs>();

        // Here Array Count  need to pass based on the Input Count for Both DI and DO
        public static bool[] DI;
        public static bool[] DO;
        public static double[] AI;

        //**devchange: Use g_DOChanNum and g_DIChanNum to calculate OutputPortCfg and InputPortCfg:
        public static uint g_DOChanNum = 0;
        public static uint g_DIChanNum = 0;

        public static string[] Analog_Input_Names;
    }
}
