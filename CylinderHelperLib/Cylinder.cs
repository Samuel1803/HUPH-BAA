#region HEADER
/**************************************************************************************************
 * File Name     : Cylinder.cs
 * Description   : This class handles the operation of pneumatic cylinders using digital IO from 
 *                 supported motion control cards (e.g., Advantech). It provides extend/retract 
 *                 functionality, state sensing, and manual async operation with safety checks.
 * 
 * Author        : Saran Raj M
 * Created On    : 06-Jun-2025
 * Last Modified : 18-Aug-2025
 * 
 * Change Log:
 * -----------------------------------------------------------------------------------------------
 * Date         Author        Description
 * ----------   ------------  ---------------------------------------------------------------------
 * 06-Jun-2025  Saran Raj M   Initial creation of Cylinder class for Advantech.  
 *                            Note: WriteOps port is Set to 1 for testing purpose.
 *                            
 * 12-Jul-2025  Saran Raj M   WriteOps port is Set to 1 for testing purpose. removed.
 *                            Added input State boolean properties (isExtended, isRetracted)
 *                            Handled Stop method for 5/3 valve
 *                            
 * 01-Aug-2025  Saran Raj M   For Reading and Writing, Delegate is used to handle the Project Functions
 *                            
 * 18-Aug-2025  Saran Raj M   Handling Multiple Inputs and Outputs for Single Cylinder           
 * 
 * 03-Sep-2025  Saran Raj M   Applying OOD approach and Ecode Handling
 **************************************************************************************************/
#endregion


using ExceptionLib;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CylinderHelperLib
{



    /// <summary>
    /// Properties configuration for a pneumatic cylinder.
    /// </summary>
    public class CylinderProperties
    {
        #region Public Properties
        /// <summary>
        /// valve type of the cylinder 
        /// </summary>
        public int valve_type { get; set; }

        /// <summary>
        /// Name of the cylinder for identification.
        /// </summary>
        public string cylinder_name { get; set; }

        /// <summary>
        /// Input number for the extend sensor.
        /// </summary>
        public List<int> sense_Extend { get; set; }


        /// <summary>
        /// Input number for the retract sensor.
        /// </summary>
        public List<int> sense_Retract { get; set; }

        /// <summary>
        /// Output number to activate the extend valve.
        /// </summary>
        public List<int> valve_Extend { get; set; }

        /// <summary>
        /// Output number to activate the retract valve.
        /// </summary>
        public List<int> valve_Retract { get; set; }

        /// <summary>
        /// Digital input address string for UI display - extend sensor.
        /// </summary>
        public List<string> sense_Extend_input_address { get; set; }

        /// <summary>
        /// Digital input address string for UI display - retract sensor.
        /// </summary>
        public List<string> sense_Retract_input_address { get; set; }

        /// <summary>
        /// Digital output address string for UI display - extend valve.
        /// </summary>
        public List<string> valve_Extend_output_address { get; set; }

        /// <summary>
        /// Digital output address string for UI display - retract valve.
        /// </summary>
        public List<string> valve_Retract_output_address { get; set; }

        /// <summary>
        /// Determines if the cylinder is allowed to extend.
        /// </summary>
        public bool safe_to_extend { get; set; } = true;

        /// <summary>
        /// Determines if the cylinder is allowed to retract.
        /// </summary>
        public bool safe_to_retract { get; set; } = true;

        #endregion
        /// <summary>
        /// Timeout duration (in seconds) for cylinder movement.
        /// </summary>
        public int timeout_sec { get; set; }

        /// <summary>
        /// Time (in seconds) a sensor state must be stable to be considered valid.
        /// </summary>
        public int stableCount_time { get; set; }

        /// <summary>
        /// Maximum valve open time to consider valve action (in milliseconds).
        /// </summary>
        public int valve_action_time { get; set; }

        /// <summary>
        /// Interlocking Cylinders List
        /// </summary>
        public List<Cylinder> Interlocks { get; set; } = new List<Cylinder>();

        public List<string> InterlockFailedList = new List<string>();

    }


    /// <summary>
    /// Represents the error codes for a single cylinder.
    /// </summary>
    public class CylinderErrorCodes
    {
        public int ExtendFailEcode { get; set; }
        public int RetractFailEcode { get; set; }
        public int ExtendTimeoutEcode { get; set; }
        public int RetractTimeoutEcode { get; set; }
        public int unSafeExtendEcode { get; set; }
        public int unSafeRetractEcode { get; set; }
        public int BothSensorEcode { get; set; }
        public int InterlockFailEcode { get; set; }

        // You can add more custom error codes specific to this cylinder
        public Dictionary<string, int> CustomErrors { get; } = new Dictionary<string, int>();
    }

    /// <summary>
    /// Represents a pneumatic cylinder with digital I/O control and sensor feedback.
    /// </summary>
    public class Cylinder
    {
        public CylinderProperties _props;
        public CylinderErrorCodes _errorCodes { get; private set; }
        /// <summary>
        /// Delegate for writing digital outputs.
        /// </summary>
        /// <param name="value">Value to write.</param>
        /// <param name="OpNum">Output number.</param>
        /// <returns>True if successful, otherwise false.</returns>
        public delegate bool WriteOpsDelegate(bool value, int OpNum);

        /// <summary>
        /// Delegate for reading digital inputs.
        /// </summary>
        /// <returns>Array of input states.</returns>
        public delegate bool[] ReadDIDelegate();

        private WriteOpsDelegate _writeCallback;
        private ReadDIDelegate _readCallback;

        // Timeout tracking
        private Stopwatch extend_timeout = new Stopwatch();
        private Stopwatch retract_timeout = new Stopwatch();
        private int extend_stableCount = 0;
        private int retract_stableCount = 0;

        /// <summary>
        /// Initializes a new instance of the <see cref="Cylinder"/> class.
        /// </summary>
        /// <param name="props">Cylinder configuration properties.</param>
        public Cylinder(CylinderProperties props, CylinderErrorCodes errorCodes = null)
        {
            _props = props ?? throw new ArgumentNullException(nameof(props));
            _errorCodes = errorCodes ?? new CylinderErrorCodes(); // default if not provided
        }

        #region Delegate Registration
        /// <summary>
        /// Registers the write output callback.
        /// </summary>
        /// <param name="callback">Write output delegate.</param>
        public void RegisterWriteOpsCallback(WriteOpsDelegate callback) => _writeCallback = callback;

        /// <summary>
        /// Registers the read input callback.
        /// </summary>
        /// <param name="callback">Read input delegate.</param>
        public void RegisterReadDICallback(ReadDIDelegate callback) => _readCallback = callback;
        #endregion

        /// <summary>
        /// Gets or sets whether it is safe to extend the cylinder.
        /// </summary>
        public bool safe_to_extend
        {
            get => _props.safe_to_extend;
            set => _props.safe_to_extend = value;
        }

        /// <summary>
        /// Gets or sets whether it is safe to retract the cylinder.
        /// </summary>
        public bool safe_to_retract
        {
            get => _props.safe_to_retract;
            set => _props.safe_to_retract = value;
        }

        #region CORE OPERATIONS
        /// <summary>
        /// Extends the cylinder.
        /// </summary>
        /// <returns>True if the cylinder extended successfully, otherwise false.</returns>
        public bool Cylinder_Extend(int entryMode = 1)
        {
            try
            {
                if (!CheckInterlocks(entryMode))
                {
                    return false;
                }

                bool successExtend;
                bool successRetract;
                if (IsExtended)
                {
                    return true; // Already in Extended state
                }

                if (!_props.safe_to_extend)
                {
                    Logger.WriteLog(Logger.LogType.Error, "Cylinder_Extend", _props.cylinder_name, "Safe to extend is failure.", "");
                    CommonAlarmHandler.HandleError(this._errorCodes.unSafeExtendEcode, this._props.cylinder_name);
                    return false;
                }
                if (_props.valve_type == 1) // Single-valve: only extend is used
                {
                    //bool successRetract = WriteOPS(false, valve_Retract); // Close retract valve
                    successExtend = WriteAll(true, _props.valve_Extend); // Open extend valve
                    //if (!successRetract)
                    //    Logger.WriteLog(Logger.LogType.Error, "Cylinder_Extend",cylinder_name, "Failed to close retract valve.", "");

                    if (!successExtend)
                    {
                        Logger.WriteLog(Logger.LogType.Error, "Cylinder_Extend", _props.cylinder_name, "Failed to open extend valve.", "");
                        CommonAlarmHandler.HandleError(this._errorCodes.ExtendFailEcode, this._props.sense_Extend_input_address[0]+" -- " + this._props.valve_Extend_output_address[0] + "-" + this._props.cylinder_name);
                        return false;
                    }

                }
                else if (_props.valve_type == 2)  // Dual-valve: control both extend and retract
                {
                    successRetract = WriteAll(false, _props.valve_Retract); // Close retract valve
                    successExtend = WriteAll(true, _props.valve_Extend); // Open extend valve
                    if (!successRetract)
                    {
                        Logger.WriteLog(Logger.LogType.Error, "Cylinder_Extend", _props.cylinder_name, "Failed to close retract valve.", "");
                        CommonAlarmHandler.HandleError(this._errorCodes.ExtendFailEcode, this._props.sense_Extend_input_address[0] + " -- " + this._props.valve_Extend_output_address[0] + "-" + this._props.cylinder_name);
                        return false;
                    }

                    if (!successExtend)
                    {
                        Logger.WriteLog(Logger.LogType.Error, "Cylinder_Extend", _props.cylinder_name, "Failed to open extend valve.", "");
                        CommonAlarmHandler.HandleError(this._errorCodes.ExtendFailEcode, this._props.sense_Extend_input_address[0] + " -- " + this._props.valve_Extend_output_address[0] + "-" + this._props.cylinder_name);
                        return false;
                    }
                }

                // Allow valve action to take effect
                //Thread.Sleep(_props.valve_action_time);

                // If no sensors configured, just wait valve_action_time and return true
                if ((_props.sense_Extend == null || _props.sense_Extend.Count == 0) && (_props.sense_Retract == null || _props.sense_Retract.Count == 0))
                {
                    return true;
                }

                // Otherwise, do sensor-based validation
                //if (!IsExtended && IsRetracted)
                //{
                //    Logger.WriteLog(Logger.LogType.Error, "Cylinder_Extend", _props.cylinder_name, "Failed to close retract valve.", "");
                //      CommonAlarmHandler.HandleError(this._errorCodes.ExtendFailEcode, this._props.cylinder_name);
                //   return false;
                //}

                extend_timeout.Restart();
                extend_stableCount = 0;

                while (extend_timeout.Elapsed.TotalSeconds < _props.timeout_sec)
                {
                    Thread.Sleep(10);

                    // Refresh sensor input states
                    if (IsExtended && !IsRetracted)
                    {
                        extend_stableCount++;
                        if (extend_stableCount > _props.stableCount_time)
                            return true;
                    }
                    else
                    {
                        extend_stableCount = 0;
                    }
                    if (IsBothSensed)
                    {
                        Logger.WriteLog(Logger.LogType.Error, "Cylinder_Extend", _props.cylinder_name, "Both extend and retract sensors sensed", "");
                        CommonAlarmHandler.HandleError(this._errorCodes.BothSensorEcode, this._props.sense_Extend_input_address[0] + "," + this._props.sense_Retract_input_address[0] + "-" + this._props.cylinder_name);
                        return false;
                    }

                }
                extend_timeout.Stop();
                if (!IsExtended && IsRetracted)
                {
                    Logger.WriteLog(Logger.LogType.Error, "Cylinder_Extend", _props.cylinder_name, "Failed to close retract valve.", "");
                    CommonAlarmHandler.HandleError(this._errorCodes.ExtendFailEcode, this._props.sense_Extend_input_address[0] + " -- " + this._props.valve_Extend_output_address[0] + "-" + this._props.cylinder_name);
                    return false;
                }
                Logger.WriteLog(Logger.LogType.Error, "Cylinder_Extend", _props.cylinder_name, "Extend cylinder timeout", "");
                CommonAlarmHandler.HandleError(this._errorCodes.ExtendTimeoutEcode, this._props.cylinder_name);

                return false;
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "Cylinder_Extend", _props.cylinder_name, ex.Message, ex.ToString());
                CommonAlarmHandler.HandleError(this._errorCodes.ExtendFailEcode, this._props.sense_Extend_input_address[0] + " -- " + this._props.valve_Extend_output_address[0] + "-" + this._props.cylinder_name);
                return false;

            }
        }

        /// <summary>
        /// Extends the cylinder without sensing Reed
        /// </summary>
        /// <returns>True if the cylinder extended successfully, otherwise false.</returns>
        public bool Cylinder_Extend_without_sense(int entryMode = 1)
        {
            try
            {
                if (!CheckInterlocks(entryMode))
                {
                    return false;
                }

                bool successExtend;
                bool successRetract;
                if (IsExtended)
                {
                    return true; // Already in Extended state
                }

                if (!_props.safe_to_extend)
                {
                    Logger.WriteLog(Logger.LogType.Error, "Cylinder_Extend", _props.cylinder_name, "Safe to extend is failure.", "");
                    CommonAlarmHandler.HandleError(this._errorCodes.unSafeExtendEcode, this._props.cylinder_name);
                    return false;
                }
                if (_props.valve_type == 1) // Single-valve: only extend is used
                {
                    //bool successRetract = WriteOPS(false, valve_Retract); // Close retract valve
                    successExtend = WriteAll(true, _props.valve_Extend); // Open extend valve
                    //if (!successRetract)
                    //    Logger.WriteLog(Logger.LogType.Error, "Cylinder_Extend",cylinder_name, "Failed to close retract valve.", "");

                    if (!successExtend)
                    {
                        Logger.WriteLog(Logger.LogType.Error, "Cylinder_Extend", _props.cylinder_name, "Failed to open extend valve.", "");
                        CommonAlarmHandler.HandleError(this._errorCodes.ExtendFailEcode, this._props.sense_Extend_input_address[0] + " -- " + this._props.valve_Extend_output_address[0] + "-" + this._props.cylinder_name);
                        return false;
                    }

                }
                else if (_props.valve_type == 2)  // Dual-valve: control both extend and retract
                {
                    successRetract = WriteAll(false, _props.valve_Retract); // Close retract valve
                    successExtend = WriteAll(true, _props.valve_Extend); // Open extend valve
                    if (!successRetract)
                    {
                        Logger.WriteLog(Logger.LogType.Error, "Cylinder_Extend", _props.cylinder_name, "Failed to close retract valve.", "");
                        CommonAlarmHandler.HandleError(this._errorCodes.ExtendFailEcode, this._props.sense_Extend_input_address[0] + " -- " + this._props.valve_Extend_output_address[0] + "-" + this._props.cylinder_name);
                        return false;
                    }

                    if (!successExtend)
                    {
                        Logger.WriteLog(Logger.LogType.Error, "Cylinder_Extend", _props.cylinder_name, "Failed to open extend valve.", "");
                        CommonAlarmHandler.HandleError(this._errorCodes.ExtendFailEcode, this._props.sense_Extend_input_address[0] + " -- " + this._props.valve_Extend_output_address[0] + "-" + this._props.cylinder_name);
                        return false;
                    }
                }

                return true;
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "Cylinder_Extend", _props.cylinder_name, ex.Message, ex.ToString());
                CommonAlarmHandler.HandleError(this._errorCodes.ExtendFailEcode, this._props.sense_Extend_input_address[0] + " -- " + this._props.valve_Extend_output_address[0] + "-" + this._props.cylinder_name);
                return false;

            }
        }

        /// <summary>
        /// Retracts the cylinder.
        /// </summary>
        /// <returns>True if the cylinder retracted successfully, otherwise false.</returns>
        public bool Cylinder_Retract()
        {
            try
            {
                if (IsRetracted)
                {
                    return true; // Already in Retracted state
                }

                if (!_props.safe_to_retract)
                {
                    Logger.WriteLog(Logger.LogType.Error, "Cylinder_Retract", _props.cylinder_name, "Safe to retract is failure.", "");
                    CommonAlarmHandler.HandleError(this._errorCodes.unSafeRetractEcode, this._props.cylinder_name);

                    return false;
                }
                if (_props.valve_type == 1) // Single-valve: only extend is used
                {
                    bool successRetract = WriteAll(false, _props.valve_Extend); // close extend valve
                    //bool successRetract = WriteOPS(true, valve_Retract); // Close retract valve

                    //if (!successRetract)
                    //  Logger.WriteLog(Logger.LogType.Error, "Cylinder_Retract",cylinder_name, "Failed to close retract valve.", cylinder_name);

                    if (!successRetract)
                    {
                        Logger.WriteLog(Logger.LogType.Error, "Cylinder_Retract", _props.cylinder_name, "Failed to close extend valve.", "");
                        CommonAlarmHandler.HandleError(this._errorCodes.RetractFailEcode, this._props.sense_Retract_input_address[0] + " -- " + this._props.valve_Retract_output_address[0] + "-" + this._props.cylinder_name);

                        return false;
                    }
                }
                else if (_props.valve_type == 2)  // Dual-valve: control both extend and retract
                {
                    bool successExtend = WriteAll(false, _props.valve_Extend); // Open extend valve
                    bool successRetract = WriteAll(true, _props.valve_Retract); // Close retract valve

                    if (!successRetract)
                    {
                        Logger.WriteLog(Logger.LogType.Error, "Cylinder_Retract", _props.cylinder_name, "Failed to close retract valve.", "");
                        CommonAlarmHandler.HandleError(this._errorCodes.RetractFailEcode, this._props.sense_Retract_input_address[0] + " -- " + this._props.valve_Retract_output_address[0] + "-" + this._props.cylinder_name);
                        return false;
                    }

                    if (!successExtend)
                    {
                        Logger.WriteLog(Logger.LogType.Error, "Cylinder_Retract", _props.cylinder_name, "Failed to open extend valve.", "");
                        CommonAlarmHandler.HandleError(this._errorCodes.RetractFailEcode, this._props.sense_Retract_input_address[0] + " -- " + this._props.valve_Retract_output_address[0] + "-" + this._props.cylinder_name);
                        return false;
                    }
                }

                // Allow valve action to take effect
                //Thread.Sleep(_props.valve_action_time);

                // If no sensors configured, just wait valve_action_time and return true
                if ((_props.sense_Extend == null || _props.sense_Extend.Count == 0) && (_props.sense_Retract == null || _props.sense_Retract.Count == 0))
                {
                    return true;
                }

                // Otherwise, do sensor-based validation
                //if (IsExtended && !IsRetracted)
                //{
                //    Logger.WriteLog(Logger.LogType.Error, "Cylinder_Retract", _props.cylinder_name, "Failed to close retract valve.", "");
                //CommonAlarmHandler.HandleError(this._errorCodes.RetractFailEcode, this._props.cylinder_name);
                //    return false;
                //}

                retract_timeout.Restart();
                retract_stableCount = 0;

                while (retract_timeout.Elapsed.TotalSeconds < _props.timeout_sec)
                {
                    Thread.Sleep(10);

                    // Refresh sensor input states
                    if (!IsExtended && IsRetracted)
                    {
                        retract_stableCount++;
                        if (retract_stableCount > _props.stableCount_time)
                            return true;
                    }
                    else
                    {
                        retract_stableCount = 0;
                    }
                    if (IsBothSensed)
                    {
                        Logger.WriteLog(Logger.LogType.Error, "Cylinder_Retract", _props.cylinder_name, "Both extend and retract sensors sensed", "");
                        CommonAlarmHandler.HandleError(this._errorCodes.BothSensorEcode, this._props.sense_Extend_input_address[0] + "," + this._props.sense_Retract_input_address[0] + "-" + this._props.cylinder_name);
                        return false;
                    }

                }
                retract_timeout.Stop();
                if (IsExtended && !IsRetracted)
                {
                    Logger.WriteLog(Logger.LogType.Error, "Cylinder_Retract", _props.cylinder_name, "Failed to close retract valve.", "");
                    CommonAlarmHandler.HandleError(this._errorCodes.RetractFailEcode, this._props.sense_Retract_input_address[0] + " -- " + this._props.valve_Retract_output_address[0] + "-" + this._props.cylinder_name);
                    return false;
                }
                Logger.WriteLog(Logger.LogType.Error, "Cylinder_Retract", _props.cylinder_name, "Retract cylinder timeout", "");
                CommonAlarmHandler.HandleError(this._errorCodes.RetractTimeoutEcode, this._props.cylinder_name);

                return false;
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "Cylinder_Retract", _props.cylinder_name, ex.Message, ex.ToString());
                CommonAlarmHandler.HandleError(this._errorCodes.RetractFailEcode, this._props.sense_Retract_input_address[0] + " -- " + this._props.valve_Retract_output_address[0] + "-" + this._props.cylinder_name);
                return false;
            }
        }

        /// <summary>
        /// Retracts the cylinder.
        /// </summary>
        /// <returns>True if the cylinder retracted successfully, otherwise false.</returns>
        public bool Cylinder_Retract_without_sense()
        {
            try
            {
                if (IsRetracted)
                {
                    return true; // Already in Retracted state
                }

                if (!_props.safe_to_retract)
                {
                    Logger.WriteLog(Logger.LogType.Error, "Cylinder_Retract", _props.cylinder_name, "Safe to retract is failure.", "");
                    CommonAlarmHandler.HandleError(this._errorCodes.unSafeRetractEcode, this._props.cylinder_name);

                    return false;
                }
                if (_props.valve_type == 1) // Single-valve: only extend is used
                {
                    bool successRetract = WriteAll(false, _props.valve_Extend); // close extend valve
                    //bool successRetract = WriteOPS(true, valve_Retract); // Close retract valve

                    //if (!successRetract)
                    //  Logger.WriteLog(Logger.LogType.Error, "Cylinder_Retract",cylinder_name, "Failed to close retract valve.", cylinder_name);

                    if (!successRetract)
                    {
                        Logger.WriteLog(Logger.LogType.Error, "Cylinder_Retract", _props.cylinder_name, "Failed to close extend valve.", "");
                        CommonAlarmHandler.HandleError(this._errorCodes.RetractFailEcode, this._props.sense_Retract_input_address[0] + " -- " + this._props.valve_Retract_output_address[0] + "-" + this._props.cylinder_name);

                        return false;
                    }
                }
                else if (_props.valve_type == 2)  // Dual-valve: control both extend and retract
                {
                    bool successExtend = WriteAll(false, _props.valve_Extend); // Open extend valve
                    bool successRetract = WriteAll(true, _props.valve_Retract); // Close retract valve

                    if (!successRetract)
                    {
                        Logger.WriteLog(Logger.LogType.Error, "Cylinder_Retract", _props.cylinder_name, "Failed to close retract valve.", "");
                        CommonAlarmHandler.HandleError(this._errorCodes.RetractFailEcode, this._props.sense_Retract_input_address[0] + " -- " + this._props.valve_Retract_output_address[0] + "-" + this._props.cylinder_name);
                        return false;
                    }

                    if (!successExtend)
                    {
                        Logger.WriteLog(Logger.LogType.Error, "Cylinder_Retract", _props.cylinder_name, "Failed to open extend valve.", "");
                        CommonAlarmHandler.HandleError(this._errorCodes.RetractFailEcode, this._props.sense_Retract_input_address[0] + " -- " + this._props.valve_Retract_output_address[0] + "-" + this._props.cylinder_name);
                        return false;
                    }
                }

                return true;

            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "Cylinder_Retract", _props.cylinder_name, ex.Message, ex.ToString());
                CommonAlarmHandler.HandleError(this._errorCodes.RetractFailEcode, this._props.sense_Retract_input_address[0] + " -- " + this._props.valve_Retract_output_address[0] + "-" + this._props.cylinder_name);
                return false;
            }
        }
        /// <summary>
        /// Stops the cylinder by closing both valves (only valid for 5/3 valve).
        /// </summary>
        /// <returns>True if successful, otherwise false.</returns>
        public bool Cylinder_Stop()
        {
            if (_props.valve_type == 3)
            {
                bool successExtend = WriteAll(false, _props.valve_Extend);
                bool successRetract = WriteAll(false, _props.valve_Retract);

                if (!successExtend || !successRetract)
                {
                    Logger.WriteLog(Logger.LogType.Error, "Cylinder_Stop", _props.cylinder_name, "Failed to stop both valves.", "");
                    return false;
                }
                return true;
            }
            else
            {
                Logger.WriteLog(Logger.LogType.Error, "Cylinder_Stop", _props.cylinder_name, "Stop operation only valid for 5/3 valve.", "");
                return false;
            }
        }


        /// <summary>
        /// Gets whether the cylinder is currently extended.
        /// </summary>
        public bool IsExtended
        {
            get
            {
                try
                {
                    bool[] inputStates = PerformRead();

                    return IsAllExtendActive(inputStates) && !IsAllRetractActive(inputStates);
                }
                catch (Exception ex)
                {
                    Logger.WriteLog(Logger.LogType.Error, "IsExtended", _props.cylinder_name, ex.Message, ex.ToString());
                    return false;
                }

            }
        }

        /// <summary>
        /// Gets whether the cylinder is currently retracted.
        /// </summary>
        public bool IsRetracted
        {
            get
            {
                try
                {
                    bool[] inputStates = PerformRead();

                    return IsAllRetractActive(inputStates) && !IsAllExtendActive(inputStates);
                }
                catch (Exception ex)
                {
                    Logger.WriteLog(Logger.LogType.Error, "IsRetracted", _props.cylinder_name, ex.Message, ex.ToString());
                    return false;
                }
            }
        }

        /// <summary>
        /// Gets whether the cylinder is currently retracted.
        /// </summary>
        public bool IsBothSensed
        {
            get
            {
                try
                {
                    bool[] inputStates = PerformRead();

                    return IsAllRetractActive(inputStates) && IsAllExtendActive(inputStates);
                }
                catch (Exception ex)
                {
                    Logger.WriteLog(Logger.LogType.Error, "IsRetracted", _props.cylinder_name, ex.Message, ex.ToString());
                    return false;
                }
            }
        }

        /// <summary>
        /// Asynchronously extends the cylinder (UI-friendly).
        /// </summary>
        /// <returns>Task returning true if successful, otherwise false.</returns>
        public async Task<bool> Cylinder_Extend_Manual_Mode()
        {
            try
            {
                var STS = Cylinder_Extend(2);
                return await Task.Run(() => Cylinder_Extend(2));
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "Cylinder_Extend_Manual_Mode", _props.cylinder_name, ex.Message, "");
                return false;
            }
        }

        /// <summary>
        /// Asynchronously retracts the cylinder (UI-friendly).
        /// </summary>
        /// <returns>Task returning true if successful, otherwise false.</returns>
        public async Task<bool> Cylinder_Retract_Manual_Mode()
        {
            try
            {
                return await Task.Run(() => Cylinder_Retract());
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "Cylinder_Retract_Manual_Mode", _props.cylinder_name, ex.Message, "");
                return false;
            }
        }

        /// <summary>
        /// Asynchronously extends the cylinder (UI-friendly).
        /// </summary>
        /// <returns>Task returning true if successful, otherwise false.</returns>
        public async Task<bool> Cylinder_Extend_without_sense_Manual_Mode()
        {
            try
            {
                return await Task.Run(() => Cylinder_Extend_without_sense(2));
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "Cylinder_Extend_Manual_Mode", _props.cylinder_name, ex.Message, "");
                return false;
            }
        }

        /// <summary>
        /// Asynchronously retracts the cylinder (UI-friendly).
        /// </summary>
        /// <returns>Task returning true if successful, otherwise false.</returns>
        public async Task<bool> Cylinder_Retract_without_sense_Manual_Mode()
        {
            try
            {
                return await Task.Run(() => Cylinder_Retract_without_sense());
            }
            catch (Exception ex)
            {
                Logger.WriteLog(Logger.LogType.Error, "Cylinder_Retract_Manual_Mode", _props.cylinder_name, ex.Message, "");
                return false;
            }
        }

        #endregion


        #region HELPER FUNCTIONS

        private bool PerformWrite(bool val, int opNum)
        {
            if (_writeCallback == null) throw new InvalidOperationException("Write callback not registered");
            return _writeCallback(val, opNum);
        }

        private bool[] PerformRead()
        {
            if (_readCallback == null) throw new InvalidOperationException("Read callback not registered");
            return _readCallback();
        }
        private bool IsAnyExtendActive(bool[] inputStates)
        {
            foreach (var idx in _props.sense_Extend)
            {
                if (idx >= 0 && idx < inputStates.Length && inputStates[idx])
                    return true;
            }
            return false;
        }

        private bool IsAnyRetractActive(bool[] inputStates)
        {
            foreach (var idx in _props.sense_Retract)
            {
                if (idx >= 0 && idx < inputStates.Length && inputStates[idx])
                    return true;
            }
            return false;
        }

        private bool IsAllExtendActive(bool[] inputStates)
        {
            foreach (var idx in _props.sense_Extend)
            {
                if (idx < 0 || idx >= inputStates.Length || !inputStates[idx])
                    return false;
            }
            return true;
        }
        private bool IsAllRetractActive(bool[] inputStates)
        {
            foreach (var idx in _props.sense_Retract)
            {
                if (idx < 0 || idx >= inputStates.Length || !inputStates[idx])
                    return false;
            }
            return true;
        }

        private bool WriteAll(bool value, List<int> outputs)
        {
            bool result = true;
            foreach (var op in outputs)
            {
                if (!PerformWrite(value, op))
                {
                    result = false;
                    Logger.WriteLog(Logger.LogType.Error, "WriteAll", _props.cylinder_name, $"Failed to write {value} on output {op}", "");
                }
            }
            return result;
        }


        private bool CheckInterlocks(int entryMode = 1)
        {

            _props.InterlockFailedList.Clear(); // clear previous Interlocks 
            foreach (Cylinder cyl1 in _props.Interlocks)
            {
                if (!cyl1.IsRetracted)
                {
                    _props.InterlockFailedList.Add(cyl1._props.cylinder_name); // Assuming CylinderName is the display name
                }
            }

            if (_props.InterlockFailedList.Count > 0)
            {
                string message = "Following cylinders are not retracted:\n" + string.Join("\n", _props.InterlockFailedList);
                if (entryMode == 1)
                {
                    CommonAlarmHandler.HandleError(this._errorCodes.InterlockFailEcode, this._props.cylinder_name);
                }
                else
                {
                    MessageBox.Show(message, "Cylinder Interlock Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                return false;
            }

            return true;
        }
        #endregion



    }

}

