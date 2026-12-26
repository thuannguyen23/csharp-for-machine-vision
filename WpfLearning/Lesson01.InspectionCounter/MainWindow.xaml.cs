using System.Windows;

namespace Lesson01.InspectionCounter;

public partial class MainWindow : Window
{
    private int _count = 0;

    public MainWindow()
    {
        InitializeComponent();
    }

    private void Increase_Click(
        object sender, RoutedEventArgs e)
    {
        _count++;
        UpdateDisplay();
    }

    private void Decrease_Click(
        object sender, RoutedEventArgs e)
    {
        _count--;
        UpdateDisplay();
    }

    private void Reset_Click(
        object sender, RoutedEventArgs e)
    {
        _count = 0;
        UpdateDisplay();
    }

    private void UpdateDisplay()
    {
        CountText.Text = _count.ToString();
    }
}