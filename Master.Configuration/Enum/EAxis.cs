using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Master.Configuration
{
    /// <summary>
    /// Enum Variable for Axis parameters
    /// </summary>
    public enum EAxis
    {
        Start = -1,
        Spare_X1,
        Spare_X2,
        Spare_X3,
        Spare_X4,
        XTH_P_P_Xaxis_Servo,
        XTH_Inspection_Xaxis_Servo,
        XTH_Inspection_Yaxis_Servo,
        Pressing_Z1axis_Servo,
        Pressing_Z2axis_Servo,
        PeelOff_Servo,
        Shuttling_Servo,
        Lifter_Stepper1,
        Lifter_Stepper2,
        BypConv1_Strm1,
        BypConv1_Strm2,
        BypConv2_Strm1,
        BypConv2_Strm2,
        Shuttling_Stepper,
        Spare_X18,
        Conv2_Strm1,
        Conv2_Strm2,
        Conv1_Strm3,
        Conv2_Strm3,
        Conv1_Strm1,
        Conv1_Strm2,
        Lifter_Stepper3,
        Lifter_Stepper4,
        TotalAxis
    }
}
