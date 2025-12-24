using System;
using System.Text;
using System.Windows;
using System.Windows.Input;
using jakaApi;
using jkType;
using UI_Jaka.Core;

namespace UI_Jaka.MVVM.ViewModel
{
    public class TcpSettingViewModel : ObservableObject
    {
        public int TcpId { get; set; } = 1;
        public string TcpName { get; set; } = "TCP1";

        public double TcpX { get; set; }
        public double TcpY { get; set; }
        public double TcpZ { get; set; }

        public double TcpRx { get; set; }
        public double TcpRy { get; set; }
        public double TcpRz { get; set; }

        public ICommand SetTcpCommand { get; }
        public ICommand ActivateTcpCommand { get; }
        public ICommand GetTcpCommand { get; }


        public TcpSettingViewModel()
        {
            SetTcpCommand = new RelayCommand(SetTcp);
            GetTcpCommand = new RelayCommand(GetTcp);
            ActivateTcpCommand = new RelayCommand(ActivateTcp);
        }

        private double DegToRad(double deg) => deg * Math.PI / 180.0;
        private double RadToDeg(double rad)
        {
            return rad * 180.0 / Math.PI;
        }


        // ==========================
        // SET TCP DATA
        // ==========================
        private void SetTcp(object obj)
        {
            
            var session = RobotSession.Instance;
            //if (!session.Connected) return;
            //MessageBox.Show($"Connected = {session.Connected}");

            int handle = session.Rshd;
            MessageBox.Show($"Rshd = {session.Rshd}");

            JKTYPE.CartesianPose tcp = new JKTYPE.CartesianPose
            {
                tran =
                {
                    x = TcpX,
                    y = TcpY,
                    z = TcpZ
                },
                rpy =
                {
                    rx = DegToRad(TcpRx),
                    ry = DegToRad(TcpRy),
                    rz = DegToRad(TcpRz)
                }
            };

            int ret = jakaAPI.set_tool_data(
                ref handle,
                TcpId,
                ref tcp,
                TcpName
            );

            if (ret == 0)
            {
                // cập nhật state toàn hệ thống
                MessageBox.Show("Set TCP thành công");
            }
        }

        // ==========================
        // ACTIVATE TCP
        // ==========================
        private void ActivateTcp(object obj)
        {
            
            int handle = RobotSession.Instance.Rshd;
            jakaAPI.set_tool_id(ref handle, TcpId);
            MessageBox.Show($"set_tool_id ret = {handle}");
        }
        //get tool
        private void GetTcp(object obj)
        {
            try
            {
                var session = RobotSession.Instance;

                //if (!session.Connected)
                //{
                //    MessageBox.Show("Robot chưa kết nối");
                //    return;
                //}

                int handle = session.Rshd;

                JKTYPE.CartesianPose tcp = new JKTYPE.CartesianPose();

                int ret = jakaAPI.get_tool_data(
                    ref handle,
                    TcpId,
                    ref tcp
                );

                if (ret != 0)
                {
                    MessageBox.Show($"get_tool_data lỗi (code={ret})");
                    return;
                }

                // cập nhật lên UI
                TcpX = tcp.tran.x;
                TcpY = tcp.tran.y;
                TcpZ = tcp.tran.z;

                TcpRx = RadToDeg(tcp.rpy.rx);
                TcpRy = RadToDeg(tcp.rpy.ry);
                TcpRz = RadToDeg(tcp.rpy.rz);

                OnPropertyChanged(nameof(TcpX));
                OnPropertyChanged(nameof(TcpY));
                OnPropertyChanged(nameof(TcpZ));
                OnPropertyChanged(nameof(TcpRx));
                OnPropertyChanged(nameof(TcpRy));
                OnPropertyChanged(nameof(TcpRz));

                MessageBox.Show("Đã đọc TCP từ robot");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

    }
}
