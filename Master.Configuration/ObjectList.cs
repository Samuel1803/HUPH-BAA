
using HelperClassLib;
using Master.SharedUtilities;
using Program;
using System;
using System.Collections.Generic;
using static Program.Advantech_PCIE;

namespace Master.Configuration
{
    public static class ObjectList
    {
        public static bool globalblock = false;

        #region TCPIP OBJECT LIST
        /// <summary>
        /// Way to create a TCPIP Object.       
        /// </summary>
        public static SocketClient CCD1 = new SocketClient("CCD1");
        public static SocketClient CCD2 = new SocketClient("CCD2");
        public static SocketClient CCD3 = new SocketClient("CCD3");
        public static SocketClient CCD4 = new SocketClient("CCD4");
        public static SocketClient CCD5 = new SocketClient("CCD5");
        public static SocketClient CCD6 = new SocketClient("CCD6");
        public static SocketClient CCD7 = new SocketClient("CCD7");
        public static SocketClient CCD8 = new SocketClient("CCD8");

        public static SocketClient SFC = new SocketClient("SFC");

        public static SocketClient HSG_BarcodeScanner = new SocketClient("HSG_BarcodeScanner");
        public static SocketClient Pallet_BarcodeScanner = new SocketClient("Pallet_BarcodeScanner");

        public static SocketClient Robot = new SocketClient("Robot");
        public static SocketClient RobotSts = new SocketClient("Robot_Auto");
        public static SocketClient RobotErr = new SocketClient("RobotError");

        public static Serial_Communication OPT1 = new Serial_Communication("COM1");
        public static Serial_Communication OPT2 = new Serial_Communication("COM2");
        public static Serial_Communication OPT3 = new Serial_Communication("COM3");
        public static Serial_Communication OPT4 = new Serial_Communication("COM4");
        public static Serial_Communication OPT5 = new Serial_Communication("COM5");
        public static Serial_Communication OPT6 = new Serial_Communication("COM6");
        public static Serial_Communication OPT7 = new Serial_Communication("COM7");
        public static Serial_Communication OPT8 = new Serial_Communication("COM8");

        //**devchange: MUST ADD THE DICTIONARIY AFTER CREATING AN OBJECT (for needed only)

        #region INIT OBJECT DICTIONARIES
        public static Dictionary<int, SocketClient> CCDObj = new Dictionary<int, SocketClient>()
    {
         { 0, CCD1 },
         { 1, CCD2 },
         { 2, CCD3 },
         { 3, CCD4 },
         { 4, CCD5 },
         { 5, CCD6 },
         { 6, CCD7 },
         { 7, CCD8 },
    };
        public static Dictionary<int, SocketClient> ScnrObj = new Dictionary<int, SocketClient>()
    {
         { 0, HSG_BarcodeScanner },
         { 1, Pallet_BarcodeScanner },
    };
        public static Dictionary<int, SocketClient> RoboObj = new Dictionary<int, SocketClient>()
    {
        { 0, Robot },
        { 1, RobotSts },
        { 2, RobotErr },
    };
        public static Dictionary<int, Serial_Communication> COMObj = new Dictionary<int, Serial_Communication>
        {
            { 0, OPT1},
            { 1, OPT2},
            { 2, OPT3},
            { 3, OPT4},
            { 4, OPT5},
            { 5, OPT6},
            { 6, OPT7},
            { 7, OPT8},
        };
        #endregion

        public static void ConnectAllObj()
        {
            // Connect all CCD objects
            foreach (var kvp in CCDObj)
            {
                try
                {
                    kvp.Value.ConnectAsync();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Failed to connect CCD {kvp.Key}: {ex.Message}");
                }
            }

            // Connect all Scanner objects
            foreach (var kvp in ScnrObj)
            {
                try
                {
                    kvp.Value.ConnectAsync();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Failed to connect Scanner {kvp.Key}: {ex.Message}");
                }
            }

            // Connect all Robo objects
            foreach (var kvp in RoboObj)
            {
                try
                {
                    kvp.Value.ConnectAsync();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Failed to connect Robo {kvp.Key}: {ex.Message}");
                }
            }


            foreach (var kvp in COMObj)
            {
                try
                {
                    kvp.Value.Connect_OPT();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Failed to connect COMPORT {kvp.Key}: {ex.Message}");
                }
            }
        }

        #endregion
    }
}
