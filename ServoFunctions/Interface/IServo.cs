using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Advantech.Motion;

namespace MotionAxis.Interface
{
    public interface IServo
    {

        bool ServoOn(bool safety);
        bool ServoOFF();
        bool ResetPosition();
        //bool Homing(HomeDir dir, HomeMode homingtype);
        bool OpenBoard();
        bool CloseBoard();
    }
}
