using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace BillTracker.Classes
{
    public class RelayCommand : ICommand
    {
        private readonly Action<object> _execute;
        private readonly Func<object, bool> _canExecute;

        // The event handler requests WPF to re-evaluate the CanExecute method
        public event EventHandler CanExecuteChanged
        {
            add { CommandManager.RequerySuggested += value; }
            remove { CommandManager.RequerySuggested -= value; }
        }

        // Constructor that accepts both execute action and optional canExecute function
        public RelayCommand(Action<object> execute, Func<object, bool> canExecute = null)
        {
            _execute = execute ?? throw new ArgumentNullException(nameof(execute));
            _canExecute = canExecute;
        }

        // Determines if the command can execute (e.g., if the button should be enabled)
        public bool CanExecute(object parameter) => _canExecute == null || _canExecute(parameter);

        // Executes the command logic
        public void Execute(object parameter) => _execute(parameter);
    }
}
