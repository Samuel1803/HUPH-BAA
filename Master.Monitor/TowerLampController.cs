using Master.Configuration;
using Master.SharedUtilities;
using System;
using System.Threading.Tasks;

namespace Master.Monitor
{
    public class TowerLampController
    {
        // --- Properties -------------------------------------------------------
        public int FlickerTime { get; set; }
        public bool BuzzerBypass { get; set; }


        public bool istowerLampExecuting = false;
        public static TowerLampController towerLampController { get; set; }


        public static TowerLampController GetTowerLampController(int flickerTime, bool buzzerBypass)
        {
            if (towerLampController != null)
            {
                towerLampController.FlickerTime = flickerTime;
                towerLampController.BuzzerBypass = buzzerBypass;
                return towerLampController;
            }
            towerLampController = new TowerLampController(flickerTime, buzzerBypass);
            return towerLampController;
        }


        // --- Constructor ------------------------------------------------------
        public TowerLampController(int flickerTime, bool buzzerBypass = false)
        {
            FlickerTime = flickerTime;
            BuzzerBypass = buzzerBypass;
        }


        // --- Public API -------------------------------------------------------
        public void SetLamp(TowerLamp lamp, bool lightFlicker = false)
        {
            //try
            //{
            //    // Turn everything off before turning one on
            //    SetOutputs(false, false, false, false);
            //    switch (lamp)
            //    {
            //        case TowerLamp.Red:
            //            HandleRedAsync(lightFlicker);
            //            break;


            //        case TowerLamp.Yellow:
            //            HandleYellowAsync(lightFlicker);
            //            break;


            //        case TowerLamp.Green:
            //            HandleGreen();
            //            break;
            //    }
            //}
            //catch (Exception ex)
            //{
            //    // You can log the error here
            //    // Logger.Error(ex);
            //}
        }


        // --- Private Methods ---------------------------------------------------


        private async Task HandleRedAsync(bool lightFlicker)
        {
            if (!lightFlicker)
            {
                ConfigGlobalClass.DIDO.WriteOPS(true, (int)EOutput.Tower_Lmp_Rd);

                if (!BuzzerBypass)
                {
                    ConfigGlobalClass.DIDO.WriteOPS(true, (int)EOutput.Tower_Lmp_Buzz);
                }
            }
            else
            {
                while (lightFlicker && GlobalClass.current_MCStatus == MachineStatus.Alarm)
                {

                    ConfigGlobalClass.DIDO.WriteOPS(true, (int)EOutput.Tower_Lmp_Rd);

                    if (!BuzzerBypass)
                    {
                        ConfigGlobalClass.DIDO.WriteOPS(true, (int)EOutput.Tower_Lmp_Buzz);
                    }

                    if (lightFlicker)
                    {
                        await Task.Delay(FlickerTime);
                        ConfigGlobalClass.DIDO.WriteOPS(false, (int)EOutput.Tower_Lmp_Rd);
                        await Task.Delay(FlickerTime);
                    }
                }
            }
        }


        private async Task HandleYellowAsync(bool lightFlicker)
        {
            if (!lightFlicker)
            {
                ConfigGlobalClass.DIDO.WriteOPS(true, (int)EOutput.Tower_Lmp_YW);
            }
            else
            {
                while (lightFlicker && GlobalClass.current_MCStatus == MachineStatus.Homing)
                {
                    ConfigGlobalClass.DIDO.WriteOPS(true, (int)EOutput.Tower_Lmp_YW);

                    if (lightFlicker)
                    {
                        await Task.Delay(FlickerTime);
                        ConfigGlobalClass.DIDO.WriteOPS(false, (int)EOutput.Tower_Lmp_YW);
                        await Task.Delay(FlickerTime);
                    }
                }
            }
        }


        private void HandleGreen()
        {
            ConfigGlobalClass.DIDO.WriteOPS(true, (int)EOutput.Tower_Lmp_Grn);
        }


        // Utility: Sets all tower lamp outputs at once
        private void SetOutputs(bool red, bool yellow, bool green, bool buzzer)
        {
            ConfigGlobalClass.DIDO.WriteOPS(red, (int)EOutput.Tower_Lmp_Rd);
            ConfigGlobalClass.DIDO.WriteOPS(yellow, (int)EOutput.Tower_Lmp_YW);
            ConfigGlobalClass.DIDO.WriteOPS(green, (int)EOutput.Tower_Lmp_Grn);
            ConfigGlobalClass.DIDO.WriteOPS(buzzer, (int)EOutput.Tower_Lmp_Buzz);

        }
    }


}