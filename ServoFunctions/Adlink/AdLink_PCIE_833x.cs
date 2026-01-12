using APS_Define_W32;
using APS168_W64;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using ExceptionLib;
using MotionAxis.Interface;
using ServoFunctions.Interface;

namespace AdLink_PCIE
{
    public class AdLink :IServo , IAdlink
    {
        //AdLink PCIe - 833x
        
       public int Global_Axishand { get; }
        public AdLink(int Axis)
        {

            Global_Axishand = Axis;
            Version_check = Get_Version();
            OpenBoard();
            //Homing(0);

        }


        #region "Initilazation"
        //Variable declaration
        private const Int32 YES = 1;
        private const Int32 NO = 0;
        private const Int32 ON = 1;
        private const Int32 OFF = 0;
        private const Int32 MAX_MIO_CHECK = 11;
        private const Int32 MAX_MSTS_CHECK = 17;

        public static Int32 v_card_name = 0;
        public static Int32 v_board_id = -1;
        public static Int32 v_channel = 0;
        public static Int32 v_total_axis = 0;
        public static Int32 v_is_card_initialed = 0;
        public Int32 v_StartAxisID = 0;
        public Int32 v_CurrentAxisIDIndex = 0;
        public Int32 v_CurrentAxisID = 0; 
        public Int32 v_is_FieldBus_Start = 0;
        public Int32 boardID_InBits = 0;
        public Int32 mode = 0;
        public Int32 ret = 0;
        public Int32 i = 0, j = 0;
        public Int32 card_name = 0;
        public int tamp = 0;
        public Int32 Is_Creat = NO;

        public static Boolean Version_check = false;

        // Create a List to hold the axis IDs
        List<int> axisList = new List<int>();
        public List<int> AxisIDList { get; private set; }

        public string Text { get; set; }
        #endregion
        
        #region "Board_Configuration"
    
        /// <summary>
        /// Checks whether the motion control card has been initialized.
        /// </summary>
        /// <returns>
        /// Returns YES (typically 1) if the card is initialized; otherwise, shows a message box and returns NO (typically 0).
        /// </returns>
        public Int32 Is_CARD_INITIAL()
        {
          
            if (v_is_card_initialed == NO)
            {
              
                Logger.WriteLog(Logger.LogType.Error, "AdLink_PCIE", "Is_CARD_INITIAL()", "Execution Error", "Not initialed, ErrorCode: ");
                return NO;
            }
            else
            {
                return YES;
            }
        }

        /// <summary>
        /// Checks whether the FieldBus communication has started.
        /// </summary>
        /// <returns>
        /// Returns YES (typically 1) if FieldBus is started; otherwise, displays a message box and returns NO (typically 0).
        /// </returns>
        public Int32 Is_FieldBus_Start()
        {
            if (v_is_FieldBus_Start == NO)
            {
                Logger.WriteLog(Logger.LogType.Error, "AdLink_PCIE", "Is_FieldBus_Start()", "Execution Error", "Field Bus doesn't start!");
                return NO;
            }
            else
            {
                return YES;
            }
        }

        /// <summary>
        /// Handles the initialization process for the motion control card when the "Initial" button is clicked.
        /// </summary>
        /// <param name="sender">The source of the event, typically the button.</param>
        /// <param name="e">Event data associated with the click event.</param>
        /// <remarks>
        /// This method initializes the APS168 motion control card, detects the connected card,
        /// validates the card type, retrieves axis information, and sets up system parameters.
        /// Displays appropriate message boxes based on success or failure.
        /// </remarks>

        public bool OpenBoard() //Initial Move name is changed to OpenBoard
        {
            try
            {

            
            // UI protection
            if (v_is_card_initialed == YES)
            {

                return false;
            }

            // Card(Board) initial
            ret = APS168.APS_initial(ref boardID_InBits, mode); // APS168 - lib , Stores detected boards in a bitmask (boardID_InBits).

            if (ret == 0) // If ret is 0, initialization was successful
            {
                for (i = 0; i < 16; i++)
                {
                    tamp = (boardID_InBits >> i) & 1; //Uses bitwise operations to check if each bit (tamp) is 1 (indicating a card is present)

                    if (tamp == 1)
                    {
                        ret = APS168.APS_get_card_name(i, ref card_name);

                        if (card_name == (Int32)APS_Define.DEVICE_NAME_PCIE_8338
                            || card_name == (Int32)APS_Define.DEVICE_NAME_PCIE_8334 || card_name == (Int32)APS_Define.DEVICE_NAME_PCIE_8332) //Checks if the detected card matches one of the supported types
                        {
                            ret = APS168.APS_get_first_axisId(i, ref v_StartAxisID, ref v_total_axis); //Retrieves the first axis ID and the total number of axes on the card

                            //----------------------------------------------------
                            v_card_name = card_name;
                            v_board_id = i;
                            //v_total_axis = TotalAxisNum;
                            v_is_card_initialed = YES;
                            //v_StartAxisID = StartAxisID;
                            // Populate the List with axis IDs
                            for (int j = 0; j < v_total_axis; j++)
                            {
                                axisList.Add(j + v_StartAxisID);
                            }

                            if (v_total_axis == 4) v_channel = 2;
                            else if (v_total_axis == 8) v_channel = 4;
                            //----------------------------------------------------
                            Is_Creat = NO;
                            // MessageBox.Show("Initial ok !");
                            Logger.WriteLog(Logger.LogType.Info, "AdLink_PCIE", "Initial_Move()", "SUCCESS", "Card Initialized Successfully");

                            //Show main form title text
                            if (card_name == (Int32)APS_Define.DEVICE_NAME_PCIE_8338) this.Text = "PCI-8338 Basic Sample";
                            if (card_name == (Int32)APS_Define.DEVICE_NAME_PCIE_8334) this.Text = "PCIe-8334 Basic Sample";
                            if (card_name == (Int32)APS_Define.DEVICE_NAME_PCIE_8332) this.Text = "PCIe-8332 Basic Sample";

                            break;
                        }
                    }
                }

                if (v_board_id == -1)
                {
                    v_is_card_initialed = NO;
                  //  MessageBox.Show("Board Id search error !");
                    Logger.WriteLog(Logger.LogType.Error, "AdLink_PCIE", "Initial_Move()", "Execution Error", "Board Id search failed");
                        return false;
                    }
            }
            else
            {
                v_is_card_initialed = NO;
                Logger.WriteLog(Logger.LogType.Error, "AdLink_PCIE", "Initial_Move()", "Exception Error", "Initial fail");

                if (ret != 0)
                {
                    Logger.WriteLog(Logger.LogType.Error, "AdLink_PCIE", "Initial_Move()", "Execution Error", "Function failed, ErrorCode: " + ret.ToString());
                        return false;
                    }
            }
                return true;
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "AdLink_PCIE", "", ex.Message, ex.ToString());
                return false;
            }
        }

        /// <summary>
        /// Scans the FieldBus network on the specified board and bus number when the corresponding UI button is clicked.
        /// </summary>
        /// <param name="sender">The source of the event, typically a button.</param>
        /// <param name="e">The event data associated with the click event.</param>
        /// <remarks>
        /// This method uses the APS168 library to perform a FieldBus scan for connected devices.
        /// It displays a message box indicating whether the scan was successful or if an error occurred.
        /// </remarks>

        public void Scan_Field_Bus()
        {
            Int32 ret = 0;
            Int32 Board_ID = v_board_id;
            Int32 BUS_No = 0;

            ret = APS168.APS_scan_field_bus(Board_ID, BUS_No);
            if (ret != 0)
            {
               // MessageBox.Show("Scan field bus error " + ret.ToString());
                Logger.WriteLog(Logger.LogType.Error, "AdLink_PCIE", "Scan_Field_Bus()", "Execution Error", "Scan field bus error" + ret.ToString());
            }
            else
            {
               // MessageBox.Show("Scan field bus successfully");
                Logger.WriteLog(Logger.LogType.Info, "AdLink_PCIE", "Scan_Field_Bus()", "SUCCESS", "Scan field bus successfully");
            }
        }

        /// <summary>
        /// Starts the FieldBus communication for the specified board and bus number when triggered by a UI event.
        /// </summary>
        /// <param name="sender">The source of the event, typically a button.</param>
        /// <param name="e">The event data associated with the click event.</param>
        /// <remarks>
        /// This method checks if the FieldBus has already been started. If not, it attempts to start it using the APS168 library.
        /// Displays a message box indicating the success or failure of the operation.
        /// </remarks>

        public void Start_Field_Bus()
        {
            Int32 ret = 0;
            Int32 Board_ID = v_board_id;
            Int32 BUS_No = 0;
            if (v_is_FieldBus_Start == YES)
            {
                //MessageBox.Show("Start field bus successfully !");
                
                return;
            }
            ret = APS168.APS_start_field_bus(Board_ID, BUS_No, v_StartAxisID);
            if (ret != 0)
            {
               // MessageBox.Show("Start field bus error " + ret.ToString());
                Logger.WriteLog(Logger.LogType.Error, "AdLink_PCIE", "Start_Field_Bus()", "Execution Error", "Start field bus error " + ret.ToString());
            }
            else
            {
                v_is_FieldBus_Start = YES;
               // MessageBox.Show("Start field bus successfully !");
                Logger.WriteLog(Logger.LogType.Info, "AdLink_PCIE", "Start_Field_Bus()", "SUCCESS", "Start field bus successfully ");
            }
        }

        /// <summary>
        /// Stops the field bus communication on the specified board.
        /// </summary>
        /// <param name="sender">The source of the event (not used).</param>
        /// <param name="e">The event arguments (not used).</param>
        public void Stop_Field_Bus()
        {
            Int32 ret = 0;
            Int32 Board_ID = v_board_id;
            Int32 BUS_No = 0;


            ret = APS168.APS_stop_field_bus(Board_ID, BUS_No);
            if (ret != 0)
            {
               // MessageBox.Show("Start field bus error " + ret.ToString());
                Logger.WriteLog(Logger.LogType.Error, "AdLink_PCIE", "Stop_Field_Bus()", "Execution Error", "Start field bus error " + ret.ToString());
            }
            else
            {
                v_is_FieldBus_Start = NO;
               // MessageBox.Show("Stop field bus successfully !");
                Logger.WriteLog(Logger.LogType.Info, "AdLink_PCIE", "Stop_Field_Bus()", "SUCCESS", "Stop field bus successfully");
            }
        }

        /// <summary>
        /// Handles the click event to close the motion control card and reset application state.
        /// </summary>
        /// <param name="sender">The source of the event, typically a button.</param>
        /// <param name="e">The event data associated with the click event.</param>
        /// <remarks>
        /// This method calls <c>APS_close()</c> from the APS168 library to shut down the card.
        /// It resets the initialization flag and updates the form title to its default state.
        /// </remarks>
        public bool CloseBoard() //Close_Check is changed to closeboard
        {
            try
            {
                APS168.APS_close(); //Device close
                v_is_card_initialed = NO;
                // MessageBox.Show("Close OK");
                Logger.WriteLog(Logger.LogType.Info, "AdLink_PCIE", "CloseBoard()", "Card Closed", "APS_close executed successfully");
                this.Text = "Basic Sample";
                return true;
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "AdLink_PCIE", "", ex.Message, ex.ToString());
                return false;
            }
            
        }

        #endregion

        #region "Version_check"
        /// <summary>
        /// Displays the version information of the ADLINK card,
        /// including card name, board ID, channel, total axis, and initialization status.
        /// Shows a message box with the details. Does nothing if the card is not initialized.
        /// </summary>
        public bool Get_Version()
        {
            if (v_is_card_initialed == 0)
            {
                Logger.WriteLog(Logger.LogType.Error, "AdLink_PCIE", "Get_Version()", "Execution Error", "Card not initialized");
                return false;
            }

            string versionInfo = $"Card Name: {v_card_name}\n" +
                                 $"Board ID: {v_board_id}\n" +
                                 $"Channel: {v_channel}\n" +
                                 $"Total Axis: {v_total_axis}\n" +
                                 $"Card Initialized: {(v_is_card_initialed == 1 ? "Yes" : "No")}";

            Logger.WriteLog(Logger.LogType.Info, "AdLink_PCIE", "Get_Version()", "Card Version Info", versionInfo);
            return true;
        }

        #endregion

        #region "Motion_IO_status"
        /// <summary>
        /// Checks whether the motion for the specified axis has completed and determines if it was successful or if an error occurred.
        /// </summary>
        /// <param name="Axis_ID">The ID of the axis to check.</param>
        /// <param name="Stop_Code">Reference to store the stop code returned from the motion status.</param>
        /// <returns>
        /// Returns 1 if the motion is successfully completed, 
        /// -1 if motion stopped abnormally due to an error, or 0 if the motion is still in progress. 
        /// </returns>
        /// <remarks>
        /// This method uses <c>APS_motion_status</c> to evaluate motion completion and abnormal stop bit,
        /// and <c>APS_get_stop_code</c> to retrieve the reason for motion stop if completed.
        /// </remarks>

        public Int32 check_motion_done(ref Int32 Stop_Code)
        {
           // Int32 axis_id = Global_Axishand;
            Int32 msts = 0;
            Int32 m_stop_code = 0;

            msts = APS168.APS_motion_status(Global_Axishand); // Get motion status
            msts = (msts >> 5) & 1;                   // Get motion done bit

            // Get stop code.
            APS168.APS_get_stop_code(Global_Axishand, ref Stop_Code);

            if (msts == 1)
            {
                // Check move success or not
                msts = APS168.APS_motion_status(Global_Axishand); // Get motion status
                msts = (msts >> 16) & 1;                  // Get abnormal stop bit

                if (msts == 1)
                { // Error handling ...

                    APS168.APS_get_stop_code(Global_Axishand, ref m_stop_code);
                    return -1; //error
                }
                else
                {   // Motion success.
                    return 1;
                }
            }

            return 0; //Now are in motion
        }
  
        /// <summary>
        /// Executes a velocity move on the specified axis in the positive direction with predefined speed and motion parameters.
        /// </summary>
        /// <param name="Axis_ID">The ID of the axis on which to perform the velocity move.</param>
        /// <remarks>
        /// This method sets the acceleration, deceleration, and curve parameters, and ensures the servo is turned on before starting the movement. 
        /// The axis will move at a constant velocity until a stop command is issued.
        /// </remarks>

        public void velocity_move()
        {
            //Int32 axis_id = Global_Axishand;
            Int32 Option = 0;         //Positive direction
            ASYNCALL p = new ASYNCALL();
            double speed_1 = 1000.0;

            try
            {
            // Set motion parameters
            APS168.APS_set_axis_param_f(Global_Axishand, (Int32)APS_Define.PRA_STP_DEC, 10000.0);
            APS168.APS_set_axis_param_f(Global_Axishand, (Int32)APS_Define.PRA_CURVE, 0.5); //Set acceleration rate
            APS168.APS_set_axis_param_f(Global_Axishand, (Int32)APS_Define.PRA_ACC, 10000.0); //Set acceleration rate
            APS168.APS_set_axis_param_f(Global_Axishand, (Int32)APS_Define.PRA_DEC, 10000.0); //Set deceleration rate

            //servo on
            if (((APS168.APS_motion_io_status(Global_Axishand) >> (Int32)APS_Define.MIO_SVON) & 1) == 0)
            {
                APS168.APS_set_servo_on(Global_Axishand, 1);
                Thread.Sleep(500); // Additional wait for stability
                Logger.WriteLog(Logger.LogType.Info, "Adlink_PCIE", "velocity_move()", "INFO", $"Servo turned ON for Axis {Global_Axishand}");
                }
                // Start velocity move
                Int32 result = APS168.APS_vel(Global_Axishand, Option, speed_1, ref p);
                if (result != (Int32)APS_Define.ERR_NoError)
                {
                    string msg = $"Failed to start velocity move on Axis {Global_Axishand}. Error Code: {result}";
                    Logger.WriteLog(Logger.LogType.Error, "Adlink_PCIE", "velocity_move()", "Execution Error", msg);
                }
                else
                {
                    Logger.WriteLog(Logger.LogType.Info, "Adlink_PCIE", "velocity_move()", "SUCCESS", $"Velocity move started successfully on Axis {Global_Axishand}");
                }
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "Adlink_PCIE", "velocity_move()", "Exception Error", ex.ToString());
            }
        }

        /// <summary>Starts a continuous jog move on the specified axis by configuring jog parameters and enabling the servo.</summary>
        public  void jog_move_continuous_mode()
        {
            try
            {
                // Configure jog parameters
                APS168.APS_set_axis_param(Global_Axishand, (Int32)APS_Define.PRA_JG_MODE, 0);  // Continuous jog mode
                APS168.APS_set_axis_param(Global_Axishand, (Int32)APS_Define.PRA_JG_DIR, 0);   // Positive direction
                APS168.APS_set_axis_param_f(Global_Axishand, (Int32)APS_Define.PRA_JG_CURVE, 0.0); // Curve mode
                APS168.APS_set_axis_param_f(Global_Axishand, (Int32)APS_Define.PRA_JG_ACC, 1000.0); // Acceleration
                APS168.APS_set_axis_param_f(Global_Axishand, (Int32)APS_Define.PRA_JG_DEC, 1000.0); // Deceleration
                APS168.APS_set_axis_param_f(Global_Axishand, (Int32)APS_Define.PRA_JG_VM, 100.0);   // Maximum velocity

                // Ensure servo is ON
                if (((APS168.APS_motion_io_status(Global_Axishand) >> (Int32)APS_Define.MIO_SVON) & 1) == 0)
                {
                    APS168.APS_set_servo_on(Global_Axishand, 1);
                    Thread.Sleep(500); // Wait for stability
                    Logger.WriteLog(Logger.LogType.Info, "Adlink_PCIE", "jog_move_continuous_mode()", "INFO", $"Servo turned ON for Axis {Global_Axishand}");
                }

                // Create a rising edge to start jog
                APS168.APS_jog_start(Global_Axishand, 0);  // Clear previous jog signal
                APS168.APS_jog_start(Global_Axishand, 1);  // Start jog motion

                Logger.WriteLog(Logger.LogType.Info, "Adlink_PCIE", "jog_move_continuous_mode()", "SUCCESS", $"Continuous jog started on Axis {Global_Axishand}");
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "Adlink_PCIE", "jog_move_continuous_mode()", "Exception Error", ex.ToString());
            }
        
        }

        /// <summary>Performs a relative point-to-point (P2P) move on the specified axis with configured speed profile parameters.</summary>
        public void p2p_Check()
        {
            Int32 ret = 0;
            ASYNCALL p = new ASYNCALL();

            try
            {
            // Configure motion profile parameters
            ret = APS168.APS_set_axis_param_f(Global_Axishand, (Int32)APS_Define.PRA_SF, 0.5);      // Start factor
            ret = APS168.APS_set_axis_param_f(Global_Axishand, (Int32)APS_Define.PRA_ACC, 10000.0); // Acceleration
            ret = APS168.APS_set_axis_param_f(Global_Axishand, (Int32)APS_Define.PRA_DEC, 10000.0); // Deceleration
            ret = APS168.APS_set_axis_param_f(Global_Axishand, (Int32)APS_Define.PRA_VM, 1000.0);   // Maximum velocity

                // Ensure servo is ON
                if (((APS168.APS_motion_io_status(Global_Axishand) >> (Int32)APS_Define.MIO_SVON) & 1) == 0)
                {
                    APS168.APS_set_servo_on(Global_Axishand, 1);
                    Thread.Sleep(500); // Wait for stability
                    Logger.WriteLog(Logger.LogType.Info, "Adlink_PCIE", "p2p_Check()", "INFO", $"Servo turned ON for Axis {Global_Axishand}");
                }

                // Start relative P2P move
                ret = APS168.APS_ptp(Global_Axishand, (Int32)APS_Define.OPT_RELATIVE, 1000.0, ref p);

                if (ret != (Int32)APS_Define.ERR_NoError)
                {
                    string msg = $"P2P move failed on Axis {Global_Axishand}. Error Code: {ret}";
                    Logger.WriteLog(Logger.LogType.Error, "Adlink_PCIE", "p2p_Check()", "Execution Error", msg);
                }
                else
                {
                    Logger.WriteLog(Logger.LogType.Info, "Adlink_PCIE", "p2p_Check()", "SUCCESS", $"P2P move started successfully on Axis {Global_Axishand}");
                }
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "Adlink_PCIE", "p2p_Check()", "Exception Error", ex.ToString());
            }
        
    }

        /// <summary>Stops the specified axis using the configured deceleration rate.</summary>
        public void deceleration_stop__Check()
        {
            APS168.APS_set_axis_param_f(Global_Axishand, (Int32)APS_Define.PRA_STP_DEC, 10000.0);
            APS168.APS_stop_move(Global_Axishand);
        }

        /// <summary>Performs an emergency stop on the specified axis immediately.</summary>
        public void emg_stop__Check()
        {
            APS168.APS_emg_stop(Global_Axishand);
        }

        /// <summary>
        /// Performs a 2D linear interpolation move on the specified axes.
        /// Configures speed profile, enables servo if off, and starts the move.
        /// </summary>
        /// <param name="Axis_ID_Array">Array of two axis IDs to move simultaneously.</param>
        public void interpolation_2D_line__Check(Int32[] Axis_ID_Array)
        {
            double[] PositionArray = new double[] { 1000.0, 2000.0 };
            double TransPara = 0;
            ASYNCALL p = new ASYNCALL();
            Int32 ret = 0;
            try
            {
                // config speed profile
                APS168.APS_set_axis_param_f(Axis_ID_Array[0], (Int32)APS_Define.PRA_SF, 0.5);
                APS168.APS_set_axis_param_f(Axis_ID_Array[0], (Int32)APS_Define.PRA_ACC, 10000.0);
                APS168.APS_set_axis_param_f(Axis_ID_Array[0], (Int32)APS_Define.PRA_DEC, 10000.0);
                APS168.APS_set_axis_param_f(Axis_ID_Array[0], (Int32)APS_Define.PRA_VM, 1000.0);

                ret = APS168.APS_motion_io_status(Axis_ID_Array[0]);
                ret = ret >> (Int32)APS_Define.MIO_SVON;
                //servo on
                if (((APS168.APS_motion_io_status(Axis_ID_Array[0]) >> (Int32)APS_Define.MIO_SVON) & 1) == 0)
                {
                    APS168.APS_set_servo_on(Axis_ID_Array[0], 1);
                    Thread.Sleep(500); // Additional wait for stability
                    Logger.WriteLog(Logger.LogType.Info, "Adlink_PCIE", "interpolation_2D_line__Check()", "INFO", $"Servo turned ON for Axis {Axis_ID_Array[0]}");
                }
                //servo on         
                if (((APS168.APS_motion_io_status(Axis_ID_Array[1]) >> (Int32)APS_Define.MIO_SVON) & 1) == 0)
                {
                    APS168.APS_set_servo_on(Axis_ID_Array[1], 1);
                    Thread.Sleep(500); // Additional wait for stability
                    Logger.WriteLog(Logger.LogType.Info, "Adlink_PCIE", "interpolation_2D_line__Check()", "INFO", $"Servo turned ON for Axis {Axis_ID_Array[1]}");
                }

                // Start a 2 dimension linear interpolation
                APS168.APS_line(
                      2 // I32 Dimension
                    , Axis_ID_Array // I32 *Axis_ID_Array
                    , (Int32)APS_Define.OPT_RELATIVE  // I32 Option
                    , PositionArray // F64 *PositionArray
                    , ref TransPara    // F64 *TransPara
                    , ref p // ASYNCALL *Wait
                );
                Logger.WriteLog(Logger.LogType.Info, "Adlink_PCIE", "interpolation_2D_line__Check()", "SUCCESS", $"2D interpolation started successfully on Axis [{Axis_ID_Array[0]}, {Axis_ID_Array[1]}]");
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "Adlink_PCIE", "interpolation_2D_line__Check()", "Exception Error", ex.ToString());
            }

        }

        /// <summary>
        /// Performs a 2D arc interpolation move on the specified axes.
        /// Configures speed profile, enables servo if off, and starts the arc move.
        /// </summary>
        /// <param name="Axis_ID_Array">Array of two axis IDs to move simultaneously.</param>
        public void interpolation_2D_arc__Check(Int32[] Axis_ID_Array)
        {
            double[] CenterArray = new double[] { 1000.0, 0.0 };
            double Angle = (90.0 * 3.14159265 / 180.0);
            double TransPara = 0;
            ASYNCALL p = new ASYNCALL();
            try
            {
             // config speed profile
            APS168.APS_set_axis_param_f(Axis_ID_Array[0], (Int32)APS_Define.PRA_SF, 0.5);
            APS168.APS_set_axis_param_f(Axis_ID_Array[0], (Int32)APS_Define.PRA_ACC, 10000.0);
            APS168.APS_set_axis_param_f(Axis_ID_Array[0], (Int32)APS_Define.PRA_DEC, 10000.0);
            APS168.APS_set_axis_param_f(Axis_ID_Array[0], (Int32)APS_Define.PRA_VM, 1000.0);

            //servo on            
            if (((APS168.APS_motion_io_status(Axis_ID_Array[0]) >> (Int32)APS_Define.MIO_SVON) & 1) == 0)
            {
                APS168.APS_set_servo_on(Axis_ID_Array[0], 1);
                Thread.Sleep(500); // Additional wait for stability
                Logger.WriteLog(Logger.LogType.Info, "Adlink_PCIE", "interpolation_2D_arc__Check()", "INFO", $"Servo turned ON for Axis {Axis_ID_Array[0]}");
            }
                //servo on
                if (((APS168.APS_motion_io_status(Axis_ID_Array[1]) >> (Int32)APS_Define.MIO_SVON) & 1) == 0)
            {
                APS168.APS_set_servo_on(Axis_ID_Array[1], 1);
                Thread.Sleep(500); // Additional wait for stability
                Logger.WriteLog(Logger.LogType.Info, "Adlink_PCIE", "interpolation_2D_arc__Check()", "INFO", $"Servo turned ON for Axis {Axis_ID_Array[1]}");
            }
                // Start a 2 dimension linear interpolation
                APS168.APS_arc2_ca(
                      Axis_ID_Array // I32 *Axis_ID_Array
                    , (Int32)APS_Define.OPT_RELATIVE  // I32 Option
                    , CenterArray   // F64 *CenterArray
                    , Angle         // F64 Angle
                    , ref TransPara    // F64 *TransPara
                    , ref p // ASYNCALL *Wait 
                );
                Logger.WriteLog(Logger.LogType.Info, "Adlink_PCIE", "interpolation_2D_arc__Check()", "SUCCESS", $"2D arc interpolation started on Axis [{Axis_ID_Array[0]}, {Axis_ID_Array[1]}]");
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "Adlink_PCIE", "interpolation_2D_arc__Check()", "Exception Error", ex.ToString());
            }
        }

        /// <summary>
        /// Performs a 3D arc interpolation move on the specified axes.
        /// Configures speed profile, enables servo on all axes if off, and starts the 3D arc move.
        /// </summary>
        /// <param name="Axis_ID_Array">Array of three axis IDs to move simultaneously.</param>
        public void interpolation_3D_arc__Check(Int32[] Axis_ID_Array)
        {

            double[] CenterArray = new double[] { 1000.0, 1000.0, 0 };
            double[] EndArray = new double[] { 1000.0, 1000.0, 1000.0 * Math.Sqrt(2) };

            Int16 Dir = 0;
            double TransPara = 0;
            Int32 i;
            ASYNCALL p = new ASYNCALL();
            try
            {
                // config speed profile
                APS168.APS_set_axis_param_f(Axis_ID_Array[0], (Int32)APS_Define.PRA_SF, 0.5);
                APS168.APS_set_axis_param_f(Axis_ID_Array[0], (Int32)APS_Define.PRA_ACC, 10000.0);
                APS168.APS_set_axis_param_f(Axis_ID_Array[0], (Int32)APS_Define.PRA_DEC, 10000.0);
                APS168.APS_set_axis_param_f(Axis_ID_Array[0], (Int32)APS_Define.PRA_VM, 2000.0);

                //Check servo on or not
                for (i = 0; i < 3; i++)
                {
                    if (((APS168.APS_motion_io_status(Axis_ID_Array[i]) >> (Int32)APS_Define.MIO_SVON) & 1) == 0)
                    {
                        APS168.APS_set_servo_on(Axis_ID_Array[i], 1);
                        Thread.Sleep(500); // Additional wait for stability
                        Logger.WriteLog(Logger.LogType.Info, "Adlink_PCIE", "interpolation_3D_arc__Check()", "INFO", $"Servo turned ON for Axis {Axis_ID_Array[i]}");
                    }
                    //APS168.APS_set_servo_on(Axis_ID_Array[i], 1); 
                }

                Thread.Sleep(500); // Additional wait for stability

                APS168.APS_arc3_ce(
                      Axis_ID_Array // I32 *Axis_ID_Array
                    , (Int32)APS_Define.OPT_RELATIVE  // I32 Option
                    , CenterArray   // F64 *CenterArray
                    , EndArray      // F64 *EndArray
                    , Dir           // I16 Dir
                    , ref TransPara    //F64 *TransPara
                    , ref p // ASYNCALL *Wait 
                );
                Logger.WriteLog(Logger.LogType.Info, "Adlink_PCIE", "interpolation_3D_arc__Check()", "SUCCESS", $"3D arc interpolation started on Axis [{Axis_ID_Array[0]}, {Axis_ID_Array[1]}, {Axis_ID_Array[2]}]");
            }
            catch(Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "Adlink_PCIE", "interpolation_3D_arc__Check()", "Exception Error", ex.ToString());
            }
        }

        /// <summary>
        /// Executes a 3D helical interpolation move on the specified axes.
        /// </summary>
        /// <param name="Axis_ID_Array">An array of three axis IDs involved in the 3D helical move.</param>
        /// <remarks>
        /// The method configures motion parameters on the first axis, ensures the servo is enabled on all three axes, 
        /// and then performs a spiral (helical) interpolation with specified center, normal vector, rotation angle, height change, and final radius.
        /// </remarks>
        public void interpolation_3D_helical__Check(Int32[] Axis_ID_Array)
        {
            double[] CenterArray = new double[] { 1000.0, 1000.0, 0 };
            double[] NormalArray = new double[] { 0, 0, 1 };
            double Angle = (720.0 * 3.14159265 / 180.0);
            double DeltaH = 500.0;
            double FinalR = 200.0;
            double TransPara = 0;
            Int16 i;
            ASYNCALL p = new ASYNCALL();
            try
            {
                // config speed profile
                APS168.APS_set_axis_param_f(Axis_ID_Array[0], (Int32)APS_Define.PRA_SF, 0.5);
                APS168.APS_set_axis_param_f(Axis_ID_Array[0], (Int32)APS_Define.PRA_ACC, 10000.0);
                APS168.APS_set_axis_param_f(Axis_ID_Array[0], (Int32)APS_Define.PRA_DEC, 10000.0);
                APS168.APS_set_axis_param_f(Axis_ID_Array[0], (Int32)APS_Define.PRA_VM, 2000.0);

                // Check servo status and turn on if needed for all axes
                for (i = 0; i < 3; i++)
                {
                    if (((APS168.APS_motion_io_status(Axis_ID_Array[i]) >> (Int32)APS_Define.MIO_SVON) & 1) == 0)
                    {
                        APS168.APS_set_servo_on(Axis_ID_Array[i], 1);
                        Thread.Sleep(500); //  Additional wait for stability
                        Logger.WriteLog(Logger.LogType.Info, "Adlink_PCIE", "interpolation_3D_helical__Check()", "INFO", $"Servo turned ON for Axis {Axis_ID_Array[i]}");
                    }
                    //APS168.APS_set_servo_on(Axis_ID_Array[i], 1); 
                }

                Thread.Sleep(500); // Additional wait for stability

                APS168.APS_spiral_ca(
                      Axis_ID_Array // I32 *Axis_ID_Array
                    , (Int32)APS_Define.OPT_RELATIVE  // I32 Option
                    , CenterArray   // F64 *CenterArray
                    , NormalArray   // F64 *NormalArray
                    , Angle         // F64 Angle
                    , DeltaH        // F64 DeltaH
                    , FinalR        // F64 FinalR
                    , ref TransPara    // F64 *TransPara
                    , ref p  // ASYNCALL *Wait 
                );
                Logger.WriteLog(Logger.LogType.Info, "Adlink_PCIE", "interpolation_3D_helical__Check()", "SUCCESS", $"3D helical interpolation started on Axis [{Axis_ID_Array[0]}, {Axis_ID_Array[1]}, {Axis_ID_Array[2]}]");
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "Adlink_PCIE", "interpolation_3D_helical__Check()", "Exception Error", ex.ToString());
            }
        }

        /// <summary>
        /// Executes a 2D contour interpolation move on the specified two axes.
        /// </summary>
        /// <param name="Axis_ID_Array">An array of two axis IDs involved in the 2D contour interpolation.</param>
        /// <remarks>
        /// The method enables servo on both axes, then performs a series of buffered interpolation moves consisting of linear and arc segments.
        /// Linear moves use absolute positioning, and arc moves specify centers and end points to form smooth contour paths.
        /// Motion parameters such as velocity, acceleration, and deceleration are set for each interpolation segment.
        /// </remarks>
        public void contour_2D__Check(Int32[] Axis_ID_Array)
        {

            ASYNCALL p = new ASYNCALL();
            Int16 i;
            double TransPara = 0;
            double[] PositionArray = new double[] { 1000, 0, 0, 1000 };
            double[] CenterArray = new double[] { 1000, 500, 0, 500 };
            double[] EndArray = new double[] { 1000, 1000, 0, 0 };
            double[] m_PositionArray = new double[] { 0, 1000 };
            double[] m_CenterArray = new double[] { 0, 500 };
            double[] m_EndArray = new double[] { 0, 0 };

            try
            {
                // Enable servo on both axes
                for (i = 0; i < 2; i++)
                {
                    APS168.APS_set_servo_on(Axis_ID_Array[i], 1);
                }
                Thread.Sleep(500); // Additional wait for stability
                Logger.WriteLog(Logger.LogType.Info, "Adlink_PCIE", "contour_2D__Check()", "INFO", $"Servo turned ON for Axis {Axis_ID_Array[i]}");

                // Execute 4 interpolation move useing bufferd mode. Note option using "ITP_OPT_BUFFERED"
                // Perform buffered linear interpolation
                APS168.APS_line_all(2, Axis_ID_Array, (Int32)APS_Define.OPT_ABSOLUTE | (Int32)APS_Define.ITP_OPT_BUFFERED, PositionArray, ref TransPara
                    , 0.0 // F64 Vs
                    , 1000.0 // F64 Vm
                    , 1000.0 // F64 Ve
                    , 10000.0 // F64 Acc
                    , 10000.0 // F64 Dec
                    , 0.0 // F64 SFac
                    , ref p // ASYNCALL *Wait 
                );
                // Perform buffered arc interpolation
                APS168.APS_arc2_ce_all(Axis_ID_Array, (Int32)APS_Define.OPT_ABSOLUTE | (Int32)APS_Define.ITP_OPT_BUFFERED, CenterArray, EndArray, 0, ref TransPara
                    , 1000.0 // F64 Vs
                    , 1000.0 // F64 Vm
                    , 1000.0 // F64 Ve
                    , 10000.0 // F64 Acc
                    , 10000.0 // F64 Dec
                    , 0.0 // F64 SFac
                    , ref p // ASYNCALL *Wait 
                );

                // Perform buffered arc interpolation
                APS168.APS_line_all(2, Axis_ID_Array, (Int32)APS_Define.OPT_ABSOLUTE | (Int32)APS_Define.ITP_OPT_BUFFERED, m_PositionArray, ref TransPara
                    , 1000.0 // F64 Vs
                    , 1000.0 // F64 Vm
                    , 1000.0 // F64 Ve
                    , 10000.0 // F64 Acc
                    , 10000.0 // F64 Dec
                    , 0.0 // F64 SFac
                    , ref p // ASYNCALL *Wait 
                );
                // Perform second buffered arc interpolation
                APS168.APS_arc2_ce_all(Axis_ID_Array, (Int32)APS_Define.OPT_ABSOLUTE | (Int32)APS_Define.ITP_OPT_BUFFERED, m_CenterArray, m_EndArray, 0, ref TransPara
                    , 1000.0 // F64 Vs
                    , 1000.0 // F64 Vm
                    , 0.0 // F64 Ve
                    , 10000.0 // F64 Acc
                    , 10000.0 // F64 Dec
                    , 0.0 // F64 SFac
                    , ref p // ASYNCALL *Wait 
                );
                Logger.WriteLog(Logger.LogType.Info, "Adlink_PCIE", "contour_2D__Check()", "SUCCESS", $"2D contour interpolation executed on Axis [{Axis_ID_Array[0]}, {Axis_ID_Array[1]}]");
            }
            catch(Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "Adlink_PCIE", "contour_2D__Check()", "Exception Error", ex.ToString());
            }
        }
       
        /// <summary>
        /// Sets up and performs a 2D compensation move on the specified two axes.
        /// </summary>
        /// <param name="Axis_ID_Array">Array of two axis IDs for the compensation operation.</param>
        /// <remarks>
        /// The method enables servo on both axes, creates a 2D compensation table with predefined compensation data,
        /// activates the compensation table, and executes a linear interpolation move using the compensation.
        /// Error codes are checked and displayed if the operation fails.
        /// </remarks>
        public void contour_2D_compensation__Check(Int32[] Axis_ID_Array)
        {
            double ret = 0; // error code
            uint CompType = 0; // compensation method
            uint[] TotalPointArray = new uint[] { 4, 4 }; // total point
            double[] StartPosArray = new double[] { -100, -100 }; // start posiiton
            double[] IntervalArray = new double[] { 100, 100 }; // interval
            double[] CompDataArrayX = new double[20];// Axis X compensation data
            double[] CompDataArrayY = new double[20];// Axis Y compensation data
            double[] Position_Array = new double[] { -100, -40 }; // target position for linear interpolation
            double Max_Linear_Speed = 10; // max speed for linear interpolation

            try
            {
                // Enable servo for both axes
                for (int i = 0; i < 2; i++)
                {
                    APS168.APS_set_servo_on(Axis_ID_Array[i], 1);
                    Logger.WriteLog(Logger.LogType.Info, "Adlink_PCIE", "contour_2D_compensation__Check()", "INFO", $"Servo turned ON for Axis {Axis_ID_Array[i]}");
                    // Create 2D compensation table
                }
                // Initialize compensation data arrays
                for (int j = 1; j < 16; j++)
                {
                    CompDataArrayX[j] = j;
                    CompDataArrayY[j] = 15 - j;

                }
                Thread.Sleep(500); // Additional wait for stability
                ret = APS168.APS_set_2d_compensation_table(Axis_ID_Array, CompType, TotalPointArray, StartPosArray, IntervalArray, CompDataArrayX, CompDataArrayY);
                Logger.WriteLog(Logger.LogType.Info, "Adlink_PCIE", "contour_2D_compensation__Check()", "INFO", $"2D compensation table set result: {ret}");
                // Enable 2D compensation table

                /* while (ret== 0)
                 {
                     ret = ((APS168.APS_motion_status(Axis_ID_Array[0]) >> 5) & 1);
                     if (ret ==1)
                     {
                         break;
                     }
                 }*/
                // Thread.Sleep(1000); // Wait stable.
                ret = APS168.APS_start_2d_compensation(Axis_ID_Array[0], 1);
                Logger.WriteLog(Logger.LogType.Info, "Adlink_PCIE", "contour_2D_compensation__Check()", "INFO", $"2D compensation started on Axis {Axis_ID_Array[0]}, result: {ret}");

                /*while (ret == 0)
                {
                    ret = ((APS168.APS_motion_status(Axis_ID_Array[0]) >> 5) & 1);
                    if (ret == 1)
                    {
                        break;
                    }
                }*/
                // Thread.Sleep(1000); // Wait stable.
                // Linear interpolation
                ret = APS168.APS_absolute_linear_move_2d_compensation(Axis_ID_Array, Position_Array, Max_Linear_Speed);
                Logger.WriteLog(Logger.LogType.Info, "Adlink_PCIE", "contour_2D_compensation__Check()", "INFO", $"2D compensated move to position [{Position_Array[0]}, {Position_Array[1]}], result: {ret}");
                /*while (ret == 0)
                {
                    ret = ((APS168.APS_motion_status(Axis_ID_Array[0]) >> 5) & 1);
                    if (ret == 1)
                    {
                        break;
                    }
                }*/
                //Thread.Sleep(1000); // Wait stable.

                if (ret != 0)
                {
                    Logger.WriteLog(Logger.LogType.Error, "AdLink_PCIE", "contour_2D_compensation__Check()", "Function Error", "Function Fail, ErrorCode: " + ret.ToString());
                }
                else
                {
                    Logger.WriteLog(Logger.LogType.Info, "Adlink_PCIE", "contour_2D_compensation__Check()", "SUCCESS", "2D compensation move completed successfully.");
                }
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "AdLink_PCIE", "contour_2D_compensation__Check()", "Exception Error", ex.ToString());
            }

        }

        /// <summary>
        /// Executes a buffered 2D point table motion sequence using a combination of arc and line movements.
        /// </summary>
        /// <param name="Board_ID">ID of the motion control board on which the point table is executed.</param>
        /// <param name="Axis_ID_Array">An array of two axis IDs that define the 2D motion path.</param>
        /// <remarks>
        /// This method initializes and enables a 2D point table on the given board and axis pair. It pushes
        /// a sequence of motion commands (arc and line types) into the point buffer, each with its own velocity
        /// and synchronization with a digital output channel. Servo is enabled on both axes before starting, and
        /// motion profiles are set up for each move. The method then starts execution of the buffered motion.
        /// </remarks>
        public void point_table_2D__Check(Int32 Board_ID, Int32[] Axis_ID_Array)
        {
            Int32 boardId = Board_ID;
            Int32 ptbId = 0;          //Point table id 0
            Int32 dimension = 2;      //2D point table

            PTSTS Status = new PTSTS();
            PTLINE Line = new PTLINE();
            PTA2CA Arc2 = new PTA2CA();

            Int32 doChannel = 0; //Do channel 0
            Int32 doOn = 0;
            Int32 doOff = 1;
            Int32 i = 0;
            Int32 ret = 0;

            try
            {
                //Check servo on or not
                for (i = 0; i < dimension; i++)
                {
                    ret = APS168.APS_set_servo_on(Axis_ID_Array[i], 1);
                    Logger.WriteLog(Logger.LogType.Info, "AdLink_PCIE", "point_table_2D__Check()", "Servo", $"Servo ON for Axis {Axis_ID_Array[i]}");
                }

                Thread.Sleep(500); // Additional wait for stability

                //Enable point table
                ret = APS168.APS_pt_disable(boardId, ptbId);
                ret = APS168.APS_pt_enable(boardId, ptbId, dimension, Axis_ID_Array);

                //Configuration
                ret = APS168.APS_pt_set_absolute(boardId, ptbId); //Set to absolute mode
                ret = APS168.APS_pt_set_trans_buffered(boardId, ptbId); //Set to buffer mode
                ret = APS168.APS_pt_set_acc(boardId, ptbId, 10000); //Set acc
                ret = APS168.APS_pt_set_dec(boardId, ptbId, 10000); //Set dec

                //Get status
                //BitSts;	//b0: Is PTB work? [1:working, 0:Stopped]
                //b1: Is point buffer full? [1:full, 0:not full]
                //b2: Is point buffer empty? [1:empty, 0:not empty]
                //b3~b5: reserved

                ret = APS168.APS_get_pt_status(boardId, ptbId, ref Status);
                if ((Status.BitSts & 0x02) == 0) //Buffer is not Full
                {
                    //Set 1st move profile
                    ret = APS168.APS_pt_set_vm(boardId, ptbId, 10000); //Set vm to 10000
                    ret = APS168.APS_pt_set_ve(boardId, ptbId, 5000); //Set ve to 5000

                    //Set do command to sync with 1st point
                    ret = APS168.APS_pt_ext_set_do_ch(boardId, ptbId, doChannel, doOn); //Set Do channel 0 to on

                    //Set pt arc data
                    Arc2.Center = new double[] { 1000, 1000 };
                    Arc2.Angle = (180) * 3.14159265 / 180.0;   //180 degree
                    Arc2.Index = new Byte[] { 0, 1 };

                    //Push 1st point to buffer
                    ret = APS168.APS_pt_arc2_ca(boardId, ptbId, ref Arc2, ref Status);
                    Logger.WriteLog(Logger.LogType.Info, "AdLink_PCIE", "point_table_2D__Check()", "Point 1", "First arc point added.");
                }

                //Get status
                ret = APS168.APS_get_pt_status(boardId, ptbId, ref Status);
                if ((Status.BitSts & 0x02) == 0) //Buffer is not Full
                {
                    //Set 2nd move profile
                    ret = APS168.APS_pt_set_vm(boardId, ptbId, 12000); //Set vm to 12000
                    ret = APS168.APS_pt_set_ve(boardId, ptbId, 6000); //Set ve to 6000

                    //Set do command to sync with 2nd point
                    ret = APS168.APS_pt_ext_set_do_ch(boardId, ptbId, doChannel, doOff); //Set Do channel 0 to on

                    //Set pt line data
                    Line.Dim = 2;
                    Line.Pos = new Double[] { 0, 0, 0, 0, 0, 0 };

                    //Push 2nd point to buffer
                    ret = APS168.APS_pt_line(boardId, ptbId, ref Line, ref Status);
                    Logger.WriteLog(Logger.LogType.Info, "AdLink_PCIE", "point_table_2D__Check()", "Point 2", "Second line point added.");
                }

                //Get status
                ret = APS168.APS_get_pt_status(boardId, ptbId, ref Status);
                if ((Status.BitSts & 0x02) == 0) //Buffer is not Full
                {
                    //Set 3rd move profile
                    ret = APS168.APS_pt_set_vm(boardId, ptbId, 10000); //Set vm to 10000
                    ret = APS168.APS_pt_set_ve(boardId, ptbId, 5000); //Set ve to 5000

                    //Set do command to sync with 3rd point
                    ret = APS168.APS_pt_ext_set_do_ch(boardId, ptbId, doChannel, doOn); //Set Do channel 0 to off

                    //Set pt arc data
                    Arc2.Center = new Double[] { 1000, 1000 };
                    Arc2.Angle = (180) * 3.14159265 / 180.0; //180 degree
                    Arc2.Index = new Byte[] { 0, 1 };

                    //Push 3rd point to buffer
                    ret = APS168.APS_pt_arc2_ca(boardId, ptbId, ref Arc2, ref Status);
                    Logger.WriteLog(Logger.LogType.Info, "AdLink_PCIE", "point_table_2D__Check()", "Point 3", "Third arc point added.");
                }

                //Get status
                ret = APS168.APS_get_pt_status(boardId, ptbId, ref Status);
                if ((Status.BitSts & 0x02) == 0) //Buffer is not Full
                {
                    //Set 4th move profile
                    ret = APS168.APS_pt_set_vm(boardId, ptbId, 12000); //Set vm to 12000
                    ret = APS168.APS_pt_set_ve(boardId, ptbId, 500); //Set ve to 500

                    //Set do command to sync with 4th point
                    ret = APS168.APS_pt_ext_set_do_ch(boardId, ptbId, doChannel, doOff); //Set Do channel 0 to on

                    //Set pt line data
                    Line.Dim = 2;
                    Line.Pos = new Double[] { 0, 0, 0, 0, 0, 0 };

                    //Push 4th point to buffer
                    ret = APS168.APS_pt_line(boardId, ptbId, ref Line, ref Status);
                    Logger.WriteLog(Logger.LogType.Info, "AdLink_PCIE", "point_table_2D__Check()", "Point 4", "Fourth line point added.");
                }

                ret = APS168.APS_pt_start(boardId, ptbId);
                Logger.WriteLog(Logger.LogType.Info, "AdLink_PCIE", "point_table_2D__Check()", "Start", "Point table motion started.");
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "AdLink_PCIE", "point_table_2D__Check()", "Exception Error", ex.ToString());
            }
        }

        /// <summary>Performs gear motion by linking a slave axis to a master axis with defined ratio, moves the master, and disables gear mode after motion.</summary>
        public void gear__Check(Int32[] Axis_ID_Array)
        {
            Int32 masterAxis = Axis_ID_Array[0];
            Int32 slaveAxis = Axis_ID_Array[1];
            Int32 i = 0;
            Int32 status = 0;
            ASYNCALL p = new ASYNCALL();
            Int32 ret = 0;
            try
            {
                //Check servo on or not
                for (i = 0; i < 2; i++)
                {
                    APS168.APS_set_servo_on(Axis_ID_Array[i], 1);
                    Logger.WriteLog(Logger.LogType.Info, "AdLink_PCIE", "gear__Check()", "Servo", $"Servo ON for Axis {Axis_ID_Array[i]}");
                }
                Thread.Sleep(500); // Additional wait for stability

                APS168.APS_get_gear_status(slaveAxis, ref status);
                //status == 0, Disable mode
                //status == 1, Gear mode
                //status == 2. Gantry mode

                if (status == 0)
                {
                    //Select master Axis command to be slaveAxis's master
                    ret = APS168.APS_set_axis_param(slaveAxis, (Int32)APS_Define.PRA_GEAR_MASTER, masterAxis);

                    //Set Gear engage rate
                    ret = APS168.APS_set_axis_param_f(slaveAxis, (Int32)APS_Define.PRA_GEAR_ENGAGE_RATE, 10000.0);

                    //set Gear ratio
                    ret = APS168.APS_set_axis_param_f(slaveAxis, (Int32)APS_Define.PRA_GEAR_RATIO, 2.0);

                    //Set E-gear gantry mode protection level 1
                    ret = APS168.APS_set_axis_param_f(slaveAxis, (Int32)APS_Define.PRA_GANTRY_PROTECT_1, 10000.0);

                    //Set E-gear gantry mode protection level 2
                    ret = APS168.APS_set_axis_param_f(slaveAxis, (Int32)APS_Define.PRA_GANTRY_PROTECT_2, 20000.0);

                    //Set to Standard mode (0: Disable, 1: Standard mode, 2: Gantry mode.)
                    ret = APS168.APS_start_gear(slaveAxis, 1);
                }

                //Start master axis relative p to p move
                ret = APS168.APS_ptp(masterAxis, (Int32)APS_Define.OPT_RELATIVE, 1000.0, ref p);
                Logger.WriteLog(Logger.LogType.Info, "AdLink_PCIE", "gear__Check()", "Motion", $"Master axis {masterAxis} relative PTP move of 1000 units started.");

                //Wait for motion done
                Thread.Sleep(1200);

                //Disable Standard mode (0: Disable, 1: Standard mode, 2: Gantry mode.)
                ret = APS168.APS_start_gear(slaveAxis, 0);
                Logger.WriteLog(Logger.LogType.Info, "AdLink_PCIE", "gear__Check()", "GearStop", $"Gear mode disabled for slave axis {slaveAxis}.");
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "AdLink_PCIE", "gear__Check()", "Exception Error", ex.ToString());
            }
        }

        /// <summary>Sets up and waits for an IMDN interrupt on a specified axis, handles the interrupt, and disables it afterward.</summary>
        public Int32 interrupt__Check(Int32 Board_ID, Int32 Axis_num)
        {
            try 
            { 
            // This _Check shows how interrupt functions work.
            Int32 board_id = Board_ID;
            Int32 int_no;      // Interrupt number
            Int32 return_code; // function return code
            Int32 item = Axis_num;    // Axis #? interrupt
            Int32 factor = 12; // factor number = 12 IMDN interrupt

            // Step 1: set interrupt factor ( factor = IMDN )
            // ³]©w­nµ¥«Ýªº¤¤Â_¨Æ¥ó
            int_no = APS168.APS_set_int_factor(board_id, item, factor, 1);

            // Step 2: set interrupt main switch 
            // ³]©w¤¤Â_Á`¶}Ãö
            APS168.APS_int_enable(board_id, 1); // Enable the interrupt main switch

            // Step 3: wait interrupt.
            // µ¥«Ý¤¤Â_Ä²µo
            return_code = APS168.APS_wait_single_int(int_no, -1); //Wait interrupt

            if (return_code == (Int32)APS_Define.ERR_NoError)
            { //Interrupt occurred	
                //Step 4: ­«¸m¤¤Â_¬°¬°Ä²µoª¬ºA
                APS168.APS_reset_int(int_no);
                    Logger.WriteLog(Logger.LogType.Info, "AdLink_PCIE", "interrupt__Check()", "Execution Error", $" {int_no} ");
                }

            // Step 5: Disable interrupt at the end of program.
            // Ãö³¬¤¤Â_¨Æ¥ó©M¤¤Â_Á`¶}Ãö
            APS168.APS_set_int_factor(board_id, item, factor, 0);
            APS168.APS_int_enable(board_id, 0);

            return return_code;
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "AdLink_PCIE", "interrupt__Check()", "Exception",$" {ex.Message}");
                return -1; // Or another error code depending on your convention
            }
        }

        /// <summary>
        /// Demonstrates digital I/O operations by reading the current digital output and input states,
        /// modifying specific digital output channels, and writing the updated output states to the specified board.
        /// </summary>
        /// <param name="Board_ID">The identifier of the board to perform digital I/O operations on.</param>

        public void DIO_check(Int32 Board_ID)
        {
            if (Is_CARD_INITIAL() == NO)
            {
                return;
            }
            try
            {
                Int32 __MAX_DO_CH = (24);
                Int32 __MAX_DI_CH = (24);

                Int32 digital_output_value = 0;
                Int32 digital_input_value = 0;

                Int32[] do_ch = new Int32[__MAX_DO_CH];
                Int32[] di_ch = new Int32[__MAX_DI_CH];
                Int16 i;

                //****** Read digital output channels *****************************
                APS168.APS_read_d_output(Board_ID, 0, ref digital_output_value);
                Logger.WriteLog(Logger.LogType.Info, "AdLink_PCIE", "DIO_check()", "Read Output",
            $"Initial DO Value: {Convert.ToString(digital_output_value, 2).PadLeft(24, '0')}");

                for (i = 0; i < __MAX_DO_CH; i++)
                    do_ch[i] = ((digital_output_value >> i) & 1);

                //************ Write digital output channels _Checks *************
                do_ch[0] = 1;  // set 0 or 1
                do_ch[2] = 1;  // set 0 or 1
                do_ch[4] = 1;  // set 0 or 1

                digital_output_value = 0;
                for (i = 0; i < __MAX_DO_CH; i++)
                    digital_output_value |= (do_ch[i] << i);


                APS168.APS_write_d_output(Board_ID, 0, digital_output_value);

                APS168.APS_read_d_input(Board_ID, 0, ref digital_input_value);

                for (i = 0; i < __MAX_DI_CH; i++)
                { 
                    di_ch[i] = ((digital_input_value >> i) & 1);
                }
            }
              catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "AdLink_PCIE", "DIO_check()", "Exception",
                    $"Exception in DIO_check: {ex.Message}");
            }
        }

        /// <summary>
        /// Demonstrates analog input and output operations on the specified board.</summary>
        /// <param name="Board_ID">The identifier of the board to perform analog I/O operations on.</param>
        public void AIO_check(Int32 Board_ID)
        {
            try
            {
                Int32 Channel_No = 0;
                double analog_input_volt = 0.0;
                double analog_output_volt = 0.0;

                APS168.APS_read_a_input_value(Board_ID, Channel_No, ref analog_input_volt);

                analog_output_volt = 1.5; // 1.5 volt
                APS168.APS_write_a_output_value(Board_ID, Channel_No, analog_output_volt);

                APS168.APS_read_a_output_value(Board_ID, Channel_No, ref analog_output_volt);
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "AdLink_PCIE", "AIO_check()", "Exception", $" {ex.Message}");
            }
        }

        #endregion

        #region "Axis_Monitor"
        /// <summary>
        /// Displays axis monitoring information such as card name, board ID, channel,
        /// total axis, start axis ID, and current axis index.
        /// Shows a message box with the monitoring details. Does nothing if the card is not initialized.
        /// </summary>
        public void Axis_Monitor()
        {
            if (v_is_card_initialed == 0)
            {
                // MessageBox.Show("Card not initialized");
                Logger.WriteLog(Logger.LogType.Error, "AdLink_PCIE", "Axis_Monitor()", "Execution Error", "Card not initialized");
                return;
            }

            // Display monitor information
            string monitorInfo = $"Card Name: {v_card_name}\n" +
                                 $"Board ID: {v_board_id}\n" +
                                 $"Channel: {v_channel}\n" +
                                 $"Total Axis: {v_total_axis}\n" +
                                 $"Start Axis ID: {v_StartAxisID}\n" +
                                 $"Current Axis Index: {v_CurrentAxisIDIndex}";

            // MessageBox.Show(monitorInfo, "Axis Monitor Details", MessageBoxButtons.OK, MessageBoxIcon.Information);
            Logger.WriteLog(Logger.LogType.Info, "AdLink_PCIE", "Axis_Monitor()", "ShowAxisMonitorInfo", monitorInfo);
        }
       
        /// <summary>
        /// Initializes the axis monitor by starting the timer, generating the axis ID list,
        /// setting the current axis ID, and initializing status label lists for MIO and MSTS signals.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">Event arguments.</param>
        public void Axis_Monitor_Load() //check
        {
            try
            {
                List<int> axisIDList = new List<int>();

                for (int j = 0; j < v_total_axis; j++)
                {
                    axisIDList.Add(j + v_StartAxisID);
                }

                // Set current axis using index
                v_CurrentAxisID = axisIDList[v_CurrentAxisIDIndex];
                // Replace CheckBox[] with List<string> for signal labels
                List<string> MIO = new List<string>
            {"cbALM", "cBPEL", "cBMEL", "cBORG", "cBEMG", "cBINP", "cBSVON", "cBSCL", "cBSPEL", "cBSMEL", "cBOP" };

                List<string> MSTS = new List<string>
            {"cBCSTP", "cBVM", "cBACC", "cBDEC", "cBDIR", "cBMDN", "cBHMV", "cBWAIT", "cBPTB", "cBJOG",
                    "cBASTP", "cBBLD", "cBPRED", "cBPOSTD", "cBGER", "cBPSR", "cBGRY"};
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "AdLink_PCIE", "Axis_Monitor_Load()", "Exception", $" {ex.Message}");
            }

        }

        /// <summary>
        /// Enables the servo on the currently selected axis.
        /// </summary>
        /// 
        public bool ServoOn(bool safety)
        {
            try
            {
                return EnableServo();
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "AdLink", "", ex.Message, ex.ToString());
                return false;

            }
        }

        public bool ServoOFF()
        {
            return DisableServo();
        }
        public bool EnableServo()
        {
            try
            {
                Int32 Axis_ID = v_CurrentAxisID;
                APS168.APS_set_servo_on(Axis_ID, ON);
                return true;
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "AdLink", "", ex.Message, ex.ToString());
                return false;
                
            }
            
        }
        /// <summary>
        /// Disables the servo on the currently selected axis.
        /// </summary>
        public bool DisableServo()
        {
            try
            {
                Int32 Axis_ID = v_CurrentAxisID;
                APS168.APS_set_servo_on(Axis_ID, OFF);
                return true;
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "AdLink", "", ex.Message, ex.ToString());
                return false;
            }
            
        }

        /// <summary>
        /// Resets the command and feedback positions to zero for the currently selected axis.
        /// </summary>
        public bool ResetPosition()
        {
            try
            {
                Int32 Global_Axishand = v_CurrentAxisID;
                APS168.APS_set_command_f(Global_Axishand, 0.0);
                APS168.APS_set_position_f(Global_Axishand, 0.0);
                return true;
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "AdLink", "", ex.Message, ex.ToString());
                return false;
            }            
        }

        #endregion

        #region "Servo"

        /// <summary>
        /// Checks whether the specified Axis_ID is out of the valid range.
        /// Displays an error message box if invalid.
        /// </summary>
        /// <param name="Axis_ID">The axis ID to check.</param>
        /// <returns>YES if invalid, otherwise NO.</returns>
        public Int32 Is_axis_err()
        {
            if (Global_Axishand < 0 || Global_Axishand >= (v_StartAxisID + v_total_axis))
            {
                //  MessageBox.Show("User Input Axis_ID Error !");
               Logger.WriteLog(Logger.LogType.Error, "AdLink_PCIE", "Is_axis_err()", "Execution Error", $"User Input Axis_ID Error: {Global_Axishand}");

                return YES;
            }
            else
                return NO;
        }

        /// <summary>
        /// Checks motion done status of the selected axis and shows a message box with the result.
        /// </summary>
        /// <param name="sender">Event sender.</param>
        /// <param name="e">Event arguments.</param>
        public void Motion_Done_Check()
        {
            if (Is_CARD_INITIAL() == NO) return;
            if (Is_FieldBus_Start() == NO) return;
            Int32 ret = 0;
            //Int32 Axis_ID    = Int32.Parse(textBox1.Text);
            //Int32 Axis_ID = selectedAxisIndex + v_StartAxisID;

            Int32 Stop_Code = 0;

            if (Is_axis_err() == YES) return;

            ret = check_motion_done(ref Stop_Code);

            // Display motion done status
            switch (ret)
            {
                case 0:
                    //MessageBox.Show("In Motion at Axis:  " + Axis_ID.ToString());
                    Logger.WriteLog(Logger.LogType.Info, "AdLink_PCIE", "Motion_Done_Check()", "Motion Status", $"In Motion at Axis: {Global_Axishand}");
                    break;
                case 1:
                    // MessageBox.Show("Motion done at Axis:  " + Axis_ID.ToString());
                    Logger.WriteLog(Logger.LogType.Info, "AdLink_PCIE", "Motion_Done_Check()", "Motion Status", $"Motion done at Axis: {Global_Axishand}");
                    break;
                case -1:
                   // MessageBox.Show("Error stop at Axis:  " + Axis_ID.ToString());
                    Logger.WriteLog(Logger.LogType.Error, "AdLink_PCIE", "Motion_Done_Check()", "Motion Status", $"Error stop at Axis: {Global_Axishand}");
                    break;
            }


        }

        /// <summary>
        /// Performs homing operation on the selected axis.
        /// </summary>
        /// <param name="sender">Event sender.</param>
        /// <param name="e">Event arguments.</param>
        public bool Homing(uint dir, uint homingtype)
        {
            try
            {
                if (Is_CARD_INITIAL() == NO) return false;
                if (Is_FieldBus_Start() == NO) return false;
                //Int32 Axis_ID = Int32.Parse(textBox1.Text);
                // Int32 Axis_ID = selectedAxisIndex + v_StartAxisID;
                if (Is_axis_err() == YES) return false;

                Logger.WriteLog(Logger.LogType.Info, "AdLink_PCIE", "Homing()", "Call", $" home move : {Global_Axishand}");
                return home_move(dir);
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "AdLink_PCIE", "", ex.Message, $"{ex.ToString()}");
                return false;
            }
        }

        /// <summary>
        /// Executes the homing procedure on the specified axis by configuring necessary parameters and initiating the home move command.
        /// </summary>
        /// <param name="Axis_ID">The ID of the axis on which to perform the homing operation.</param>
        /// <remarks>
        /// This method sets the home mode, direction, velocity, acceleration, and position shift parameters. 
        /// If the servo is not already enabled, it enables the servo before starting the home move.
        /// </remarks>

        private bool home_move(uint dir)
        {
            //This _Check shows how home move operation
           // Int32 axis_id = Axis_ID;
            Int32 return_code = 0;

            try
            {
                // 1. Configure home parameters
                APS168.APS_set_axis_param(Global_Axishand, (Int32)APS_Define.PRA_HOME_MODE, 0); // Home mode
                APS168.APS_set_axis_param(Global_Axishand, (Int32)APS_Define.PRA_HOME_DIR, (int)dir); // Home direction
                APS168.APS_set_axis_param_f(Global_Axishand, (Int32)APS_Define.PRA_HOME_CURVE, 0); // T-curve
                APS168.APS_set_axis_param_f(Global_Axishand, (Int32)APS_Define.PRA_HOME_ACC, 1000000); // Acceleration
                APS168.APS_set_axis_param_f(Global_Axishand, (Int32)APS_Define.PRA_HOME_VM, 100000); // Max velocity
                APS168.APS_set_axis_param_f(Global_Axishand, (Int32)APS_Define.PRA_HOME_VO, 50000); // VO speed
                APS168.APS_set_axis_param(Global_Axishand, (Int32)APS_Define.PRA_HOME_EZA, 0); // EZ alignment
                APS168.APS_set_axis_param_f(Global_Axishand, (Int32)APS_Define.PRA_HOME_SHIFT, 0); // Shift distance
                APS168.APS_set_axis_param_f(Global_Axishand, (Int32)APS_Define.PRA_HOME_POS, 0); // Final position

                // 2. Servo On if off
                if (((APS168.APS_motion_io_status(Global_Axishand) >> (Int32)APS_Define.MIO_SVON) & 1) == 0)
                {
                    APS168.APS_set_servo_on(Global_Axishand, 1);
                    Thread.Sleep(500); // Wait for servo stability
                    Logger.WriteLog(Logger.LogType.Info, "Adlink_PCIE", "home_move()", "INFO", $"Servo turned ON for Axis {Global_Axishand}");
                }

                // 3. Start Homing
                return_code = APS168.APS_home_move(Global_Axishand);
                if (return_code != (Int32)APS_Define.ERR_NoError)
                {
                    string msg = $"Failed to start home move on Axis {Global_Axishand}. Error Code: {return_code}";
                    Logger.WriteLog(Logger.LogType.Error, "Adlink_PCIE", "home_move()", "Exception Error", msg);
                    return false;
                }
                else
                {
                    Logger.WriteLog(Logger.LogType.Info, "Adlink_PCIE", "home_move()", "SUCCESS", $"Home move started successfully on Axis {Global_Axishand}");
                }
                return true;
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "Adlink_PCIE", "home_move()", "Execution Error", ex.ToString());
                return false;
            }

        }

        /// <summary>
        /// Starts velocity move on the selected axis.
        /// </summary>
        /// <param name="sender">Event sender.</param>
        /// <param name="e">Event arguments.</param>
        public void Velocity_Move_Check()
        {
           
            try
            {
                if (Is_CARD_INITIAL() == NO) return;
                if (Is_FieldBus_Start() == NO) return;
                //Int32 Axis_ID = Int32.Parse(textBox1.Text);
                //Int32 Axis_ID = selectedAxisIndex + v_StartAxisID;
                if (Is_axis_err() == YES) return;

                Logger.WriteLog(Logger.LogType.Info, "AdLink_PCIE", "Velocity_Move_Check()", "Call", $"velocity move: {Global_Axishand}");
                velocity_move();
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "AdLink_PCIE", "Velocity_Move_Check()", "Exception", $"{ex.Message}");
            }
        }

        /// <summary>
        /// Starts continuous jog move on the selected axis.
        /// </summary>
        /// <param name="sender">Event sender.</param>
        /// <param name="e">Event arguments.</param>
        public void Jog_ON()
        {
            try
            {
                if (Is_CARD_INITIAL() == NO) return;
                if (Is_FieldBus_Start() == NO) return;
                //Int32 Axis_ID = Int32.Parse(textBox1.Text);
                //Int32 Axis_ID = selectedAxisIndex + v_StartAxisID;
                if (Is_axis_err() == YES) return;

                Logger.WriteLog(Logger.LogType.Info, "AdLink_PCIE", "Jog_Check()", "Call",$"jog move with Axis_ID: {Global_Axishand}");
                jog_move_continuous_mode();
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "AdLink_PCIE", "Jog_Check()", "Exception", $"{ex.Message}");
            }
        }

        /// <summary>
        /// Stops jog move on the selected axis.
        /// </summary>
        /// <param name="sender">Event sender.</param>
        /// <param name="e">Event arguments.</param>
        public void Jog_OFF()
        {
            try
            {
                if (Is_CARD_INITIAL() == NO) return;
                if (Is_FieldBus_Start() == NO) return;
                //Int32 Axis_ID = Int32.Parse(textBox1.Text);
                //Int32 Axis_ID = selectedAxisIndex + v_StartAxisID;
                if (Is_axis_err() == YES) return;

                Logger.WriteLog(Logger.LogType.Info, "AdLink_PCIE", "Jog_off_Check()", "Call", $"jog start(Axis_ID: {Global_Axishand}, Direction: 1 & 0)");
               
                APS168.APS_jog_start(Global_Axishand, 1);
                APS168.APS_jog_start(Global_Axishand, 0);
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "AdLink_PCIE", "Jog_off_Check()", "Exception", $" {ex.Message}");
            }
        }

        /// <summary>
        /// Starts point-to-point move on the selected axis.
        /// </summary>
        /// <param name="sender">Event sender.</param>
        /// <param name="e">Event arguments.</param>
        public void P2P_Move()
        {
            try
            {
                if (Is_CARD_INITIAL() == NO) return;
                if (Is_FieldBus_Start() == NO) return;
                //Int32 Axis_ID = Int32.Parse(textBox1.Text);
                //Int32 Axis_ID = selectedAxisIndex + v_StartAxisID;
                if (Is_axis_err() == YES) return;
                Logger.WriteLog(Logger.LogType.Info, "AdLink_PCIE", "P2P_Move_Check()", "Call", $" {Global_Axishand}");
                p2p_Check();
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "AdLink_PCIE", "P2P_Move_Check()", "Exception", $"{ex.Message}");
            }

        }

        /// <summary>
        /// Performs deceleration stop on the selected axis.
        /// </summary>
        /// <param name="sender">Event sender.</param>
        /// <param name="e">Event arguments.</param>
        public void Stop_Move_Check()
        {
            try
            {
                if (Is_CARD_INITIAL() == NO) return;
                if (Is_FieldBus_Start() == NO) return;
                //Int32 Axis_ID = Int32.Parse(textBox1.Text);
                //Int32 Axis_ID = selectedAxisIndex + v_StartAxisID;
                if (Is_axis_err() == YES) return;

                Logger.WriteLog(Logger.LogType.Info, "AdLink_PCIE", "Stop_Move_Check()", "Call", $"deceleration_stop (Axis_ID: {Global_Axishand})");
                deceleration_stop__Check();
                
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "AdLink_PCIE", "Stop_Move_Check()", "Exception", $" {ex.Message}");
            }
        }

        /// <summary>
        /// Performs emergency stop on the selected axis.
        /// </summary>
        /// <param name="sender">Event sender.</param>
        /// <param name="e">Event arguments.</param>
        public void EMG_Stop_Check()
        {
            try
            {
                if (Is_CARD_INITIAL() == NO) return;
                if (Is_FieldBus_Start() == NO) return;
                //Int32 Axis_ID = Int32.Parse(textBox1.Text);
                //Int32 Axis_ID = selectedAxisIndex + v_StartAxisID;
                if (Is_axis_err() == YES) return;

                Logger.WriteLog(Logger.LogType.Info, "AdLink_PCIE", "EMG_Stop_Check()", "Initialization", $" Axis_ID: {Global_Axishand}");
                emg_stop__Check();
                
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "AdLink_PCIE", "EMG_Stop_Check()", "Exception Error", ex.ToString());
            }
        }
        #endregion

        #region"Interpolation"
        /// <summary>
        /// Executes 2D line interpolation for the selected axis and the next axis.
        /// Wraps around to the first axis if the selected axis is the last one.
        /// </summary>
        /// <param name="sender">Event sender.</param>
        /// <param name="e">Event arguments.</param>
        public void _2D_Line_Check()
        {
            try
            {
                if (Is_CARD_INITIAL() == NO) return;
                if (Is_FieldBus_Start() == NO) return;
                //Int32 Axis_ID = Int32.Parse(textBox1.Text);
                //Int32 Axis_ID = selectedAxisIndex + v_StartAxisID;
                if (Is_axis_err() == YES) return;

                Int32[] Axis_ID_Array = new Int32[2];

                // Logic to select the next axis
                if (Global_Axishand == (v_total_axis - 1))
                {
                    Axis_ID_Array[0] = Global_Axishand;
                    Axis_ID_Array[1] = v_StartAxisID; // Loop back to the first axis
                }
                else
                {
                    Axis_ID_Array[0] = Global_Axishand;
                    Axis_ID_Array[1] = Global_Axishand + 1; // Next axis in sequence
                }


                interpolation_2D_line__Check(Axis_ID_Array);
                Logger.WriteLog(Logger.LogType.Info, "AdLink_PCIE", "_2D_Line_Check()", "Initialization",
           $"Starting with Axis_ID_Array: [{Axis_ID_Array[0]}, {Axis_ID_Array[1]}]");

            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "AdLink_PCIE", "_2D_Line_Check()", "Exception Error", ex.ToString());
            }
        }

        /// <summary>
        /// Executes 2D arc interpolation for the selected axis and the next axis.
        /// Wraps around to the first axis if the selected axis is the last one.
        /// </summary>
        /// <param name="sender">Event sender.</param>
        /// <param name="e">Event arguments.</param>
        public void _2D_Arc_Check()
        {
            try
            {
                if (Is_CARD_INITIAL() == NO) return;
                if (Is_FieldBus_Start() == NO) return;
                //Int32 Axis_ID = Int32.Parse(textBox1.Text);
                //Int32 Axis_ID = selectedAxisIndex + v_StartAxisID;
                if (Is_axis_err() == YES) return;

                Int32[] Axis_ID_Array = new Int32[2];

                if (Global_Axishand == (v_total_axis - 1))
                {
                    Axis_ID_Array[0] = Global_Axishand;
                    Axis_ID_Array[1] = v_StartAxisID;
                }
                else
                {
                    Axis_ID_Array[0] = Global_Axishand;
                    Axis_ID_Array[1] = Global_Axishand + 1;
                }

                interpolation_2D_arc__Check(Axis_ID_Array);
                Logger.WriteLog(Logger.LogType.Info, "AdLink_PCIE", "_2D_Arc_Check()", "Initialization",$" [{Axis_ID_Array[0]}, {Axis_ID_Array[1]}]");

            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "AdLink_PCIE", "_2D_Arc_Check()", "Exception Error", ex.ToString());
            }
        }

        /// <summary>
        /// Executes 3D arc interpolation for the selected axis and the next two axes.
        /// Wraps around to the first axes if near the end of the axis range.
        /// </summary>
        /// <param name="sender">Event sender.</param>
        /// <param name="e">Event arguments.</param>
        public void _3D_Arc_Check()
        {
            try
            {
                if (Is_CARD_INITIAL() == NO) return;
                if (Is_FieldBus_Start() == NO) return;
                //Int32 Axis_ID = Int32.Parse(textBox1.Text);
                //Int32 Axis_ID = selectedAxisIndex + v_StartAxisID;
                if (Is_axis_err() == YES) return;

                Int32[] Axis_ID_Array = new Int32[3];

                if (Global_Axishand == (v_total_axis - 2))
                {
                    Axis_ID_Array[0] = Global_Axishand;
                    Axis_ID_Array[1] = Global_Axishand + 1;
                    Axis_ID_Array[2] = v_StartAxisID;
                }
                else if (Global_Axishand == (v_total_axis - 1))
                {
                    Axis_ID_Array[0] = Global_Axishand;
                    Axis_ID_Array[1] = v_StartAxisID;
                    Axis_ID_Array[2] = v_StartAxisID + 1;
                }
                else
                {
                    Axis_ID_Array[0] = Global_Axishand;
                    Axis_ID_Array[1] = Global_Axishand + 1;
                    Axis_ID_Array[2] = Global_Axishand + 2;
                }

                interpolation_3D_arc__Check(Axis_ID_Array);
                Logger.WriteLog(Logger.LogType.Info, "AdLink_PCIE", "_3D_Arc_Check()", "Initialization",$" [{Axis_ID_Array[0]}, {Axis_ID_Array[1]}, {Axis_ID_Array[2]}]");
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "AdLink_PCIE", "_3D_Arc_Check()", "Exception Error", ex.ToString());
            }
        }

        /// <summary>
        /// Executes 3D helical interpolation for the selected axis and the next two axes.
        /// Wraps around to the first axes if near the end of the axis range.
        /// </summary>
        /// <param name="sender">Event sender.</param>
        /// <param name="e">Event arguments.</param>
        public void _3D_Helical_Check()
        {
            try
            {
                if (Is_CARD_INITIAL() == NO) return;
                if (Is_FieldBus_Start() == NO) return;
                //Int32 Axis_ID = Int32.Parse(textBox1.Text);
                //Int32 Axis_ID = selectedAxisIndex + v_StartAxisID;
                if (Is_axis_err() == YES) return;

                Int32[] Axis_ID_Array = new Int32[3];

                if (Global_Axishand == (v_total_axis - 2))
                {
                    Axis_ID_Array[0] = Global_Axishand;
                    Axis_ID_Array[1] = Global_Axishand + 1;
                    Axis_ID_Array[2] = v_StartAxisID;
                }
                else if (Global_Axishand == (v_total_axis - 1))
                {
                    Axis_ID_Array[0] = Global_Axishand;
                    Axis_ID_Array[1] = v_StartAxisID;
                    Axis_ID_Array[2] = v_StartAxisID + 1;
                }
                else
                {
                    Axis_ID_Array[0] = Global_Axishand;
                    Axis_ID_Array[1] = Global_Axishand + 1;
                    Axis_ID_Array[2] = Global_Axishand + 2;
                }

                interpolation_3D_helical__Check(Axis_ID_Array);
                Logger.WriteLog(Logger.LogType.Info, "AdLink_PCIE", "_3D_Helical_Check()", "Initialization",$"Axis_ID_Array: [{Axis_ID_Array[0]}, {Axis_ID_Array[1]}, {Axis_ID_Array[2]}]");
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "AdLink_PCIE", "_3D_Helical_Check()", "Exception Error", ex.ToString());
            }
        }

        /// <summary>
        /// Executes 2D contour interpolation for the selected axis and the next axis.
        /// Wraps around to the first axis if the selected axis is the last one.
        /// </summary>
        /// <param name="sender">Event sender.</param>
        /// <param name="e">Event arguments.</param>
        public void _2D_Contour_Check()
        {
            try
            {
                if (Is_CARD_INITIAL() == NO) return;
                if (Is_FieldBus_Start() == NO) return;
                //Int32 Axis_ID = Int32.Parse(textBox1.Text);
                //Int32 Axis_ID = selectedAxisIndex + v_StartAxisID;
                if (Is_axis_err() == YES) return;

                Int32[] Axis_ID_Array = new Int32[2];

                if (Global_Axishand == (v_total_axis - 1))
                {
                    Axis_ID_Array[0] = Global_Axishand;
                    Axis_ID_Array[1] = v_StartAxisID;
                }
                else
                {
                    Axis_ID_Array[0] = Global_Axishand;
                    Axis_ID_Array[1] = Global_Axishand + 1;
                }

                contour_2D__Check(Axis_ID_Array);
                Logger.WriteLog(Logger.LogType.Info, "AdLink_PCIE", "_2D_Contour_Check()", "Initialization",
            $"Starting with Axis_ID_Array: [{Axis_ID_Array[0]}, {Axis_ID_Array[1]}]");
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "AdLink_PCIE", "_2D_Contour_Check()", "Exception Error", ex.ToString());
            }
        }

        /// <summary>
        /// Executes 2D point table command for the selected axis and the next axis.
        /// Wraps around to the first axis if the selected axis ID is 7.
        /// </summary>
        /// <param name="sender">Event sender.</param>
        /// <param name="e">Event arguments.</param>
        public void Point_Table_Check()
        {
            try
            {
                if (Is_CARD_INITIAL() == NO) return;
                if (Is_FieldBus_Start() == NO) return;
                //Int32 Axis_ID = Int32.Parse(textBox1.Text);
                //Int32 Axis_ID = selectedAxisIndex + v_StartAxisID;
                if (Is_axis_err() == YES) return;

                Int32[] Axis_ID_Array = new Int32[2];

                if (Global_Axishand == 7)
                {
                    Axis_ID_Array[0] = 7;
                    Axis_ID_Array[1] = 0;
                }
                else
                {
                    Axis_ID_Array[0] = Global_Axishand;
                    Axis_ID_Array[1] = Global_Axishand + 1;
                }

                point_table_2D__Check(v_board_id, Axis_ID_Array);
                Logger.WriteLog(Logger.LogType.Info, "AdLink_PCIE", "Point_Table_Check()", "Initialization",$"S Axis_ID_Array: [{Axis_ID_Array[0]}, {Axis_ID_Array[1]}]");

            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "AdLink_PCIE", "Point_Table_Check()", "Exception Error", ex.ToString());
            }
        }

        /// <summary>
        /// Executes gear gantry command for the selected axis and the next axis.
        /// Wraps around to the first axis if the selected axis ID is 7.
        /// </summary>
        /// <param name="sender">Event sender.</param>
        /// <param name="e">Event arguments.</param>
        public void Gear_Gantry_Check()
        {
            try
            {
                if (Is_CARD_INITIAL() == NO) return;
                if (Is_FieldBus_Start() == NO) return;
                //Int32 Axis_ID = Int32.Parse(textBox1.Text);
                //Int32 Axis_ID = selectedAxisIndex + v_StartAxisID;
                if (Is_axis_err() == YES) return;

                Int32[] Axis_ID_Array = new Int32[2];

                if (Global_Axishand == 7)
                {
                    Axis_ID_Array[0] = 7;
                    Axis_ID_Array[1] = 0;
                }
                else
                {
                    Axis_ID_Array[0] = Global_Axishand;
                    Axis_ID_Array[1] = Global_Axishand + 1;
                }
                Logger.WriteLog(Logger.LogType.Info, "AdLink_PCIE", "Gear_Gantry_Check()", "Initialization", $"Preparing gear motion with Axis_ID_Array: [{Axis_ID_Array[0]}, {Axis_ID_Array[1]}]");
                gear__Check(Axis_ID_Array);
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "AdLink_PCIE", "Gear_Gantry_Check()", "Exception Error", ex.ToString());
            }
        }
        #endregion

        #region "Aux_Function"
        /// <summary>
        /// Handles the SDO operation initiation.
        /// Displays a message box indicating the SDO operation has started for the current board ID.
        /// </summary>
        /// <param name="sender">Event sender.</param>
        /// <param name="e">Event arguments.</param>
        public void SDO_Operation()
        {
            if (Is_CARD_INITIAL() == NO) return;
            if (Is_FieldBus_Start() == NO) return;

            // Replace the Form logic with a MessageBox or direct method call
            // MessageBox.Show($"SDO Operation started for Board ID: {v_board_id}","SDO Operation",MessageBoxButtons.OK,MessageBoxIcon.Information);
            string boardInfo = $"SDO Operation started for Board ID: {v_board_id}";

            Logger.WriteLog(Logger.LogType.Info, "AdLink_PCIE", "SDO_Operation", boardInfo, "SDO Operation");


        }

        /// <summary>
        /// Handles the PDO operation by retrieving the last field bus scan information.
        /// Displays the total number of slaves on the bus in a message box.
        /// </summary>
        /// <param name="sender">Event sender.</param>
        /// <param name="e">Event arguments.</param>
        public void PDO_Operation()
        {
            Int32 ret = 0;
            Int32 BUS_No = 0;
            Int32 Board_ID = v_board_id;
            Int32[] Info_Array = new Int32[1];
            Int32 Info_Count = 0;

            if (Is_CARD_INITIAL() == NO) return;
            if (Is_FieldBus_Start() == NO) return;

            // Retrieve the PDO information
            ret = APS168.APS_get_field_bus_last_scan_info(Board_ID, BUS_No, Info_Array, 1, ref Info_Count);

            // Display information in a MessageBox instead of a Form
            string message = $"Board ID: {Board_ID}\n" +
                             $"Slave Total Number: {Info_Array[0]}";

           // MessageBox.Show(message, "PDO Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            Logger.WriteLog(Logger.LogType.Info, "AdLink_PCIE", "PDO_Operation()", "PDO Information", message);
        }
        
        #endregion

    }
}
