using System.Globalization;
using System.Windows;

namespace Lesson01.InspectionCounter;

public partial class MainWindow : Window
{
    private int _passCount = 0;
    private int _failCount = 0;

    public MainWindow()
    {
        InitializeComponent();
        UpdateDisplay();
    }

    private void Pass_Click(object sender, RoutedEventArgs e)
    {
        _passCount++;
        UpdateDisplay();
    }

    private void Fail_Click(object sender, RoutedEventArgs e)
    {
        _failCount++;
        UpdateDisplay();
    }

    private void Reset_Click(object sender, RoutedEventArgs e)
    {
        _passCount = 0;
        _failCount = 0;
        UpdateDisplay();
    }

    private void UpdateDisplay()
    {
        int total = _passCount + _failCount;
        double passRate = total == 0
            ? 0.0
            : _passCount * 100.0 / total;

        TotalCountText.Text = total.ToString();
        PassCountText.Text = _passCount.ToString();
        FailCountText.Text = _failCount.ToString();
        PassRateText.Text = passRate.ToString("0.0", CultureInfo.InvariantCulture) + "%";
        PassRateBar.Value = passRate;
    }
}