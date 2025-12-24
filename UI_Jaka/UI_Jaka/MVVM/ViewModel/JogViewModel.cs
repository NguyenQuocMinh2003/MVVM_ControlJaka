using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UI_Jaka.Core;
using UI_Jaka.Core.Enums;

public class JogViewModel : ObservableObject
{
    public RobotSession Session => RobotSession.Instance;

    public RelayCommand JogPlusCommand { get; }
    public RelayCommand JogMinusCommand { get; }

    private readonly int _jointIndex;

    public JogViewModel(int jointIndex)
    {
        _jointIndex = jointIndex;

        JogPlusCommand = new RelayCommand(
            _ => Jog(JogDirection.Positive),
            _ => Session.Enabled
        );

        JogMinusCommand = new RelayCommand(
            _ => Jog(JogDirection.Negative),
            _ => Session.Enabled
        );
    }

    private void Jog(JogDirection dir)
    {
        int ret = RobotJogService.JogJoint(_jointIndex, dir);

        // log nếu cần
    }
}

