using CardDLL;
using ExceptionLib;
using HCCard;
using Master.SharedUtilities;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace Master.Configuration
{
    //Class created for whole Digital Input and Output module
    public class DIDO
    {
        public static List<IInput> g_lstInput = new List<IInput>();
        public static List<IOutput> g_lstOutput = new List<IOutput>();

        public static List<HCAxis> g_lstAXIS = new List<HCAxis>();
        public static List<IAxis> g_lstIAxis = new List<IAxis>();
        

        /// <summary>
        /// Load the IO and Axis Configuration from File to the List.
        /// Load the IO parameter from Config.csv file and check the list with the Enum's declared
        /// </summary>
        /// <returns>Returns bool</returns>                
        public bool LoadConfig()
        {
            try
            {
                AxisLoad();
                List<string[]> ls = new List<string[]>();
                using (StreamReader sr = new StreamReader(Environment.CurrentDirectory + @"\Data\Config.csv", System.Text.Encoding.UTF8))
                {
                    string line = string.Empty;
                    while (!sr.EndOfStream)
                    {
                        line = sr.ReadLine();
                        if (line != null && line.Length > 0)
                        {
                            ls.Add(line.Split(','));
                        }
                    }
                }
                List<IOParam> inputTempList = new List<IOParam>();
                List<IOParam> outputTempList = new List<IOParam>();
                List<IOParam> analoginputTempList = new List<IOParam>();


                ConfigGlobalClass.lstInputConfig.Clear();
                ConfigGlobalClass.lstOutputConfig.Clear();
                ConfigGlobalClass.lstAnalogIntputConfig.Clear();


                for (int i = 1; i < ls.Count; i++)
                {
                    if (ls[i].Length >= 6)
                    {
                        if (ls[i][1].ToUpper().ToString() == "INPUT")
                        {
                            IOParam input = new IOParam();
                            input.iCardNo = Convert.ToInt16(ls[i][2]);
                            input.iExCardNo = Convert.ToInt16(ls[i][3]);
                            input.iBitNo = Convert.ToInt16(ls[i][4]);
                            input.sBitName = ls[i][5];
                            if (ls[i].Length >= 7)
                                input.sComment = ls[i][6];

                            inputTempList.Add(input);
                        }

                        if (ls[i][1].ToUpper().ToString() == "OUTPUT")
                        {
                            IOParam output = new IOParam();
                            output.iCardNo = Convert.ToInt16(ls[i][2]);
                            output.iExCardNo = Convert.ToInt16(ls[i][3]);
                            output.iBitNo = Convert.ToInt16(ls[i][4]);
                            output.sBitName = ls[i][5];
                            if (ls[i].Length >= 7)
                                output.sComment = ls[i][6];
                            // Safe boolean conversion: default to false if empty or missing
                            if (ls[i].Length >= 8 && !string.IsNullOrWhiteSpace(ls[i][7]))
                                output.enable = Convert.ToBoolean(ls[i][7]);
                            else
                                output.enable = true;

                            outputTempList.Add(output);
                        }

                        if (ls[i][1].ToUpper().ToString() == "ANALOG_INPUT")
                        {
                            IOParam ANALOG_INPUT = new IOParam();
                            ANALOG_INPUT.iCardNo = Convert.ToInt16(ls[i][2]);
                            ANALOG_INPUT.iExCardNo = Convert.ToInt16(ls[i][3]);
                            ANALOG_INPUT.iBitNo = Convert.ToInt16(ls[i][4]);
                            ANALOG_INPUT.sBitName = ls[i][5];
                            if (ls[i].Length >= 7)
                                ANALOG_INPUT.sComment = ls[i][6];

                            analoginputTempList.Add(ANALOG_INPUT);
                        }
                    }
                }

                #region Reorder by project enumeration definition total_IO and total Axis
                bool bFind = false;
                string sLackMsg = "";
                sLackMsg = "";
                ConfigGlobalClass.lstInputConfig.Clear();
                try 
                {
                    for (int i = 0; i < ((int)EInput.End); i++)
                    {
                        bFind = false;
                        for (int j = 0; j < inputTempList.Count; j++)
                        {
                            string testi = (EInput.Start + i + 1).ToString();
                            if (inputTempList[j].sBitName == (EInput.Start + i + 1).ToString())
                            {
                                ConfigGlobalClass.lstInputConfig.Add(inputTempList[j]);
                                bFind = true;
                                break;
                            }
                        }
                        
                        if (!bFind)
                        {
                            sLackMsg += (EInput.Start + i + 1).ToString() + "\n";
                        }
                    }
                }
                catch(Exception ex)
                {

                }
               


                var data = (int)EInput.End;
                var data1 = ConfigGlobalClass.lstInputConfig.Count;
                if (ConfigGlobalClass.lstInputConfig.Count < ((int)EInput.End))
                {
                    Logger.WriteLog(Logger.LogType.Error, "DIO", "", "Input Mismatch", "Total Number of Inputs doesn't match to Specified Inputs   \n" + sLackMsg);
                    MessageBox.Show("Total Number of Inputs doesn't match to Specified Inputs");
                    return false;
                }

                sLackMsg = "";
                ConfigGlobalClass.lstOutputConfig.Clear();
                for (int i = 0; i < ((int)EOutput.End); i++)
                {
                    bFind = false;
                    for (int j = 0; j < outputTempList.Count; j++)
                    {
                        if (outputTempList[j].sBitName == (EOutput.Start + i + 1).ToString())
                        {
                            ConfigGlobalClass.lstOutputConfig.Add(outputTempList[j]);
                            bFind = true;
                            break;
                        }
                    }
                    if (!bFind)
                    {
                        sLackMsg += (EOutput.Start + i + 1).ToString() + "\n";
                    }
                }
                if (ConfigGlobalClass.lstOutputConfig.Count < ((int)EOutput.End))
                {
                    Logger.WriteLog(Logger.LogType.Error, "DIO", "", "Output Mismatch", "Total Number of EOutput doesn't match to Specified Outputs  \n" + sLackMsg);
                    MessageBox.Show("Total Number of EOutput doesn't match to Specified Outputs");
                    return false;
                }
                sLackMsg = "";
                ConfigGlobalClass.lstAnalogIntputConfig.Clear();
                ConfigGlobalClass.Analog_Input_Names = new string[(int)Analog_Input.End];
                for (int i = 0; i < ((int)Analog_Input.End); i++)
                {
                    bFind = false;
                    for (int j = 0; j < analoginputTempList.Count; j++)
                    {
                        if (analoginputTempList[j].sBitName == (Analog_Input.Start + i + 1).ToString())
                        {
                            Console.WriteLine(analoginputTempList[j].sBitName + j);
                            ConfigGlobalClass.lstAnalogIntputConfig.Add(analoginputTempList[j]);
                            ConfigGlobalClass.Analog_Input_Names[j] = ConfigGlobalClass.lstAnalogIntputConfig[j].sBitName;
                            bFind = true;
                            break;
                        }
                    }
                    if (!bFind)
                    {
                        sLackMsg += (Analog_Input.Start + i + 1).ToString() + "\n";
                    }
                }


                if (ConfigGlobalClass.lstAnalogIntputConfig.Count < ((int)Analog_Input.End))
                {
                    Logger.WriteLog(Logger.LogType.Error, "AIO", "", "Analog_Input Mismatch", "Total Number of Analog_Input doesn't match to Specified Inputs  \n" + sLackMsg);
                    MessageBox.Show("Total Number of Analog_Input doesn't match to Specified Analog_Input");

                    return false;
                }
                #endregion


                ConfigGlobalClass.DI = new bool[ConfigGlobalClass.lstInputConfig.Count];
                ConfigGlobalClass.DO = new bool[ConfigGlobalClass.lstOutputConfig.Count];
                ConfigGlobalClass.AI = new double[ConfigGlobalClass.lstAnalogIntputConfig.Count];

                Logger.WriteLog(Logger.LogType.Info, "DIO", "", "Success", "Successfully Completed");
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "DIO", "", ex.Message, ex.ToString());
                return false;
            }
            return true;
        }

        /// <summary>
        /// Load the Axis parameter from MotorParam.csv file and check the list in Enum
        /// </summary>
        /// <returns>Returns bool</returns>
        public bool AxisLoad()
        {
            try
            {
                List<string[]> lsaxis = new List<string[]>();

                //using (StreamReader sr = new StreamReader(Environment.CurrentDirectory + @"\Data\Motor_Param.csv", System.Text.Encoding.UTF8))
                //{
                //    string line = string.Empty;
                //    while (!sr.EndOfStream)
                //    {
                //        line = sr.ReadLine();
                //        if (line != null && line.Length > 0)
                //        {
                //            lsaxis.Add(line.Split(','));
                //        }
                //    }
                //}

                lsaxis = XML.XML_Data_to_RowList(GlobalClass.Axis_Parameter_Setting_Path);


                List<AxisParam> axisTempList = new List<AxisParam>();

                for (int i = 0; i < lsaxis.Count; i++)
                {
                    // if (lsaxis[i][11].ToUpper().ToString() == "AXIS")
                    {
                        AxisParam axisParam = new AxisParam();
                        axisParam.iCardNo = Convert.ToInt16(lsaxis[i][0]);
                        axisParam.iAxisNo = Convert.ToInt16(lsaxis[i][1]);
                        axisParam.sAxisName = lsaxis[i][2];
                        axisParam.pitch = Convert.ToDouble(lsaxis[i][3]);
                        axisParam.pulse_mm = Convert.ToDouble(lsaxis[i][4]);
                        axisParam.PPR = Convert.ToDouble(lsaxis[i][5]);
                        axisParam.Acc = Convert.ToDouble(lsaxis[i][6]);
                        axisParam.DeAcc = Convert.ToDouble(lsaxis[i][7]);
                        // axisParam.AutoSpeed = Convert.ToDouble(lsaxis[i][8]);
                        //axisParam.ManualSpeed = Convert.ToDouble(lsaxis[i][8]);
                        axisParam.HomingSpeed = Convert.ToDouble(lsaxis[i][8]);
                        axisTempList.Add(axisParam);
                    }
                }

                bool bFind = false;
                string sLackMsg = "";

                ConfigGlobalClass.g_lstAxisConfig.Clear();
                for (int i = 0; i < ((int)EAxis.TotalAxis); i++)
                {
                    bFind = false;
                    for (int j = 0; j < axisTempList.Count; j++)
                    {
                        string test = (EAxis.Start + i + 1).ToString();
                        if (axisTempList[j].sAxisName == (EAxis.Start + i + 1).ToString())
                        {
                            ConfigGlobalClass.g_lstAxisConfig.Add(axisTempList[j]);
                            bFind = true;
                            break;
                        }
                    }
                    if (bFind)
                    {
                        sLackMsg += (EAxis.Start + i + 1).ToString() + "\n";
                    }
                }

                if (ConfigGlobalClass.g_lstAxisConfig.Count < ((int)EAxis.TotalAxis))
                {
                    Logger.WriteLog(Logger.LogType.AlarmError, "DIO", "", "Axis Mismatch", "Check Axis Connection no.of Axis mismatch \n" + sLackMsg);
                    MessageBox.Show("Axis Mismatch: Check Axis Connection no.of Axis mismatch");
                    return false;
                }
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "DIO", "", ex.Message, ex.ToString());
                return false;
            }
            return true;
        }

        /// <summary>
        /// To perform the specified operation for all the components either On/Off or Open/Close
        /// </summary>
        /// <param name="value">True/False to perform the required operation</param>
        /// <param name="OpNum">Pass the required enum value</param>
        /// <returns>Returns bool</returns>
        public bool WriteOPS(bool value, int OpNum)
        {
            try
            {
                int val = 0;
                int port = ((int)ConfigGlobalClass.ComObj.DOChanNum / 8) - ConfigGlobalClass.OutputPortCfg;
                bool process = false;

                if (value)
                {
                    val = 2;

                    process = ConfigGlobalClass.ComObj.Write_DO(val, (ushort)(port * 8 + OpNum));

                    Task.Run(() => Logger.WriteLog(Logger.LogType.Running, "DIO", "", "Success", "Write_DO method true value success"));
                    return process;
                }
                else
                {
                    val = 1;

                    process = ConfigGlobalClass.ComObj.Write_DO(val, (ushort)(port * 8 + OpNum));
                    Task.Run(() => Logger.WriteLog(Logger.LogType.Running, "DIO", "", "Success", "Write_DO method false value success"));
                    return process;
                }
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "DIO", "", ex.Message, ex.ToString());
                return false;
            }
        }


        public bool[] ReadDI()
        {
            return ConfigGlobalClass.ComObj.DI_RefreshValue(ConfigGlobalClass.DI.Length, ConfigGlobalClass.InputPortCfg);
        }


        #region Only use this block when using Innovance Motion Card

        /// <summary>
        ///GlobClass input list
        /// </summary>       
        /// <summary>
        /// For instantiated axes, use this list to use the axis in programming // If you use other cards, temporarily modify the types in the List.
        /// </summary>        
        /// <summary>
        /// Call this function Only when using Innovance Motion Card
        /// </summary>
        public void Card_Init()
        {
            try
            {
                g_lstIAxis.Clear();
                for (int i = 0; i < ConfigGlobalClass.g_lstAxisConfig.Count; i++)
                {
                    HCAxis Axis = new HCAxis(ConfigGlobalClass.g_lstAxisConfig[i].iCardNo, ConfigGlobalClass.g_lstAxisConfig[i].iAxisNo, ConfigGlobalClass.g_lstAxisConfig[i].sAxisName, g_lstIAxis);
                    g_lstAXIS.Add(Axis);
                }

                g_lstInput.Clear();
                for (int i = 0; i < ConfigGlobalClass.lstInputConfig.Count; i++)
                {
                    HCInput Input = new HCInput(ConfigGlobalClass.lstInputConfig[i].iCardNo, ConfigGlobalClass.lstInputConfig[i].iBitNo, ConfigGlobalClass.lstInputConfig[i].sComment + "_" + ConfigGlobalClass.lstInputConfig[i].sBitName, g_lstInput);
                }

                g_lstOutput.Clear();
                for (int i = 0; i < ConfigGlobalClass.lstOutputConfig.Count; i++)
                {
                    HCOutput Output = new HCOutput(ConfigGlobalClass.lstOutputConfig[i].iCardNo, ConfigGlobalClass.lstOutputConfig[i].iBitNo, ConfigGlobalClass.lstOutputConfig[i].sComment + "_" + ConfigGlobalClass.lstOutputConfig[i].sBitName, g_lstOutput);
                }

            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "DIO", "", ex.Message, ex.ToString());
                Logger.WriteLog(Logger.LogType.Info, "DIO", "", "Hint", "Control card initialization exception");
            }
        }
        #endregion

        //public static double[] AInput = new double[10];

        public static void ReadAIValue()
        {
            try
            {
                ConfigGlobalClass.ComObj.RefreshAISetup(true);
                ConfigGlobalClass.AI = ConfigGlobalClass.ComObj.RefreshAIvalues();
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "DIO", "", ex.Message, ex.ToString());
            }
        }
    }
}
