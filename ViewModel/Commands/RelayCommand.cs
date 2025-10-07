using System;
using System.Windows.Input;

namespace BookingApp.ViewModel.Guide
{
    public class RelayCommand<T> : ICommand
    {
        private readonly Action<T?> _execute;
        private readonly Func<T?, bool>? _canExecute;

        public RelayCommand(Action<T?> execute, Func<T?, bool>? canExecute = null)
        {
            _execute = execute ?? throw new ArgumentNullException(nameof(execute));
            _canExecute = canExecute;
        }

        public bool CanExecute(object? parameter) => _canExecute?.Invoke(Cast(parameter)) ?? true;
        public void Execute(object? parameter) => _execute(Cast(parameter));

        
        public event EventHandler? CanExecuteChanged
        {
            add { CommandManager.RequerySuggested += value; }
            remove { CommandManager.RequerySuggested -= value; }
        }

        public void RaiseCanExecuteChanged() => CommandManager.InvalidateRequerySuggested();

        private static T? Cast(object? p)
        {
            if (p is null) return default;
            if (p is T t) return t;
            var target = typeof(T);
            try
            {
                if (target.IsEnum && p is string s) return (T)Enum.Parse(target, s, true);
                return (T)Convert.ChangeType(p, Nullable.GetUnderlyingType(target) ?? target);
            }
            catch { return default; }
        }
    }

    public sealed class RelayCommand : RelayCommand<object?>
    {
        public RelayCommand(Action execute, Func<bool>? canExecute = null)
            : base(_ => execute(), canExecute is null ? null : new Func<object?, bool>(_ => canExecute())) { }

        public RelayCommand(Action<object?> execute, Func<object?, bool>? canExecute = null)
            : base(execute, canExecute) { }
    }
}
