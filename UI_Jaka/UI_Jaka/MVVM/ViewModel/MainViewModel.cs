
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using UI_Jaka.Core;

namespace UI_Jaka.MVVM.ViewModel
{
    class MainViewModel : ObservableObject
    {

        public RelayCommand HomeViewCommand { get; set; }
        public RelayCommand FunctionViewCommand { get; set; }
        public RelayCommand SettingViewCommand { get; set; }
        public ICommand PowerOffCommand { get; }
        public ICommand MinimizeCommand { get; }

        public HomeViewModel HomeVM { get; set; }

        public FunctionViewModel FunctionVM { get; set; }
        public SettingViewModel SettingVM { get; set; }

        private object _currentView;

        public object CurrenView
        {
            get { return _currentView; }
            set
            {
                _currentView = value;
                OnPropertyChanged();
            }
        }
        private bool _isMenuOpen = true;
        public bool IsMenuOpen
        {
            get => _isMenuOpen;
            set
            {
                _isMenuOpen = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(MenuWidth));
            }
        }

        //public GridLength MenuWidth =>
        //    IsMenuOpen ? new GridLength(200) : new GridLength(65);
        public double MenuWidth => IsMenuOpen ? 200 : 65;

        public ICommand ToggleMenuCommand { get; }

        public MainViewModel()
        {
            HomeVM = new HomeViewModel();
            FunctionVM = new FunctionViewModel();
            SettingVM = new SettingViewModel(RobotSession.Instance.Rshd);

            CurrenView = HomeVM;

            HomeViewCommand = new RelayCommand(o =>
            {
                CurrenView = HomeVM;
            });

            FunctionViewCommand = new RelayCommand(o =>
            {
                CurrenView = FunctionVM;
            });

            SettingViewCommand = new RelayCommand(o =>
            {
                CurrenView = SettingVM;
            });
            ToggleMenuCommand = new RelayCommand(_ =>
            {
                IsMenuOpen = !IsMenuOpen;
            });
            PowerOffCommand = new RelayCommand(ExecutePowerOff);
            MinimizeCommand = new RelayCommand(MinimizeWindow);

        }
        private void ExecutePowerOff(object? parameter)
        {
            var result = MessageBox.Show(
                "Do you want to power off the application?",
                "Confirm Power Off",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (result == MessageBoxResult.Yes)
            {
                Application.Current.Shutdown();
            }
        }
        private void MinimizeWindow(object? parameter)
        {
            Application.Current.MainWindow.WindowState = WindowState.Minimized;
        }
    }
}
