using System.Configuration;

namespace Lesson04.PropertyChanged.ViewModels;

public class InspectionViewModel : ViewModelBase
{
    private int _okCount;
    private int _ngCount;
    private int _errorCount;
    private string _lastResult = "Ready";
    
    private double _cycleTimeMs;    
    private bool _isCameraConnected;
    
    public bool CanOperate => IsCameraConnected;

    public int OkCount
    {
        get => _okCount;

        private set
        {
            if (SetProperty(ref _okCount, value))
            {
                OnPropertyChanged(nameof(TotalCount));
                OnPropertyChanged(nameof(YieldText));
            }
        }
    }

    public int NgCount
    {
        get => _ngCount;

        private set
        {
            if (SetProperty(ref _ngCount, value))
            {
                OnPropertyChanged(nameof(TotalCount));
                OnPropertyChanged(nameof(YieldText));
            }
        }
    }

    public int ErrorCount
    {
        get => _errorCount;

        private set
        {
            if (SetProperty(ref _errorCount, value))
            {
                OnPropertyChanged(nameof(TotalCount));
            }
        }
    }

    public string LastResult
    {
        get => _lastResult;

        private set =>
            SetProperty(ref _lastResult, value);
    }

    public int TotalCount =>
        OkCount + NgCount + ErrorCount;

    public string YieldText
    {
        get
        {
            int validCount = OkCount + NgCount;

            if (validCount == 0)
                return "—";

            double yield = (double)OkCount / validCount;

            return yield.ToString("P1");
        }
    }

    public void RecordOk()
    {
        OkCount++;

        LastResult = "OK";
    }

    public void RecordNg()
    {
        NgCount++;

        LastResult = "NG";
    }

    public void RecordError()
    {
        ErrorCount++;

        LastResult = "ERROR";
    }

    public void Reset()
    {
        OkCount = 0;
        NgCount = 0;
        ErrorCount = 0;

        LastResult = "Ready";
    }
    
    public double CycleTimeMs
    {
        get => _cycleTimeMs;
        private set => SetProperty(ref _cycleTimeMs, value);
    }

    public bool IsCameraConnected
    {
        get => _isCameraConnected;
        set
        {
            if (SetProperty(ref _isCameraConnected, value))
            {
                OnPropertyChanged(nameof(ConnectionStatus));
                
                // Computed properties
                OnPropertyChanged(nameof(CanOperate));
            }
        }
    }
    
    public string ConnectionStatus => IsCameraConnected ? "Connected" : "Disconnected";

    public void Connect()
    {
        IsCameraConnected = true;
    }
    
    public void Disconnect()
    {
        IsCameraConnected = false;
    }
}