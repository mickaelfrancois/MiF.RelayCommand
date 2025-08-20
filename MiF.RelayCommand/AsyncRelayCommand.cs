namespace MiF.RelayCommand;

public partial class AsyncRelayCommand(Func<Task> executeAsync, Func<bool>? canExecute = null, bool allowConcurrentExecutions = false) : System.Windows.Input.ICommand
{
    private readonly Func<Task> _executeAsync = executeAsync ?? throw new ArgumentNullException(nameof(executeAsync));
    private int _isExecuting; // 0 = false, 1 = true
    public event EventHandler? CanExecuteChanged;

    public bool IsExecuting => Interlocked.CompareExchange(ref _isExecuting, 0, 0) == 1;

    public bool CanExecute(object? parameter)
    {
        if (!allowConcurrentExecutions && IsExecuting)
            return false;

        return canExecute?.Invoke() ?? true;
    }

    public async void Execute(object? parameter)
    {
        if (!allowConcurrentExecutions && !TryBeginExecute())
            return;

        try
        {
            RaiseCanExecuteChanged();
            await _executeAsync().ConfigureAwait(false);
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
}

