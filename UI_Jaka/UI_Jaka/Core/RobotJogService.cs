using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using jakaApi;
using jkType;
using UI_Jaka.Core.Enums;

namespace UI_Jaka.Core
{
    public static class RobotJogService
    {
        // ==========================
        // JOG JOINT (+ / -)
        // ==========================
        public static int JogJoint(
            int jointIndex,        // 1 → 6
            JogDirection direction // + / -
        )
        {
            var session = RobotSession.Instance;

            // ==========================
            // SAFETY CHECK
            // ==========================
            if (!session.Connected)
                return -100; // not connected

            if (!session.PowerOn)
                return -101; // power off

            if (!session.Enabled)
                return -102; // servo disabled

            // ==========================
            // CALC STEP
            // ==========================
            double stepRad =
                session.JogStepRad *
                (direction == JogDirection.Positive ? 1 : -1);

            // ==========================
            // SDK CALL
            // ==========================
            int ret = jakaAPI.jog(
                ref session.Rshd,
                jointIndex,
                JKTYPE.MoveMode.ABS,
                JKTYPE.CoordType.COORD_JOINT,
                session.JointSpeed,
                stepRad
            );

            return ret;
        }
    }
}
