using ExceptionLib;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Master.Sequences.Sequences.Class
{
    public class TCPCommon
    {
        public static bool ChkTCPError(string result)
        {
            try
            {
                if (result.ToLower().Equals("timeout"))
                {
                    //Add timeout error
                    return false;
                }
                else if (result.ToLower().Equals("error"))
                {
                    //Add error
                    return false;
                }
                else if (result.ToLower().Equals("failed to send command"))
                {
                    //Add failed to send command
                    return false;
                }
                return true;
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "TCPCommon", "", ex.Message, ex.ToString());
                return false;
            }
        }

        public static List<string> SplitResults(string result)
        {
            List<string> results = new List<string>();
            try
            {
                string part1 = result.Substring(0, result.IndexOf('>') + 1);
                part1 = part1.Replace("<", "").Replace(">", "").Trim();
                foreach (string part in part1.Split(','))
                {
                    results.Add(part);
                }
                return results;
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "TCPCommon", "", ex.Message, ex.ToString());
                return results;
            }
        }
    }
}
