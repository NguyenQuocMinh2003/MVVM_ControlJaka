using System;
using System.Windows.Input;

namespace UI_Jaka.Core
{
    /*class RelayCommand : ICommand
    {
       private Action<object> _execute;
       private Func<object, bool> _canExecute;

       public event EventHandler CanExecuteChanged
       {
           add { CommandManager.RequerySuggested += value; }
           remove { CommandManager.RequerySuggested -= value; }
       }
       public RelayCommand(Action<object?> execute, Func<object, bool> canExecute = null)
       {
           _execute = execute;
           _canExecute = canExecute;
       }

       public bool CanExecute(object parameter)
       {
           return _canExecute == null || _canExecute(parameter);
       }
       public void Execute(object parameter)
       {
           _execute(parameter);
       }
       /////

    }*/
    public class RelayCommand : ICommand
    {
        private readonly Action<object> _execute;
        private readonly Predicate<object> _canExecute;

        public RelayCommand(Action<object> execute, Predicate<object> canExecute = null)
        {
            _execute = execute ?? throw new ArgumentNullException(nameof(execute));
            _canExecute = canExecute;
        }

        public bool CanExecute(object parameter)
        {
            return _canExecute == null || _canExecute(parameter);
        }

        public void Execute(object parameter)
        {
            _execute(parameter);
        }

        public event EventHandler CanExecuteChanged;

        public void RaiseCanExecuteChanged()
        {
            CanExecuteChanged?.Invoke(this, EventArgs.Empty);
        }
    }
}
