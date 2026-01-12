using Master.AutoSequences;
using Master.Sequences.Enums;
using Master.SharedUtilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Master.Sequences.Sequences.Class
{
    public class SFC_PDCA_Data
    {

        public static string[] PDATA_Shuttle = new string[153];
        public static string[] PDATA_Conv1_Strm1 = new string[153];
        public static string[] PDATA_Conv1_Strm2 = new string[153];
        public static string[] PDATA_Conv1_Strm3 = new string[153];
        public static string[] PDATA_Conv2_Strm1 = new string[153];
        public static string[] PDATA_Conv2_Strm2 = new string[153];
        public static string[] PDATA_Conv2_Strm3 = new string[153];

        public static string[,] GRR_Conv1_Strm1 = new string[10, Enum.GetNames(typeof(AE_Parameters)).Length];
        public static string[,] GRR_Conv1_Strm2 = new string[10, Enum.GetNames(typeof(AE_Parameters)).Length];
        public static string[,] GRR_Conv1_Strm3 = new string[10, Enum.GetNames(typeof(AE_Parameters)).Length];
        public static string[,] GRR_Conv2_Strm1 = new string[10, Enum.GetNames(typeof(AE_Parameters)).Length];
        public static string[,] GRR_Conv2_Strm2 = new string[10, Enum.GetNames(typeof(AE_Parameters)).Length];
        public static string[,] GRR_Conv2_Strm3 = new string[10, Enum.GetNames(typeof(AE_Parameters)).Length];
        public static AE_Parameters par;
        public static AE_Parameters Pall_par;
        public static AE_Parameters FGWIP_par;
        public static AE_Parameters XTH_par;
        public static AE_Parameters Vision_par;

        public static string[] PDATA_XTH_Inspection = new string[Enum.GetNames(typeof(AE_Parameters)).Length];
        public static string[] PDATA_Bottom_Inspection = new string[Enum.GetNames(typeof(AE_Parameters)).Length];
        public static string[] PDATA_Conv1_Strm1_Inspection = new string[Enum.GetNames(typeof(AE_Parameters)).Length];
        public static string[] PDATA_Conv2_Strm1_Inspection = new string[Enum.GetNames(typeof(AE_Parameters)).Length];
        public static string[] PDATA_Conv1_Strm2_Inspection = new string[Enum.GetNames(typeof(AE_Parameters)).Length];
        public static string[] PDATA_Conv2_Strm2_Inspection = new string[Enum.GetNames(typeof(AE_Parameters)).Length];
        public static string[] PDATA_Conv1_Strm3_Inspection = new string[Enum.GetNames(typeof(AE_Parameters)).Length];
        public static string[] PDATA_Conv2_Strm3_Inspection = new string[Enum.GetNames(typeof(AE_Parameters)).Length];

        public static string[][] PDCA_Data_Prodution = new string[145][];
        public static string[][] PDCA_Data_CPK = new string[145][];
        public static string[][] PDCA_DATA_GRR = new string[145][];
        public static int S_No = 0;
        public static int Paremeter_Name = 1;
        public static int Min_Limit = 2;
        public static int Max_Limit = 3;
        public static int Unit = 4;

        public static bool Update_Parameters_to_Variables()
        {
            try
            {
                PDCA_Data_Prodution = XML.PDCA_DATA_TO_VARAIBLES(SeqGlobalClass.AE_Limits_Path_Production);
                PDCA_Data_CPK = XML.PDCA_DATA_TO_VARAIBLES(SeqGlobalClass.AE_Limits_Path_CPK);
                PDCA_DATA_GRR = XML.PDCA_DATA_TO_VARAIBLES(SeqGlobalClass.AE_Limits_Path_GRR);
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public static bool Transfer_Shuttle_To_Strm1(string conv)
        {
            try
            {
                if (conv.ToUpper() == "CONV1")
                {
                    PDATA_Conv1_Strm1 = PDATA_Shuttle;
                }
                else if (conv.ToUpper() == "CONV2")
                {
                    PDATA_Conv2_Strm1 = PDATA_Shuttle;
                }
                PDATA_Shuttle = new string[150];
                return true;
            }
            catch
            {
                return false;
            }
        }
        public static void Link_XTH_Inspection(AE_Parameters XTH_Param, string value)
        {
            PDATA_XTH_Inspection[(int)XTH_Param] = value;
        }
        public static bool Transfer_XTH_To_Bottom_Inspection()
        {
            try
            {
                for (int i = 0; i < Enum.GetNames(typeof(AE_Parameters)).Length; i++)
                {
                    if (PDATA_XTH_Inspection[i] != null)
                    {
                        PDATA_Bottom_Inspection[i] = PDATA_XTH_Inspection[i];
                    }
                }
                PDATA_XTH_Inspection = new string[Enum.GetNames(typeof(AE_Parameters)).Length];
                return true;
            }
            catch
            {
                return false;
            }
        }
        public static void Link_Bottom_Inspection(AE_Parameters Bottom_Param, string value)
        {
            PDATA_Bottom_Inspection[(int)Bottom_Param] = value;
        }
        public static bool Transfer_Bottom_Inspection_To_Strm1(string conv)
        {
            try
            {
                if (conv.ToUpper() == "CONV1")
                {
                    for (int i = 0; i < Enum.GetNames(typeof(AE_Parameters)).Length; i++)
                    {
                        if (PDATA_Bottom_Inspection[i] != null)
                        {
                            PDATA_Conv1_Strm1_Inspection[i] = PDATA_Bottom_Inspection[i];
                        }
                    }
                    PDATA_Bottom_Inspection = new string[Enum.GetNames(typeof(AE_Parameters)).Length];
                }
                else if (conv.ToUpper() == "CONV2")
                {
                    for (int i = 0; i < Enum.GetNames(typeof(AE_Parameters)).Length; i++)
                    {
                        if (PDATA_Bottom_Inspection[i] != null)
                        {
                            PDATA_Conv2_Strm1_Inspection[i] = PDATA_Bottom_Inspection[i];
                        }
                    }
                    PDATA_Bottom_Inspection = new string[Enum.GetNames(typeof(AE_Parameters)).Length];
                }

                return true;
            }
            catch
            {
                return false;
            }
        }
        public static bool Link_Inspection_To_Strm1(string item, string value, string conv)
        {
            try
            {
                Enum.TryParse<AE_Parameters>(item, out par);
                if (conv.ToUpper() == "CONV1")
                {
                    PDATA_Conv1_Strm1[(int)par] = value;
                }
                else if (conv.ToUpper() == "CONV2")
                {
                    PDATA_Conv2_Strm1[(int)par] = value;
                }
                return true;
            }
            catch
            {
                return false;
            }
        }
        public static void Link_PDCA_Value_Strm1(AE_Parameters PDCA_Name, string value, string conv)
        {
            if (conv.ToUpper() == "CONV1")
            {
                PDATA_Conv1_Strm1[(int)PDCA_Name] = value;
            }
            else if (conv.ToUpper() == "CONV2")
            {
                PDATA_Conv2_Strm1[(int)PDCA_Name] = value;
            }
        }
        public static void Link_Strm1_Inspection(AE_Parameters Bottom_Param, string value, string conv)
        {
            if (conv.ToUpper() == "CONV1")
            {
                PDATA_Conv1_Strm1_Inspection[(int)Bottom_Param] = value;
            }
            else if (conv.ToUpper() == "CONV2")
            {
                PDATA_Conv2_Strm1_Inspection[(int)Bottom_Param] = value;
            }
        }
        public static bool Transfer_Strm1_To_Strm2(string conv)
        {
            try
            {
                if (conv.ToUpper() == "CONV1")
                {
                    PDATA_Conv1_Strm2 = PDATA_Conv1_Strm1;
                    PDATA_Conv1_Strm1 = new string[150];
                }
                else if (conv.ToUpper() == "CONV2")
                {
                    PDATA_Conv2_Strm2 = PDATA_Conv2_Strm1;
                    PDATA_Conv2_Strm1 = new string[150];
                }
                return true;
            }
            catch
            {
                return false;
            }
        }
        public static void Link_PDCA_Value_Strm2(AE_Parameters PDCA_Name, string value, string conv)
        {

            if (conv.ToUpper() == "CONV1")
            {
                PDATA_Conv1_Strm2[(int)PDCA_Name] = value;
            }
            else if (conv.ToUpper() == "CONV2")
            {
                PDATA_Conv2_Strm2[(int)PDCA_Name] = value;
            }
        }
        public static void Link_Strm3_Inspection(AE_Parameters Bottom_Param, string value, string conv)
        {
            if (conv.ToUpper() == "CONV1")
            {
                PDATA_Conv1_Strm3_Inspection[(int)Bottom_Param] = value;
            }
            else if (conv.ToUpper() == "CONV2")
            {
                PDATA_Conv2_Strm3_Inspection[(int)Bottom_Param] = value;
            }
        }
        public static void Link_PDCA_Value_Strm3(AE_Parameters PDCA_Name, string value, string conv)
        {
            if (conv.ToUpper() == "CONV1")
            {
                PDATA_Conv1_Strm3[(int)PDCA_Name] = value;
            }
            else if (conv.ToUpper() == "CONV2")
            {
                PDATA_Conv2_Strm3[(int)PDCA_Name] = value;
            }
        }
        public static bool Transfer_Strm2_To_Strm3(string conv)
        {
            try
            {
                if (conv.ToUpper() == "CONV1")
                {
                    PDATA_Conv1_Strm3 = PDATA_Conv1_Strm2;
                    PDATA_Conv1_Strm2 = new string[150];
                }
                else if (conv.ToUpper() == "CONV2")
                {
                    PDATA_Conv2_Strm3 = PDATA_Conv2_Strm2;
                    PDATA_Conv2_Strm2 = new string[150];
                }
                return true;
            }
            catch
            {
                return false;
            }
        }
        


        public static bool Clear_Final(string conv)
        {
            try
            {
                if(conv.ToUpper() == "CONV1")
                {
                    PDATA_Conv1_Strm3 = new string[152];
                }
                else if (conv.ToUpper() == "CONV2")
                {
                    PDATA_Conv2_Strm3 = new string[152];
                }
                return true;
            }
            catch
            {
                return false;
            }
        }
        
        
        
        public static void UpdateGRRValues(string mode,string conv)
        {
            if (mode.ToLower().Contains("STRM1"))
            {
                if (conv.ToUpper() == "CONV1")
                {
                    Array.Copy(GRR_Conv1_Strm1,  GRR_Conv1_Strm3, GRR_Conv1_Strm1.Length);
                }
                else if (conv.ToUpper() == "CONV2")
                {
                    Array.Copy(GRR_Conv2_Strm1, GRR_Conv2_Strm3, GRR_Conv2_Strm1.Length);
                }
            }
            else if (mode.ToUpper().Contains("STRM2"))
            {
                if (conv.ToUpper() == "CONV1")
                {
                    Array.Copy(GRR_Conv1_Strm2, GRR_Conv1_Strm3, GRR_Conv1_Strm2.Length);
                }
                else if (conv.ToUpper() == "CONV2")
                {
                    Array.Copy(GRR_Conv2_Strm2, GRR_Conv2_Strm3, GRR_Conv2_Strm2.Length);
                }
            }
        }
        public static void Link_GRR_Value(AE_Parameters GRR_param, string value, int index, string mode,string conv)
        {
            if (mode.ToUpper().Contains("STRM1"))
            {
                if (conv.ToUpper() == "CONV1")
                {
                    GRR_Conv1_Strm1[index, (int)GRR_param] = value;
                }
                else if (conv.ToUpper() == "CONV2")
                {
                    GRR_Conv2_Strm1[index, (int)GRR_param] = value;
                }
            }
            else if (mode.ToUpper().Contains("STRM2"))
            {
                if (conv.ToUpper() == "CONV1")
                {
                    GRR_Conv1_Strm2[index, (int)GRR_param] = value;
                }
                else if (conv.ToUpper() == "CONV2")
                {
                    GRR_Conv2_Strm2[index, (int)GRR_param] = value;
                }
            }
            else
            {
                if(conv.ToUpper() == "CONV1")
                    GRR_Conv1_Strm3[index, (int)GRR_param] = value;
                else if (conv.ToUpper() == "CONV2")
                    GRR_Conv2_Strm3[index, (int)GRR_param] = value;
            }
        }
        public static void Link_Shuttle_Inspection(AE_Parameters Bottom_Param, string value,string conv)
        {
            if(conv.ToUpper() == "CONV1")
            {
                PDATA_Conv1_Strm3_Inspection[(int)Bottom_Param] = value;
            }
            else if(conv.ToUpper() == "CONV2")
            {
                PDATA_Conv2_Strm3_Inspection[(int)Bottom_Param] = value;
            }
        }
        public static bool Transfer_Strm1_To_Strm3_Inspection(string conv)
        {
            try
            {
                if( conv.ToUpper() =="CONV1")
                {
                    for (int i = 0; i < Enum.GetNames(typeof(AE_Parameters)).Length; i++)
                    {
                        if (PDATA_Conv1_Strm1_Inspection[i] != null)
                        {
                            PDATA_Conv1_Strm3_Inspection[i] = PDATA_Conv1_Strm1_Inspection[i];
                        }
                    }
                    PDATA_Conv1_Strm1_Inspection = new string[Enum.GetNames(typeof(AE_Parameters)).Length];
                }
                else if( conv.ToUpper() =="CONV2")
                {
                    for (int i = 0; i < Enum.GetNames(typeof(AE_Parameters)).Length; i++)
                    {
                        if (PDATA_Conv2_Strm1_Inspection[i] != null)
                        {
                            PDATA_Conv2_Strm3_Inspection[i] = PDATA_Conv2_Strm1_Inspection[i];
                        }
                    }
                    PDATA_Conv2_Strm1_Inspection = new string[Enum.GetNames(typeof(AE_Parameters)).Length];
                }
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
