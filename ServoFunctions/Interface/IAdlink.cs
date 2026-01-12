using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServoFunctions.Interface
{
    public  interface IAdlink
    {
        ///<summary>
        ///Below are the Adlink Interface methods
        /// </summary>
        ///
        Int32 Is_CARD_INITIAL();
        Int32 Is_FieldBus_Start();
        void Scan_Field_Bus();
        void Start_Field_Bus();
        void Stop_Field_Bus();
        bool Get_Version();
        Int32 check_motion_done(ref Int32 Stop_Code);
        void velocity_move();
        void jog_move_continuous_mode();
        void p2p_Check();
        void deceleration_stop__Check();
        void emg_stop__Check();
        void interpolation_2D_line__Check(Int32[] Axis_ID_Array);
        void interpolation_2D_arc__Check(Int32[] Axis_ID_Array);
        void interpolation_3D_helical__Check(Int32[] Axis_ID_Array);
        void contour_2D__Check(Int32[] Axis_ID_Array);
        void contour_2D_compensation__Check(Int32[] Axis_ID_Array);
        void point_table_2D__Check(Int32 Board_ID, Int32[] Axis_ID_Array);
        void gear__Check(Int32[] Axis_ID_Array);
        Int32 interrupt__Check(Int32 Board_ID, Int32 Axis_num);
        void DIO_check(Int32 Board_ID);
        void AIO_check(Int32 Board_ID);
        void Axis_Monitor();
        void Axis_Monitor_Load();
        Int32 Is_axis_err();
        void Motion_Done_Check();        
        void Velocity_Move_Check();
        void Jog_ON();
        void Jog_OFF();
        void P2P_Move();
        void Stop_Move_Check();
        void EMG_Stop_Check();
        void _2D_Line_Check();
        void _2D_Arc_Check();
        void _3D_Arc_Check();
        void _3D_Helical_Check();
        void _2D_Contour_Check();
        void Point_Table_Check();
        void Gear_Gantry_Check();
        void SDO_Operation();
        void PDO_Operation();
    }
}
