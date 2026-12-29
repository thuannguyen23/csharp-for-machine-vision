
using System.Collections.ObjectModel;
using System.Linq;
using Lesson06.Collections.Infrastructure;

namespace Lesson06.Collections.ViewModels;

public class MainViewModel : ViewModelBase
{
    private readonly decimal?[] _samples =
    {
        4.02m,
        4.25m,
        3.98m,
        null,
        4.06m
    };

    private int _nextId = 1;

    // Collection chứa các kết quả kiểm tra
    public ObservableCollection<InspectionItem> Results
        { get; } = new();

    private InspectionItem? _selectedResult;

    public InspectionItem? SelectedResult
    {
        get => _selectedResult;
        set
        {
            if (SetProperty(ref _selectedResult, value))
            {
                RemoveCommand.NotifyCanExecuteChanged();
                RecheckCommand.NotifyCanExecuteChanged();
            }
        }
    }

    // Các property thống kê
    public int TotalCount => Results.Count;

    public int OkCount =>
        Results.Count(x => x.Status == "OK");

    public int NgCount =>
        Results.Count(x => x.Status == "NG");

    public int ErrorCount =>
        Results.Count(x => x.Status == "ERROR");

    // Commands
    public RelayCommand InspectCommand { get; }
    public RelayCommand RemoveCommand { get; }
    public RelayCommand RecheckCommand { get; }
    public RelayCommand ClearCommand { get; }

    public MainViewModel()
    {
        InspectCommand = new RelayCommand(
            _ => Inspect()
        );

        RemoveCommand = new RelayCommand(
            _ => RemoveSelected(),
            _ => SelectedResult is not null
        );

        RecheckCommand = new RelayCommand(
            _ => RecheckSelected(),
            _ => SelectedResult is not null
        );

        ClearCommand = new RelayCommand(
            _ => Clear(),
            _ => Results.Count > 0
        );

        // Khi collection thay đổi
        Results.CollectionChanged += (_, _) =>
        {
            RefreshStatistics();

            ClearCommand.NotifyCanExecuteChanged();
        };
    }

    private void Inspect()
    {
        var width =
            _samples[(_nextId - 1) % _samples.Length];

        var result = new InspectionItem(
            _nextId,
            width
        );

        _nextId++;

        Results.Add(result);
    }

    private void RemoveSelected()
    {
        if (SelectedResult is null)
            return;

        Results.Remove(SelectedResult);

        SelectedResult = null;
    }

    private void RecheckSelected()
    {
        if (SelectedResult is null)
            return;

        // Thay đổi phép đo giả lập của item đang chọn.
        SelectedResult.WidthMm =
            SelectedResult.Status == "OK"
                ? 4.25m
                : 4.02m;

        RefreshStatistics();
    }

    private void Clear()
    {
        SelectedResult = null;

        Results.Clear();
    }

    private void RefreshStatistics()
    {
        OnPropertyChanged(nameof(TotalCount));
        OnPropertyChanged(nameof(OkCount));
        OnPropertyChanged(nameof(NgCount));
        OnPropertyChanged(nameof(ErrorCount));
    }
}
