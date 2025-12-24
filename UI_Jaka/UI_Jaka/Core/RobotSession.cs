using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;


//namespace UI_Jaka.Core
//{
//    public static class RobotSession
//    {
//        public static int Rshd;
//        public static bool Connected { get; set; }
//        public static bool PowerOn { get; set; }
//        public static bool Enabled { get; set; }

//        // state đọc từ SDK
//        public static double[] JointPos = new double[6];
//        public static double[] TCP = new double[6];
//    }
//}
using UI_Jaka.Core;

namespace UI_Jaka.Core
{
    public class RobotSession : ObservableObject
    {
        private static RobotSession _instance;
        public static RobotSession Instance => _instance ??= new RobotSession();
        private RobotSession() { }

        // ======================
        // ROBOT HANDLE (SDK)
        // ======================
        public int Rshd;

        // ======================
        // CONNECTION STATE
        // ======================
        private bool _connected;
        public bool Connected
        {
            get => _connected;
            set { _connected = value; OnPropertyChanged(); }
        }

        private bool _powerOn;
        public bool PowerOn
        {
            get => _powerOn;
            set { _powerOn = value; OnPropertyChanged(); }
        }

        private bool _enabled;
        public bool Enabled
        {
            get => _enabled;
            set { _enabled = value; OnPropertyChanged();
            }
        }

        // ======================
        // SPEED FIELD (SDK REF)
        // ======================
        public double JointSpeed;   // rad/s
        public double LinearSpeed;  // mm/s

        // ======================
        // SPEED UI (%)
        // ======================
        private double _speedPercent = 20; // 0–100
        public double SpeedPercent
        {
            get => _speedPercent;
            set
            {
                _speedPercent = value;

                // convert %
                JointSpeed = (_speedPercent / 100.0) * 1.5;   // max 1.5 rad/s
                LinearSpeed = (_speedPercent / 100.0) * 1000; // max 1000 mm/s

                OnPropertyChanged();
                OnPropertyChanged(nameof(JointSpeedUI));
                OnPropertyChanged(nameof(LinearSpeedUI));
            }
        }
        // rad/s cho joint jog
        public double JogSpeed => (SpeedPercent / 100.0) * 1.5; //rad/s

        // step mỗi lần jog (deg hoặc mm)
        private double _jogStepDeg = 1.0;
        public double JogStepDeg
        {
            get => _jogStepDeg;
            set { _jogStepDeg = value; OnPropertyChanged(); }
        }
        public double JogStepRad => JogStepDeg * Math.PI / 180.0;
        // vị trí jog (deg hoặc mm)
        private double _jogPosDeg = 1.0;
        public double JogPosDeg
        {
            get => _jogPosDeg;
            set { _jogPosDeg = value; OnPropertyChanged(); }
        }
        public double JogPosRad => JogPosDeg * Math.PI / 180.0;

        // ======================
        // UI DISPLAY ONLY
        // ======================
        public double JointSpeedUI => JointSpeed;
        public double LinearSpeedUI => LinearSpeed;
        //setting tcp


    }
}


