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
    public class SetPayloadViewModel : ObservableObject
    {
        public double Mass { get; set; }
        public double Cx { get; set; }
        public double Cy { get; set; }
        public double Cz { get; set; }

        private int _rshd;

        public RelayCommand OkCommand { get; }
        public RelayCommand CancelCommand { get; }

        private Window _window;

        public SetPayloadViewModel(int rshd, Window window,
            double mass, double x, double y, double z)
        {
            _rshd = rshd;
            _window = window;

            Mass = mass;
            Cx = x;
            Cy = y;
            Cz = z;

            OkCommand = new RelayCommand(o => ApplyPayload());
            CancelCommand = new RelayCommand(o => _window.Close());
        }

        private void ApplyPayload()
        {
            JKTYPE.PayLoad pl = new JKTYPE.PayLoad();
            pl.mass = Mass;
            pl.centroid.x = Cx;
            pl.centroid.y = Cy;
            pl.centroid.z = Cz;

            int ret = jakaAPI.set_payload(ref _rshd, ref pl);

            if (ret == 0)
            {
                MessageBox.Show("Set payload OK!", "Success");
                _window.DialogResult = true;
            }
            else
            {
                MessageBox.Show("Set payload FAILED!", "Error");
            }

            _window.Close();
        }
    }
}
