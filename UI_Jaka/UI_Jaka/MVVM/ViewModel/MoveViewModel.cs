using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using jakaApi;
using jkType;
using UI_Jaka.Core;

namespace UI_Jaka.MVVM.ViewModel
{
    public class MoveViewModel : ObservableObject
    {
        //public double J1 { get; set; }
        //public double J2 { get; set; }
        //public double J3 { get; set; }
        //public double J4 { get; set; }
        //public double J5 { get; set; }
        //public double J6 { get; set; }

        //private bool _enabled;
        //public bool Enabled
        //{
        //    get => _enabled;
        //    set
        //    {
        //        _enabled = value; OnPropertyChanged();
        //    }
        //}
        private double _j1;
        public double J1
        {
            get => _j1;
            set
            {
                _j1= value; OnPropertyChanged();
            }
        }

        private double _j2;
        public double J2
        {
            get => _j2;
            set
            {
                _j2 = value; OnPropertyChanged();
            }
        }

        private double _j3;
        public double J3
        {
            get => _j3;
            set
            {
                _j3 = value; OnPropertyChanged();
            }
        }

        private double _j4;
        public double J4
        {
            get => _j4;
            set
            {
                _j4 = value; OnPropertyChanged();
            }
        }

        private double _j5;
        public double J5
        {
            get => _j5;
            set
            {
                _j5 = value; OnPropertyChanged();
            }
        }

        private double _j6;
        public double J6
        {
            get => _j6;
            set
            {
                _j6 = value; OnPropertyChanged();
            }
        }


        public double X { get; set; }
        public double Y { get; set; }
        public double Z { get; set; }
        public double Rx { get; set; }
        public double Ry { get; set; }
        public double Rz { get; set; }

        private int _rshd;
        private Window _window;

        public RobotSession Session => RobotSession.Instance;

        public RelayCommand MoveJCommand { get; }
        public RelayCommand MoveLCommand { get; }
        public RelayCommand CalculateIKCommand { get; }

        public MoveViewModel(int rshd, Window window,
            double j1, double j2, double j3, double j4, double j5, double j6,
            double x, double y, double z, double rx, double ry, double rz)
        {
            _rshd = rshd;
            _window = window;

            J1 = j1;
            J2 = j2;
            J3 = j3;
            J4 = j4;
            J5 = j5;
            J6 = j6;

            X = x;
            Y = y;
            Z = z;
            Rx = rx;
            Ry = ry;
            Rz = rz;

            MoveJCommand = new RelayCommand(o => MoveJ());
            MoveLCommand = new RelayCommand(o => MoveL());
            CalculateIKCommand = new RelayCommand(o => CalculateIK());
        }
        private double DegToRad(double deg) => deg * Math.PI / 180.0;
        private double RadToDeg(double rad) => rad * 180.0 / Math.PI;

        private void MoveJ()
        {
            try 
            {
                var joints = new JKTYPE.JointValue();
                joints.jVal = new double[6]; // if struct uses array field
                joints.jVal[0] = DegToRad(J1);
                joints.jVal[1] = DegToRad(J2);
                joints.jVal[2] = DegToRad(J3);
                joints.jVal[3] = DegToRad(J4);
                joints.jVal[4] = DegToRad(J5);
                joints.jVal[5] = DegToRad(J6);
                double[] target = { J1, J2, J3, J4, J5, J6 };
                int ret = jakaAPI.joint_move(
                    //ref _rshd,
                    ref RobotSession.Instance.Rshd,
                    ref joints, JKTYPE.MoveMode.ABS, true,
                    RobotSession.Instance.JointSpeed);
                if (ret == 0)
                {
                    MessageBox.Show("MoveJ command sent OK");
                }
                else
                {
                    MessageBox.Show($"MoveJ failed, code: {ret}");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error in MoveJ: {ex.Message}");
                return;
            }
            //double[] target = { J1, J2, J3, J4, J5, J6 };
            finally
            {
                _window.Close();
            }
            
        }



        //private void MoveL()
        //{
        //    try
        //    {
        //        var pose = new JKTYPE.CartesianPose();

        //        // fill translation
        //        pose.tran.x = X;
        //        pose.tran.y = Y;
        //        pose.tran.z = Z;

        //        // SDK likely expects rpy in radians:
        //        pose.rpy.rx = DegToRad(Rx);
        //        pose.rpy.ry = DegToRad(Ry);
        //        pose.rpy.rz = DegToRad(Rz);



        //        // call SDK — example signature: linear_move(ref int handle, ref CartesianPose pose, MoveMode, bool block, int vel)
        //        int ret = jakaAPI.linear_move(
        //            ref RobotSession.Instance.Rshd, 
        //            ref pose, JKTYPE.MoveMode.ABS, true,
        //            //vel
        //            RobotSession.Instance.LinearSpeed
        //            );
        //        if (ret == 0)
        //        {
        //            MessageBox.Show("MoveL command sent OK.");
        //        }
        //        else
        //        {
        //            MessageBox.Show($"MoveL failed, code: {ret}");
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        MessageBox.Show($"MoveL exception: {ex.Message}");
        //    }
        //    finally
        //    {
        //        _window.Close();
        //    }
        //}
        private JKTYPE.JointValue _ikResult;
        public bool IsIKValid { get; private set; }
        private void CalculateIK()
        {
            try
            {
                // 1. Lấy joint hiện tại làm seed
                var refJoint = new JKTYPE.JointValue();
                refJoint.jVal = new double[6];

                int ret = jakaAPI.get_joint_position(
                    ref RobotSession.Instance.Rshd,
                    ref refJoint);

                if (ret != 0)
                {
                    MessageBox.Show("Cannot get current joint position");
                    IsIKValid = false;
                    return;
                }

                // 2. Tạo pose Cartesian từ textbox
                var targetPose = new JKTYPE.CartesianPose();

                targetPose.tran.x = X;
                targetPose.tran.y = Y;
                targetPose.tran.z = Z;

                targetPose.rpy.rx = DegToRad(Rx);
                targetPose.rpy.ry = DegToRad(Ry);
                targetPose.rpy.rz = DegToRad(Rz);

                // 3. Biến chứa kết quả IK
                var resultJoint = new JKTYPE.JointValue();
                resultJoint.jVal = new double[6];

                // 4. Gọi SDK kine_inverse
                ret = jakaAPI.kine_inverse(
                    ref RobotSession.Instance.Rshd,
                    ref refJoint,
                    ref targetPose,
                    ref resultJoint);

                if (ret != 0)
                {
                    MessageBox.Show($"IK failed, code = {ret}");
                    IsIKValid = false;
                    return;
                }

                // 5. IK OK → lưu kết quả
                _ikResult = resultJoint;
                IsIKValid = true;

                // 6. Hiển thị kết quả ra textbox joint (deg)
                J1 = RadToDeg(resultJoint.jVal[0]);
                J2 = RadToDeg(resultJoint.jVal[1]);
                J3 = RadToDeg(resultJoint.jVal[2]);
                J4 = RadToDeg(resultJoint.jVal[3]);
                J5 = RadToDeg(resultJoint.jVal[4]);
                J6 = RadToDeg(resultJoint.jVal[5]);

                MessageBox.Show("IK calculation successful");
            }
            catch (Exception ex)
            {
                IsIKValid = false;
                MessageBox.Show($"IK Exception: {ex.Message}");
            }
        }
        private void MoveL()
        {
            if (!IsIKValid)
            {
                MessageBox.Show("Please calculate IK before MoveL");
                return;
            }

            try
            {
                var pose = new JKTYPE.CartesianPose();

                pose.tran.x = X;
                pose.tran.y = Y;
                pose.tran.z = Z;

                pose.rpy.rx = DegToRad(Rx);
                pose.rpy.ry = DegToRad(Ry);
                pose.rpy.rz = DegToRad(Rz);

                int ret = jakaAPI.linear_move(
                    ref RobotSession.Instance.Rshd,
                    ref pose,
                    JKTYPE.MoveMode.ABS,
                    true,
                    RobotSession.Instance.LinearSpeed);

                if (ret != 0)
                {
                    MessageBox.Show($"MoveL failed, code: {ret}");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"MoveL exception: {ex.Message}");
            }
        }



    }

}
