using Lesson06.Collections.Infrastructure;

namespace Lesson06.Collections.ViewModels;

public class InspectionItem : ViewModelBase
{
    private decimal? _widthMm;

    public int Id { get; }

    public string ProductCode => $"P{Id:D3}";

    public decimal? WidthMm
    {
        get => _widthMm;
        set
        {
            if (SetProperty(ref _widthMm, value))
            {
                OnPropertyChanged(nameof(Status));
            }
        }
    }

    public string Status
    {
        get
        {
            if (WidthMm is null)
                return "ERROR";

            return WidthMm >= 3.90m && WidthMm <= 4.10m
                ? "OK"
                : "NG";
        }
    }

    public InspectionItem(int id, decimal? widthMm)
    {
        Id = id;
        _widthMm = widthMm;
    }
}