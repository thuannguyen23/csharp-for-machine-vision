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
    
    private bool _isRecipeLoaded;

    // COMMANDS

    public RelayCommand StartCommand { get; }
    public RelayCommand StopCommand { get; }
    public RelayCommand RecordResultCommand { get; }
    public RelayCommand ResetCommand { get; }
    public RelayCommand LoadRecipeCommand { get; }
    public RelayCommand CaptureImageCommand { get; }
    public RelayCommand ExportResultsCommand { get; }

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
        
        LoadRecipeCommand = new RelayCommand(
            _ => LoadRecipe(),
            _ => CanLoadRecipe());

        CaptureImageCommand = new RelayCommand(_ => CaptureImage());
        
        ExportResultsCommand = new RelayCommand(_ => ExportResults(), 
            _ => CanExportResults());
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
    
    public bool IsRecipeLoaded
    {
        get => _isRecipeLoaded;

        private set
        {
            if (SetProperty(ref _isRecipeLoaded, value))
            {
                OnPropertyChanged(nameof(StatusText));
                StartCommand.NotifyCanExecuteChanged();
            }
        }
    }

    private bool DevicesReady =>
        IsCameraConnected && IsPlcReady;

    public string StatusText =>
        IsRunning
            ? "Running"
            : !DevicesReady
                ? "Not Ready"
                : !IsRecipeLoaded
                    ? "No Recipe"
                    : "Ready";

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
        return DevicesReady && !IsRunning && IsRecipeLoaded;
    }

    private bool CanRecordResult(object? parameter)
    {
        return IsRunning
            && DevicesReady
            && parameter is string result
            && (result is "OK" or "NG" or "ERROR");
    }

    private bool CanLoadRecipe()
    {
        return !IsRunning;
    }
    
    private bool CanExportResults()
    {
        return TotalCount > 0;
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
    
    private void LoadRecipe()
    {
        IsRecipeLoaded = true;
    }
    
    private void CaptureImage()
    {
        Console.WriteLine("Camera capture success!");
    }
    
    private void ExportResults()
    {
        Console.WriteLine("Export results success!");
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
        
        LoadRecipeCommand.NotifyCanExecuteChanged();   // thêm
    }

    private void OnCountsChanged()
    {
        OnPropertyChanged(nameof(TotalCount));

        ResetCommand.NotifyCanExecuteChanged();
        
        ExportResultsCommand.NotifyCanExecuteChanged();   // thêm
    }
}