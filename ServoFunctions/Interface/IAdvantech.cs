using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Program.Advantech_PCIE;

namespace ServoFunctions.Interface
{
    public interface IAdvantech
    {
        Boolean GetDevCfgDllDrvVer();
        bool Enable_check_Device_Connection();
        void check_Device_Connection(object sender);

        bool ReadSelectedDI(ushort DIBit, ref bool Status);
        bool[] DI_RefreshValue(int len, int InputPort);
        bool[] DO_RefreshValue(int len, int OutputPort);
        bool Write_DO(int value, ushort DOChannel);
        bool RefreshAISetup(bool IsInitial);
        double[] RefreshAIvalues();
        bool Avlbldvc();
        bool ServoOn_All_Axis(bool safety);
        bool Set_Zero_Pos();
        bool Set_Act_Pos_TO_card(int axis, double cmdPosition);
        bool ServoOFF_All_Axis();
        bool ResetAxisError_All_Axis(bool safety);
        bool ResetAxisError_All_Axis();
        bool ResetAxis();
        bool SetVel(double vel, double Acc, double DeAcc);
        bool SetVel_jog(double vel, double Acc, double DeAcc);
        string[] GetAxisVelParam();
        bool StartJog();
        bool StopJog();
        bool Jog(ushort jogMove, double velocity, double acceleration, double deacceleration);
        bool JogStop();
        IntPtr Get_AxisHand(int Index);
        int CheckDoneAxis(double _pos, double _overtime = 50000, bool _pauseStop = true);
        bool Move_Abs(double position, double speed, double acceleration, double deacceleration, double _MaxTime, bool isNeedCheckDone = true);
        bool Move_Rel(double position, double speed, double acceleration, double deacceleration, double _MaxTime, bool isNeedCheckDone = true);
        bool Stop();
        bool[] ToGetMotionIOStatus();
        bool GetSingleMotionIOBit(MotionIOBit bit);
        bool PauseAxis();
        bool ResumeAxis();
        IntPtr Add_Axis_For_Interpoll(int Interpolation_index);
        void Rem_Axis_Interpol();
        bool Linear_interpol_speed(string[] gtvelprm, IntPtr Grphand);
        string[] GetGroupVelocityParam(IntPtr Grphand);
        bool interpol_movement(string Abs, double[] Distance, IntPtr GrpHand);
        bool interpol_movement_ARC(string Abs, double[] Distance_center, double[] Distance_End);
        bool interpol_movement_ARC(string Abs, double[] Distance_center, double[] Distance_End, IntPtr GrpHand);
        void GetCurrentPos(out double Actpos, out string Act_status, out double Act_Vel);
        string ToGetStatus();
        void GetActualVelocity(out double Act_Vel);
        string[] ToGetCurrentPos_Nozzle();
        void Write_Cur_pos_To_Amax3285IO(int Refaxis1, int Refaxis2, int Setaxis1, int Setaxis2);
        double[] ToGetCurrentPos_Gantry(int Axis1, int Axis2);
        string[] ToGetCurrentPos_sts_gantry(int Axis1, int Axis2);
        string ToGetCurrentPos_sts_Nozzle();
        bool EnableEventCheck();
        void CheckConnectionEvent(out int Axis_Error, out int IO_Error);
        void Kill_All_Motions();
        void GetHome_methods();
        bool Set_Home_Vel(double vel, double Acc, double DeAcc);
        bool[] Get_Axes_Home_status();
        bool Compare_Auto(double Start, double End, double Interval, int Cmp_Axis, int PPR, double pitch);
        bool[] GetMotionIOStatus(uint IOStatus);
        void Set_cmpare(int pulse_mode, int pulselogic, uint Cmpmethod, int Cmp_Axis);
        void comp_disable();
        void Onfly_load();
    }
}
