using IO_Stepper;
using Master.SharedUtilities;
using Program;
using System;
using static Program.Advantech_PCIE;

namespace Master.Configuration
{
    public class StepperWrapper
    {
        public bool AxisEnabled { get; set; }
        public int ForwardCommand { get; set; }
        public int ReverseCommand { get; set; }
        public int AlarmResetCommand { get; set; }
        public int AlarmSignal { get; set; }
        public int CardID { get; set; }
        public int AxisID { get; set; }
        public double Pitch { get; set; }
        public double Pulses { get; set; }
        public double PPR { get; set; }
        public double Acc { get; set; }
        public double DeAcc { get; set; }
        public double Speed { get; set; }
        public string MotorName { get; set; }
        public Object StepperInstance { get; set; }
        public StepperWrapper(string MotorName, bool AxisEnabled, int CardID, int AxisID, double Pitch,
            double Pulses, double PPR, double Acc, double DeAcc, double Speed,
            int ForwardCommand, int ReverseCommand, int AlarmResetCommand, int AlarmSignal)
        {
            this.MotorName = MotorName;
            this.AxisID = AxisID;
            this.Pitch = Pitch;
            this.Pulses = Pulses;
            this.PPR = PPR;
            this.Acc = Acc;
            this.DeAcc = DeAcc;
            this.Speed = Speed;
            this.AxisEnabled = AxisEnabled;
            this.CardID = CardID;

            if (AxisEnabled)
            {
                this.StepperInstance = new Advantech_PCIE(0, this.AxisID, this.MotorName, Pulses, GlobalClass.axisErrorCodes) { Type = MotorType.Stepper };
            }
            else
            {
                var props = new IO_Stepper_Properties
                {
                    MotorName = MotorName,
                    ForwardCommand = ForwardCommand,
                    ReverseCommand = ReverseCommand,
                    AlarmResetCommand = AlarmResetCommand,
                    AlarmSignal = AlarmSignal
                };


                var IO_step = new IO_Stepper.IO_Stepper(props);
                IO_step.RegisterWriteOpsCallback(ConfigGlobalClass.DIDO.WriteOPS); //Write_DO wrapper;
                IO_step.RegisterReadDICallback(ConfigGlobalClass.DIDO.ReadDI); //DI_RefreshValue wrapper

                this.StepperInstance = IO_step;
            }
        }

        public bool StepperON()
        {
            if (this.AxisEnabled)
            {
                Advantech_PCIE axisStepper = (Advantech_PCIE)StepperInstance;
                return axisStepper.ServoOn(true);
            }
            else
            {
                return true;
            }
        }

        public bool MoveForward(double speed = -1, double acc = -1, double deAcc = -1)
        {
            if (this.AxisEnabled)
            {
                Advantech_PCIE axisStepper = (Advantech_PCIE)StepperInstance;
                if (speed == -1)
                {
                    speed = this.Speed;
                }
                if (acc == -1)
                {
                    acc = this.Acc;
                }
                if (deAcc == -1)
                {
                    deAcc = this.DeAcc;
                }
                return axisStepper.Jog(0, speed, acc, deAcc);
            }
            else
            {
                IO_Stepper.IO_Stepper ioStepper = (IO_Stepper.IO_Stepper)StepperInstance;
                return ioStepper.Forward();
            }
        }

        public bool MoveReverse(double speed = -1, double acc = -1, double deAcc = -1)
        {
            if (this.AxisEnabled)
            {
                Advantech_PCIE axisStepper = (Advantech_PCIE)StepperInstance;
                if (speed == -1)
                {
                    speed = this.Speed;
                }
                if (acc == -1)
                {
                    acc = this.Acc;
                }
                if (deAcc == -1)
                {
                    deAcc = this.DeAcc;
                }
                return axisStepper.Jog(1, speed, acc, deAcc);
            }
            else
            {
                IO_Stepper.IO_Stepper ioStepper = (IO_Stepper.IO_Stepper)StepperInstance;
                return ioStepper.Reverse();
            }
        }

        public bool Stop()
        {
            if (this.AxisEnabled)
            {
                Advantech_PCIE axisStepper = (Advantech_PCIE)StepperInstance;
                var isStopped = axisStepper.StopJog();
                isStopped = axisStepper.JogStop();
                return isStopped;
            }
            else
            {
                IO_Stepper.IO_Stepper ioStepper = (IO_Stepper.IO_Stepper)StepperInstance;
                return ioStepper.Stop();
            }
        }

        public bool AlarmReset()
        {
            if (this.AxisEnabled)
            {
                Advantech_PCIE axisStepper = (Advantech_PCIE)StepperInstance;
                axisStepper.ResetAxis();
                return true;
            }
            else
            {
                IO_Stepper.IO_Stepper ioStepper = (IO_Stepper.IO_Stepper)StepperInstance;
                return ioStepper.AlarmReset();
            }
        }


        public bool AlarmHappen
        {
            get
            {
                if (this.AxisEnabled)
                {
                    Advantech_PCIE axisStepper = (Advantech_PCIE)StepperInstance;
                    string error = axisStepper.ToGetStatus();
                    if (error == "STA_AX_ERROR_STOP" || error == "ERROR_STOP")
                    {
                        return true;
                    }
                    return false;
                }
                else
                {
                    IO_Stepper.IO_Stepper ioStepper = (IO_Stepper.IO_Stepper)StepperInstance;
                    return !ioStepper.AlarmHappen;
                }
            }
        }
        public bool PositiveLimitReached
        {
            get
            {
                if (this.AxisEnabled)
                {
                    Advantech_PCIE axisStepper = (Advantech_PCIE)StepperInstance;
                    if (axisStepper.GetSingleMotionIOBit(Advantech_PCIE.MotionIOBit.LMT_P))
                    {
                        return true;
                    }
                    return false;
                }
                else
                {
                    return false;
                }
            }
        }

        public bool NegativeLimitReached
        {
            get
            {
                if (this.AxisEnabled)
                {
                    Advantech_PCIE axisStepper = (Advantech_PCIE)StepperInstance;
                    if (axisStepper.GetSingleMotionIOBit(Advantech_PCIE.MotionIOBit.LMT_N))
                    {
                        return true;
                    }
                    return false;
                }
                else
                {
                    return false;
                }
            }
        }
    }
}
