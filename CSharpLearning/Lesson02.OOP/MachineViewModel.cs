using System.ComponentModel;

namespace Lesson02.OOP;

public class MachineViewModel : INotifyPropertyChanged
{
    private string _status = "STOPPED";
    
    private int _okCount  = 0;
    
    private int _totalCount = 0;
    
    public int NgCount => TotalCount - OkCount;

    public event PropertyChangedEventHandler?
        PropertyChanged;

    public string Status
    {
        get => _status;

        set
        {
            if (_status == value)
                return;

            _status = value;

            PropertyChanged?.Invoke(
                this,
                new PropertyChangedEventArgs(
                    nameof(Status)
                )
            );
        }
    }
    
    public int TotalCount 
    {
        get => _totalCount;
        set 
        {
            if (_totalCount == value)
                return;

            _totalCount = value;

            PropertyChanged?.Invoke(
                this,
                new PropertyChangedEventArgs(
                    nameof(TotalCount)
                )
            );
            
            PropertyChanged?.Invoke(
                this,
                new PropertyChangedEventArgs(
                    nameof(NgCount)
                )
            );
        }
    } 
        
    public int OkCount 
    {
        get => _okCount;
        set 
        {
            if (_okCount == value)
                return;

            _okCount = value;

            PropertyChanged?.Invoke(
                this,
                new PropertyChangedEventArgs(
                    nameof(OkCount)
                )
            );
            
            PropertyChanged?.Invoke(
                this,
                new PropertyChangedEventArgs(
                    nameof(NgCount)
                )
            );
        }
    }
}