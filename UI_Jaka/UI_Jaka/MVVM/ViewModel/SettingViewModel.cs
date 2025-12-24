
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.JavaScript;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using System.Windows.Threading;
using jakaApi;
using jkType;
using UI_Jaka.Core;
using UI_Jaka.Core.Helpers;
using UI_Jaka.MVVM.View;
using UI_Jaka.Teach;

namespace UI_Jaka.MVVM.ViewModel
{
    public class SettingViewModel : ObservableObject
    {
        public RobotSession Session => RobotSession.Instance;
        private DispatcherTimer _timer;

        // ====== JOINT PROPERTIES =====
        public double J1 { get; set; }
        public double J2 { get; set; }
        public double J3 { get; set; }
        public double J4 { get; set; }
        public double J5 { get; set; }
        public double J6 { get; set; }
        //public RelayCommand JogJointPlusCommand { get; }
        //public RelayCommand JogJointMinusCommand { get; }
        //public RelayCommand JogStopCommand { get; }


        public string J1Disp => $"J1: {J1:F2}";
        public string J2Disp => $"J2: {J2:F2}";
        public string J3Disp => $"J3: {J3:F2}";
        public string J4Disp => $"J4: {J4:F2}";
        public string J5Disp => $"J5: {J5:F2}";
        public string J6Disp => $"J6: {J6:F2}";

        // ====== CARTESIAN PROPERTIES =====
        public double X { get; set; }
        public double Y { get; set; }
        public double Z { get; set; }
        public double Rx { get; set; }
        public double Ry { get; set; }
        public double Rz { get; set; }

        public string XDisp => $"X: {X:F2}";
        public string YDisp => $"Y: {Y:F2}";
        public string ZDisp => $"Z: {Z:F2}";
        public string RxDisp => $"Rx: {Rx:F2}";
        public string RyDisp => $"Ry: {Ry:F2}";
        public string RzDisp => $"Rz: {Rz:F2}";

        public RelayCommand OpenMovePopupCommand { get; }

        public RelayCommand JogJointPosCommand { get; }
        //public RelayCommand JogJointCommand { get; }


        /// <summary>
        /// /
        /// 
        public RelayCommand JogPlusCommand { get; }
        public RelayCommand JogMinusCommand { get; }

        /// </summary>
        /// <param name="rshd"></param>

        //TeachPoint teachPoint;
        public RelayCommand SaveTeachCommand { get; }
        public RelayCommand LoadTeachCommand { get; }
        public RelayCommand ExportJkscriptCommand { get; }
        public ObservableCollection<TeachPoint> TeachPoints { get; }
             = new ObservableCollection<TeachPoint>();
        public RelayCommand RunTeachCommand { get; }
        public RelayCommand TeachPointCommand { get; }
        private TeachPoint _selectedTeachPoint;
        public TeachPoint SelectedTeachPoint
        {
            get => _selectedTeachPoint;
            set { _selectedTeachPoint = value; OnPropertyChanged(); }
        }
        public RelayCommand DeleteTeachCommand { get; }
        public RelayCommand InsertTeachCommand { get; }

        public ObservableCollection<string> ProgramList { get; }
    = new ObservableCollection<string>();

        private string _selectedProgram;
        public string SelectedProgram
        {
            get => _selectedProgram;
            set
            {
                _selectedProgram = value;
                OnPropertyChanged();
            }
        }
        public RelayCommand RefreshProgramsCommand { get; }
        public RelayCommand LoadSelectedProgramCommand { get; }
        public RelayCommand DeleteProgramCommand { get; }

        public string ProgramName { get; set; } = "Program1";




        public SettingViewModel(int rshd)
        {
            RobotSession.Instance.Rshd = rshd;



            OpenMovePopupCommand = new RelayCommand(o => OpenMovePopup());
            //JogJointPlusCommand = new RelayCommand(p => JogJoint(Convert.ToInt32(p), +1));
            //JogJointMinusCommand = new RelayCommand(p => JogJoint(Convert.ToInt32(p), -1));
            //JogStopCommand = new RelayCommand(p => JogStop(Convert.ToInt32(p)));

            JogJointPosCommand = new RelayCommand(JogJointPos, CanJog);

            JogPlusCommand = new RelayCommand(o => JogJoint(o, +1));
            JogMinusCommand = new RelayCommand(o => JogJoint(o, -1));
            //TeachPoint
            SaveTeachCommand = new RelayCommand(_ => SaveTeach());
            LoadTeachCommand = new RelayCommand(_ => LoadTeach());
            ExportJkscriptCommand = new RelayCommand(_ => ExportJkscript());
            RunTeachCommand = new RelayCommand(_ => RunTeach());
            TeachPointCommand = new RelayCommand(_ => TeachPoint());

            DeleteTeachCommand = new RelayCommand(_ =>
            {
                if (SelectedTeachPoint != null)
                    TeachPoints.Remove(SelectedTeachPoint);
            });
            InsertTeachCommand = new RelayCommand(_ =>
            {
                if (SelectedTeachPoint == null) return;

                int idx = TeachPoints.IndexOf(SelectedTeachPoint);

                TeachPoints.Insert(idx, new TeachPoint
                {
                    Name = $"P{idx + 1}"
                });
            });
            RefreshProgramsCommand = new RelayCommand(_ => RefreshPrograms());
            LoadSelectedProgramCommand = new RelayCommand(_ => LoadSelectedProgram());
            DeleteProgramCommand = new RelayCommand(_ => DeleteSelectedProgram());

            RefreshPrograms();


            StartUpdate();
        }


        private void StartUpdate()
        {
            _timer = new DispatcherTimer();
            _timer.Interval = TimeSpan.FromMilliseconds(200);
            _timer.Tick += (s, e) => ReadRobotState();
            _timer.Start();
        }
        private double ToDegree(double rad)
        {
            return rad * 180.0 / Math.PI;
        }
        private void ReadRobotState()
        {
            // SDK đọc joint
            JKTYPE.JointValue j = new JKTYPE.JointValue();
            jakaAPI.get_joint_position(ref RobotSession.Instance.Rshd, ref j);
            J1 = ToDegree(j.jVal[0]);
            J2 = ToDegree(j.jVal[1]);
            J3 = ToDegree(j.jVal[2]);
            J4 = ToDegree(j.jVal[3]);
            J5 = ToDegree(j.jVal[4]);
            J6 = ToDegree(j.jVal[5]);

            OnPropertyChanged(nameof(J1Disp));
            OnPropertyChanged(nameof(J2Disp));
            OnPropertyChanged(nameof(J3Disp));
            OnPropertyChanged(nameof(J4Disp));
            OnPropertyChanged(nameof(J5Disp));
            OnPropertyChanged(nameof(J6Disp));

            // SDK đọc cartesian
            JKTYPE.CartesianPose pose = new JKTYPE.CartesianPose();
            jakaAPI.get_tcp_position(ref RobotSession.Instance.Rshd, ref pose);

            X = pose.tran.x;
            Y = pose.tran.y;
            Z = pose.tran.z;
            Rx = ToDegree(pose.rpy.rx);
            Ry = ToDegree(pose.rpy.ry);
            Rz = ToDegree(pose.rpy.rz);

            OnPropertyChanged(nameof(XDisp));
            OnPropertyChanged(nameof(YDisp));
            OnPropertyChanged(nameof(ZDisp));
            OnPropertyChanged(nameof(RxDisp));
            OnPropertyChanged(nameof(RyDisp));
            OnPropertyChanged(nameof(RzDisp));
        }

        //// ====== JOY JOINT PROPERTIES =====
        //private void JogJoint(int jointIndex, int dir)
        //{
        //    if (!Session.Enabled) return;

        //    double stepRad = ToDegree(Session.JogStep) * dir;

        //    jakaAPI.jog(
        //        ref Session.Rshd,
        //        jointIndex,                      // J1 = 0
        //        JKTYPE.MoveMode.ABS,
        //        JKTYPE.CoordType.COORD_JOINT,
        //        Session.JogSpeed,
        //        stepRad
        //    );
        //    if (jointIndex == null) return;
        //    if (!int.TryParse(jointIndex.ToString(), out int joint)) return;
        //}
        //private void JogStop(int jointIndex)
        //{
        //    jakaAPI.jog_stop(ref Session.Rshd, jointIndex);
        //}
        //private void JogJoint(object param)
        //{
        //    if (param == null) return;

        //    int joint = Convert.ToInt32(param); // không cast trực tiếp
        //    int direction = joint > 0 ? +1 : -1;
        //    int j = Math.Abs(joint);

        //    double vel = direction * Session.SpeedPercent;

        //    jakaAPI.jog(
        //        ref RobotSession.Instance.Rshd,
        //        j,
        //        JKTYPE.MoveMode.ABS,
        //        JKTYPE.CoordType.COORD_JOINT,
        //        vel,
        //        0
        //    );
        //}
        //private void JogStop()
        //{
        //    jakaAPI.jog_stop(ref RobotSession.Instance.Rshd, -1);
        //}

        // =========================
        // JOG START
        // =========================
        private bool CanJog(object obj) => true;
        //{
        //    var s = RobotSession.Instance;
        //    return s.Connected && s.PowerOn && s.Enabled;
        //}

        private void JogJointPos(object parameter)
        {
            try
            {
                // parameter format: "J1+" , "J3-" ...
                string cmd = parameter.ToString();

                int jointUi = int.Parse(new string(cmd.Where(char.IsDigit).ToArray()));
                int jointIndex = jointUi - 1;

                bool positive = cmd.Contains("+");

                double stepRad = UnitConvertHelper.DegToRad(RobotSession.Instance.JogPosDeg);
                double posCmd = positive ? stepRad : -stepRad;

                int ret = jakaAPI.jog(
                    ref RobotSession.Instance.Rshd,
                    jointIndex,
                    JKTYPE.MoveMode.ABS,
                    JKTYPE.CoordType.COORD_JOINT,
                    RobotSession.Instance.JogSpeed,
                    posCmd
                );

                if (ret != 0)
                {
                    MessageBox.Show($"Jog J{jointIndex} failed, code={ret}");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Jog error: {ex.Message}");
            }
        }


        private void JogJoint(object obj, int dir)
        {
            if (obj == null) return;

            int jointIndex = int.Parse(obj.ToString()); // 1..6

            double stepRad = RobotSession.Instance.JogStepRad * dir;
            double speed = RobotSession.Instance.JointSpeed;

            int ret = jakaAPI.jog(
                ref RobotSession.Instance.Rshd,
                jointIndex,
                JKTYPE.MoveMode.INCR,
                JKTYPE.CoordType.COORD_JOINT,
                speed,
                stepRad
            );

            if (ret != 0)
            {
                MessageBox.Show($"Jog J{jointIndex} failed: {ret}");
            }
        }

        //TeachPoint
        private void SaveTeach()
        {
            var p = new TeachPoint
            {
                Name = $"P{TeachPoints.Count + 1}",

                Joint = new[]
        {
            UnitConvertHelper.DegToRad(J1),
            UnitConvertHelper.DegToRad(J2),
            UnitConvertHelper.DegToRad(J3),
            UnitConvertHelper.DegToRad(J4),
            UnitConvertHelper.DegToRad(J5),
            UnitConvertHelper.DegToRad(J6),
        },

                X = X,
                Y = Y,
                Z = Z,
                Rx = Rx,
                Ry = Ry,
                Rz = Rz,

                Speed = RobotSession.Instance.JointSpeed,
                Wait = 0
            };

            TeachPoints.Add(p);
            //TeachFileService.Save("teach_program", TeachPoints);
            //MessageBox.Show($"TeachPoints count = {TeachPoints.Count}");
            if (string.IsNullOrWhiteSpace(ProgramName))
            {
                MessageBox.Show("Program name empty");
                return;
            }

            TeachFileService.Save(ProgramName, TeachPoints);
            RefreshPrograms();

            MessageBox.Show("Saved program");

        }

        private void LoadTeach()
        {
            var list = TeachFileService.Load("teach_program");

            TeachPoints.Clear();
            foreach (var p in list)
                TeachPoints.Add(p);

            MessageBox.Show("Loaded Teach JSON");
        }
        private void ExportJkscript()
        {
            string dir = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "Programs");

            Directory.CreateDirectory(dir);

            string path = Path.Combine(dir, "teach.jkscript");

            string script = JakaScriptBuilder.Build(TeachPoints);

            File.WriteAllText(path, script);

            MessageBox.Show("Exported teach.jkscript");
        }
        private void RunJkscript()
        {
            jakaAPI.program_load(
                ref RobotSession.Instance.Rshd,
                "teach.jkscript");

            jakaAPI.program_run(ref RobotSession.Instance.Rshd);
        }
        //private async void RunTeach()
        //{
        //    if (TeachPoints.Count == 0)
        //    {
        //        MessageBox.Show("No teach points");
        //        return;
        //    }

        //    foreach (var p in TeachPoints)
        //    {
        //        // 🔹 TẠO JointValue ĐÚNG KIỂU SDK
        //        JKTYPE.JointValue joints = new JKTYPE.JointValue
        //        {
        //            jVal = new double[6]
        //        };

        //        for (int i = 0; i < 6; i++)
        //            joints.jVal[i] = p.Joint[i]; // RAD

        //        int ret = jakaAPI.joint_move(
        //            ref RobotSession.Instance.Rshd,
        //            ref joints,
        //            JKTYPE.MoveMode.ABS,
        //            true, // blocking
        //            RobotSession.Instance.JointSpeed
        //        );

        //        if (ret != 0)
        //        {
        //            MessageBox.Show($"Move failed at {p.Name}, code={ret}");
        //            return;
        //        }

        //        await Task.Delay(50); // cho UI thở
        //    }

        //    MessageBox.Show("RunTeach finished");
        //}
        private async void RunTeach()
        {
            if (TeachPoints.Count == 0)
            {
                MessageBox.Show("No teach points");
                return;
            }

            foreach (var p in TeachPoints)
            {
                JKTYPE.JointValue joints = new JKTYPE.JointValue
                {
                    jVal = p.Joint
                };

                int ret = jakaAPI.joint_move(
                    ref RobotSession.Instance.Rshd,
                    ref joints,
                    JKTYPE.MoveMode.ABS,
                    true,
                    p.Speed
                );

                if (ret != 0)
                {
                    MessageBox.Show($"Move failed at {p.Name}, code={ret}");
                    return;
                }

                if (p.Wait > 0)
                    await Task.Delay(p.Wait);
            }

            MessageBox.Show("Teach program finished");
        }

        private void TeachPoint()
        {
            // đọc joint hiện tại từ robot
            JKTYPE.JointValue j = new JKTYPE.JointValue
            {
                jVal = new double[6]
            };

            int ret = jakaAPI.get_joint_position(
                ref RobotSession.Instance.Rshd,
                ref j
            );

            if (ret != 0)
            {
                MessageBox.Show($"Get joint failed: {ret}");
                return;
            }

            TeachPoints.Add(new TeachPoint
            {
                Name = $"P{TeachPoints.Count + 1}",
                Joint = j.jVal.ToArray(), // RAD
                IsJoint = true,
                Speed = RobotSession.Instance.JointSpeed
            });

            MessageBox.Show($"Teach point P{TeachPoints.Count} saved");
        }
        private void RefreshPrograms()
        {
            ProgramList.Clear();

            foreach (var name in TeachFileService.ListPrograms())
                ProgramList.Add(name);
        }

        private void LoadSelectedProgram()
        {
            if (string.IsNullOrEmpty(SelectedProgram))
            {
                MessageBox.Show("Select a program first");
                return;
            }

            TeachPoints.Clear();
            var list = TeachFileService.Load(SelectedProgram);
            foreach (var p in list)
                TeachPoints.Add(p);

            MessageBox.Show($"Loaded program: {SelectedProgram}");
        }

        private void DeleteSelectedProgram()
        {
            if (string.IsNullOrEmpty(SelectedProgram))
                return;

            if (MessageBox.Show($"Delete {SelectedProgram}?",
                "Confirm", MessageBoxButton.YesNo) != MessageBoxResult.Yes)
                return;

            TeachFileService.Delete(SelectedProgram);
            RefreshPrograms();
        }





        private void OpenMovePopup()
        {
            var win = new MoveWindow();
            
            win.DataContext = new MoveViewModel(
                RobotSession.Instance.Rshd,
                win,
                J1, J2, J3, J4, J5, J6,
                X, Y, Z, Rx, Ry, Rz
            );

            win.ShowDialog();
        }
    }
}