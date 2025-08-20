namespace MiF.RelayCommand;


public partial class RelayCommand<T>(Action<T> execute, Func<T, bool>? canExecute = null) : System.Windows.Input.ICommand
{
    private readonly Action<T> _execute = execute ?? throw new ArgumentNullException(nameof(execute));

    public event EventHandler? CanExecuteChanged;

    public bool CanExecute(object? parameter)
    {
        if (canExecute is null) return true;

        // Null allowed if T is a reference type or nullable
        if (parameter is null)
        {
            if (IsNullAllowed<T>())
                return canExecute(default!);

            return false;
        }

        if (parameter is T value)
            return canExecute(value);

        // Incompatible type, do not execute
        return false;
    }

    public void Execute(object? parameter)
    {
        // Execute only if the type matches (or null is allowed)
        if (parameter is null)
        {
            if (IsNullAllowed<T>())
                _execute(default!);

            return;
        }

        if (parameter is T value)
            _execute(value);
    }

    public void RaiseCanExecuteChanged() => CanExecuteChanged?.Invoke(this, EventArgs.Empty);

    private static bool IsNullAllowed<TType>() => default(TType) is null;
}
