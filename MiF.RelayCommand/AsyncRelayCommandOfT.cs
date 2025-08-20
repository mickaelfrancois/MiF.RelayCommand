namespace MiF.RelayCommand;

public partial class AsyncRelayCommand<T>(Func<T, Task> executeAsync, Func<T, bool>? canExecute = null, bool allowConcurrentExecutions = false) : System.Windows.Input.ICommand
{
    private readonly Func<T, Task> _executeAsync = executeAsync ?? throw new ArgumentNullException(nameof(executeAsync));
    private int _isExecuting; // 0 = false, 1 = true
    public event EventHandler? CanExecuteChanged;

    public bool IsExecuting => Interlocked.CompareExchange(ref _isExecuting, 0, 0) == 1;

    public bool CanExecute(object? parameter)
    {
        if (!allowConcurrentExecutions && IsExecuting)
            return false;

        if (canExecute is null)
            return true;

        if (parameter is null)
        {
            if (IsNullAllowed<T>())
                return canExecute(default!);

            return false;
        }

        if (parameter is T t)
            return canExecute(t);

        return false;
    }

    public async void Execute(object? parameter)
    {
        if (!allowConcurrentExecutions && !TryBeginExecute())
            return;

        try
        {
            RaiseCanExecuteChanged();

            if (parameter is null)
            {
                if (IsNullAllowed<T>())
                    await _executeAsync(default!).ConfigureAwait(false);

                return;
            }

            if (parameter is T t)
                await _executeAsync(t).ConfigureAwait(false);
        }
        finally
        {
            if (!allowConcurrentExecutions)
                EndExecute();

            RaiseCanExecuteChanged();
        }
    }

    public void RaiseCanExecuteChanged() => CanExecuteChanged?.Invoke(this, EventArgs.Empty);

    private bool TryBeginExecute() => Interlocked.Exchange(ref _isExecuting, 1) == 0;

    private void EndExecute() => Interlocked.Exchange(ref _isExecuting, 0);

    private static bool IsNullAllowed<TType>() => default(TType) is null;
}