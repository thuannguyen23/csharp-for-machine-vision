using Lesson05.Commands.Infrastructure;

namespace Lesson05.Commands.ViewModels;

public class InspectionViewModel : ViewModelBase
{
    private bool _isCameraConnected;
    private bool _isPlcReady;
    private bool _isRunning;

    private int _okCount;
    private int _ngCount;
    private int _errorCount;

    private string _lastResult = "—";

    // COMMANDS

    public RelayCommand StartCommand { get; }
    public RelayCommand StopCommand { get; }
    public RelayCommand RecordResultCommand { get; }
    public RelayCommand ResetCommand { get; }

    public InspectionViewModel()
    {
        StartCommand = new RelayCommand(
            _ => Start(),
            _ => CanStart());

        StopCommand = new RelayCommand(
            _ => Stop(),
            _ => IsRunning);

        RecordResultCommand = new RelayCommand(
            RecordResult,
            CanRecordResult);

        ResetCommand = new RelayCommand(
            _ => Reset(),
            _ => !IsRunning && TotalCount > 0);
    }

    // DEVICE STATE

    public bool IsCameraConnected
    {
        get => _isCameraConnected;

        set
        {
            if (SetProperty(ref _isCameraConnected, value))
            {
                OnDeviceStateChanged();
            }
        }
    }

    public bool IsPlcReady
    {
        get => _isPlcReady;

        set
        {
            if (SetProperty(ref _isPlcReady, value))
            {
                OnDeviceStateChanged();
            }
        }
    }

    public bool IsRunning
    {
        get => _isRunning;

        private set
        {
            if (SetProperty(ref _isRunning, value))
            {
                RefreshState();
            }
        }
    }

    private bool DevicesReady =>
        IsCameraConnected && IsPlcReady;

    public string StatusText =>
        IsRunning
            ? "Running"
            : DevicesReady
                ? "Ready"
                : "Not Ready";

    // INSPECTION STATISTICS

    public int OkCount
    {
        get => _okCount;

        private set
        {
            if (SetProperty(ref _okCount, value))
                OnCountsChanged();
        }
    }

    public int NgCount
    {
        get => _ngCount;

        private set
        {
            if (SetProperty(ref _ngCount, value))
                OnCountsChanged();
        }
    }

    public int ErrorCount
    {
        get => _errorCount;

        private set
        {
            if (SetProperty(ref _errorCount, value))
                OnCountsChanged();
        }
    }

    public int TotalCount =>
        OkCount + NgCount + ErrorCount;

    public string LastResult
    {
        get => _lastResult;
        private set => SetProperty(ref _lastResult, value);
    }

    // COMMAND CONDITIONS

    private bool CanStart()
    {
        return DevicesReady && !IsRunning;
    }

    private bool CanRecordResult(object? parameter)
    {
        return IsRunning
            && DevicesReady
            && parameter is string result
            && (result is "OK" or "NG" or "ERROR");
    }

    // COMMAND ACTIONS

    private void Start()
    {
        IsRunning = true;
    }

    private void Stop()
    {
        IsRunning = false;
    }

    private void RecordResult(object? parameter)
    {
        switch (parameter)
        {
            case "OK":
                OkCount++;
                LastResult = "OK";
                break;

            case "NG":
                NgCount++;
                LastResult = "NG";
                break;

            case "ERROR":
                ErrorCount++;
                LastResult = "ERROR";
                break;
        }
    }

    private void Reset()
    {
        OkCount = 0;
        NgCount = 0;
        ErrorCount = 0;

        LastResult = "—";
    }

    // STATE NOTIFICATIONS

    private void OnDeviceStateChanged()
    {
        if (IsRunning && !DevicesReady)
        {
            IsRunning = false;
            return;
        }

        RefreshState();
    }

    private void RefreshState()
    {
        OnPropertyChanged(nameof(StatusText));

        StartCommand.NotifyCanExecuteChanged();
        StopCommand.NotifyCanExecuteChanged();
        RecordResultCommand.NotifyCanExecuteChanged();
        ResetCommand.NotifyCanExecuteChanged();
    }

    private void OnCountsChanged()
    {
        OnPropertyChanged(nameof(TotalCount));

        ResetCommand.NotifyCanExecuteChanged();
    }
}