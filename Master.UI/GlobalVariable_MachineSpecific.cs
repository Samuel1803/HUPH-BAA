using ExceptionLib;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using System.IO;

namespace Master.UI
{

    /******************************************************************************
    *              MACHINE SPECIFIC GLOBAL VARIABLES CONFIGURATION                 
    *              [interlocks, variables, receipes]
    *******************************************************************************/

    //**devchange: change the variables according the machine
    public partial class UIGlobalVariable
    {

        #region  ROBOT VARIABLES
        public static bool g_RoboSafePos = false;
        public static bool g_RobotSeqRun = false;
        public static string g_RobotCmd = string.Empty;
        public static string g_RobotErrCmd = string.Empty;
        public static string g_RobotStatus = string.Empty;
        public static string g_RobotResult = string.Empty;
        public static string g_RobotSeqCmd = string.Empty;
        public static double g_RoboXValue;
        public static double g_RoboYValue;
        public static double g_RobotAngle;
        public static double g_RobotHValue;
        public static int g_RobotretryCount = 3;

        #endregion


        #region VISION VARIABLES
        public static string g_VisionCmd = string.Empty;
        public static string g_VisionStatus = string.Empty;
        public static string g_VisionResult = string.Empty;
        public static int g_VisionretryCount = 3;
        public static List<string> g_VisionObservation = new List<string>();

        #endregion

        #region  TOSSING SEQUENCE VARIABLES
        public static string g_TossingCmd = string.Empty;
        public static string g_TossingResult = string.Empty;
        #endregion

        #region RECEIPE SCREEN HELPERS and RECEIPE VARIABLES

        //Receipe
        //Pressing Module Conveyor 1
        public static double[] Receipe_Pressing_Z1 = new double[2];
        public static double[] Receipe_Pressing_Z1Vel = new double[2];
        public static double[] Receipe_Pressing_Z1Acc = new double[2];
        public static double[] Receipe_Pressing_Z1DeAcc = new double[2];
        //Pressing Module Conveyor 2
        public static double[] Receipe_Pressing_Z2 = new double[2];
        public static double[] Receipe_Pressing_Z2Vel = new double[2];
        public static double[] Receipe_Pressing_Z2Acc = new double[2];
        public static double[] Receipe_Pressing_Z2DeAcc = new double[2];

        //Inspection Module
        public static double[] Receipe_Inspection_X = new double[9];
        public static double[] Receipe_Inspection_XVel = new double[9];
        public static double[] Receipe_Inspection_XAcc = new double[9];
        public static double[] Receipe_Inspection_XDeAcc = new double[9];
        public static double[] Receipe_Inspection_Y = new double[9];
        public static double[] Receipe_Inspection_YVel = new double[9];
        public static double[] Receipe_Inspection_YAcc = new double[9];
        public static double[] Receipe_Inspection_YDeAcc = new double[9];

        //XTH Gantry
        public static double[] Receipe_XTH = new double[15];
        public static double[] Receipe_XTHVel = new double[15];
        public static double[] Receipe_XTHAcc = new double[15];
        public static double[] Receipe_XTHDeAcc = new double[15];

        //Shuttling
        public static double[] Receipe_Shuttling = new double[15];
        public static double[] Receipe_ShuttlingVel = new double[15];
        public static double[] Receipe_ShuttlingAcc = new double[15];
        public static double[] Receipe_ShuttlingDeAcc = new double[15];

        //Peel Off Module
        public static double[] Receipe_PeelOff = new double[15];
        public static double[] Receipe_PeelOffVel = new double[15];
        public static double[] Receipe_PeelOffAcc = new double[15];
        public static double[] Receipe_PeelOffDeAcc = new double[15];

        public static double Recipe_RoboSpeed;
        public static double Recipe_RoboPickDelay;
        public static double Recipe_RoboplaceDelay;

        public static DataTable LoadCsvData(string filePath)
        {
            string[] csvLines;
            DataTable dataTable = new DataTable();
            try
            {
                if (File.Exists(filePath))
                {
                    csvLines = File.ReadAllLines(filePath);

                    if (csvLines.Length > 0)
                    {
                        //Add columns to DataTable
                        string[] headers = csvLines[0].Split(',');
                        headers = headers.Take(5).ToArray();
                        //string toremove = headers[0];
                        //headers = headers.Where(x => x != toremove).ToArray();
                        foreach (string header in headers)
                        {
                            dataTable.Columns.Add(header);
                        }

                        //Add rows to DataTable
                        for (int i = 1; i < csvLines.Length; i++)
                        {
                            string[] data = csvLines[i].Split(',');
                            data = data.Take(5).ToArray();
                            //string elementToRemove = data[1];
                            //data = data.Where(x => x != elementToRemove).ToArray();
                            dataTable.Rows.Add(data);
                        }
                    }
                }
                else
                {
                    MessageBox.Show("Recipe Param File is missing", "Recipe Group Manager Software", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "GlobalVariable", "", ex.Message, ex.ToString());
            }
            return dataTable;
        }
        public static void LoadReceipe()
        {
            try
            {
                DataTable dataTable = new DataTable();
                dataTable = HelperClassLib.GetDataFromHelper.GetDataFromCSV(Environment.CurrentDirectory + @"\Data\Pressing_Conveyor1Receipe_Param.csv");
                LoadReceipeTables(dataTable, "Pressing_Conveyor1");
                dataTable = HelperClassLib.GetDataFromHelper.GetDataFromCSV(Environment.CurrentDirectory + @"\Data\Pressing_Conveyor2Receipe_Param.csv");
                LoadReceipeTables(dataTable, "Pressing_Conveyor2");
                dataTable = HelperClassLib.GetDataFromHelper.GetDataFromCSV(Environment.CurrentDirectory + @"\Data\InspectionModuleReceipe_Param.csv");
                LoadReceipeTables(dataTable, "INSPECTIONMODULE");
                dataTable = HelperClassLib.GetDataFromHelper.GetDataFromCSV(Environment.CurrentDirectory + @"\Data\XTHGantryReceipe_Param.csv");
                LoadReceipeTables(dataTable, "XTHGANTRY");
                dataTable = HelperClassLib.GetDataFromHelper.GetDataFromCSV(Environment.CurrentDirectory + @"\Data\ShuttlingModuleReceipe_Param.csv");
                LoadReceipeTables(dataTable, "ShuttlingModule");
                dataTable = HelperClassLib.GetDataFromHelper.GetDataFromCSV(Environment.CurrentDirectory + @"\Data\PeelOffModuleReceipe_Param.csv");
                LoadReceipeTables(dataTable, "PeelOffModule");
                dataTable = HelperClassLib.GetDataFromHelper.GetDataFromCSV(Environment.CurrentDirectory + @"\Data\RoboReceipe_Param.csv");
                LoadReceipeTables(dataTable, "ROBOT");
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "GlobalVariable", "", ex.Message, ex.ToString());
            }
        }
        public static void LoadReceipeTables(DataTable dt, string Gantry)
        {
            try
            {
                if (Gantry.ToUpper() == "ROBOT")
                {
                    Recipe_RoboSpeed = Convert.ToDouble(dt.Rows[0][1].ToString());
                    Recipe_RoboPickDelay = Convert.ToDouble(dt.Rows[1][1].ToString());
                    Recipe_RoboplaceDelay = Convert.ToDouble(dt.Rows[2][1].ToString());
                }
                else
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        if (Gantry.ToUpper() == "PRESSING_CONVEYOR2")
                        {
                            Receipe_Pressing_Z1[i] = Convert.ToDouble(dt.Rows[i]["Z"].ToString());

                            Receipe_Pressing_Z1Vel[i] = Convert.ToDouble(dt.Rows[i][10].ToString());
                            Receipe_Pressing_Z1Acc[i] = Convert.ToDouble(dt.Rows[i][11].ToString());
                            Receipe_Pressing_Z1DeAcc[i] = Convert.ToDouble(dt.Rows[i][12].ToString());
                        }
                        else if (Gantry.ToUpper() == "PRESSING_CONVEYOR2")
                        {
                            Receipe_Pressing_Z2[i] = Convert.ToDouble(dt.Rows[i]["Z"].ToString());

                            Receipe_Pressing_Z2Vel[i] = Convert.ToDouble(dt.Rows[i][10].ToString());
                            Receipe_Pressing_Z2Acc[i] = Convert.ToDouble(dt.Rows[i][11].ToString());
                            Receipe_Pressing_Z2DeAcc[i] = Convert.ToDouble(dt.Rows[i][12].ToString());
                        }
                        else if (Gantry.ToUpper() == "INSPECTIONMODULE")
                        {
                            Receipe_Inspection_X[i] = Convert.ToDouble(dt.Rows[i]["X"].ToString());
                            Receipe_Inspection_Y[i] = Convert.ToDouble(dt.Rows[i]["Y"].ToString());

                            Receipe_Inspection_XVel[i] = Convert.ToDouble(dt.Rows[i][2].ToString());
                            Receipe_Inspection_XAcc[i] = Convert.ToDouble(dt.Rows[i][3].ToString());
                            Receipe_Inspection_XDeAcc[i] = Convert.ToDouble(dt.Rows[i][4].ToString());

                            Receipe_Inspection_YVel[i] = Convert.ToDouble(dt.Rows[i][6].ToString());
                            Receipe_Inspection_YAcc[i] = Convert.ToDouble(dt.Rows[i][7].ToString());
                            Receipe_Inspection_YDeAcc[i] = Convert.ToDouble(dt.Rows[i][8].ToString());
                        }
                        else if (Gantry.ToUpper() == "XTHGANTRY")
                        {
                            Receipe_XTH[i] = Convert.ToDouble(dt.Rows[i]["X"].ToString());

                            Receipe_XTHVel[i] = Convert.ToDouble(dt.Rows[i][2].ToString());
                            Receipe_XTHAcc[i] = Convert.ToDouble(dt.Rows[i][3].ToString());
                            Receipe_XTHDeAcc[i] = Convert.ToDouble(dt.Rows[i][4].ToString());
                        }
                        else if (Gantry.ToUpper() == "SHUTTLINGMODULE")
                        {
                            Receipe_Shuttling[i] = Convert.ToDouble(dt.Rows[i]["Y"].ToString());

                            Receipe_ShuttlingVel[i] = Convert.ToDouble(dt.Rows[i][2].ToString());
                            Receipe_ShuttlingAcc[i] = Convert.ToDouble(dt.Rows[i][3].ToString());
                            Receipe_ShuttlingDeAcc[i] = Convert.ToDouble(dt.Rows[i][4].ToString());
                        }
                        else if (Gantry.ToUpper() == "PEELOFFMODULE")
                        {
                            Receipe_PeelOff[i] = Convert.ToDouble(dt.Rows[i]["Z"].ToString());

                            Receipe_PeelOffVel[i] = Convert.ToDouble(dt.Rows[i][2].ToString());
                            Receipe_PeelOffAcc[i] = Convert.ToDouble(dt.Rows[i][3].ToString());
                            Receipe_PeelOffDeAcc[i] = Convert.ToDouble(dt.Rows[i][4].ToString());
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "GlobalVariable", "", ex.Message, ex.ToString());
            }
        }
        #endregion
    }
}
