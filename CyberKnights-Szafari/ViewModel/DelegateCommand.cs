using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace MaciLaci_WPF.ViewModel
{

    /// <summary>
    /// Egy parancsot reprezentáló osztály.
    /// </summary>
    public class DelegateCommand : ICommand
    {
        private readonly Action _execute;
        private readonly Func<Boolean> _canExecute;

        /// <summary>
        /// Parancs létrehozása.
        /// </summary>
        /// <param name="execute">Mit csináljon a parancs.</param>
        /// <param name="canExecute">Végrehajtható-e a parancs.</param>
        public DelegateCommand(Action execute, Func<Boolean> canExecute)
        {
            _execute = execute;
            _canExecute = canExecute;
        }

        /// <summary>
        /// Parancs végrehajtható-e.
        /// </summary>
        /// <param name="parameter">A kérdéses parancs.</param>
        /// <returns></returns>
        public Boolean CanExecute(Object? parameter) => _canExecute == null || _canExecute();
        /// <summary>
        ///  Végrehajtja a parancsot.
        /// </summary>
        /// <param name="parameter">A parancs.</param>
        public void Execute(Object? parameter) => _execute();

        public event EventHandler? CanExecuteChanged
        {
            add => CommandManager.RequerySuggested += value;
            remove => CommandManager.RequerySuggested -= value;
        }
    }

}
