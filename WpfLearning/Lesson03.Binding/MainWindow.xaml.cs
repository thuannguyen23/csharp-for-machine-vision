using System.Windows;
using System.Windows.Controls;
using Lesson03.Binding.Models;

namespace Lesson03.Binding;

public partial class MainWindow : Window
{
    private readonly CameraSettings _settings;

    public MainWindow()
    {
        InitializeComponent();

        _settings = new CameraSettings();

        DataContext = _settings;
    }

    private void ReadSettings_Click(
        object sender,
        RoutedEventArgs e)
    {
        MessageBox.Show(
            $"Camera: {_settings.CameraName}\n" +
            $"Recipe: {_settings.RecipeName}\n" +
            $"Threshold: {_settings.Threshold:F0}\n" +
            $"Exposure: {_settings.Exposure}\n" +
            $"Auto Inspection: {_settings.AutoInspection}",

            "Current C# Settings");
    }

    private void ChangeInCode_Click(
        object sender,
        RoutedEventArgs e)
    {
        _settings.CameraName = "Camera 02";
        _settings.Threshold = 200;
    }

    private void RefreshUi_Click(
        object sender,
        RoutedEventArgs e)
    {
        CameraNameBox
            .GetBindingExpression(TextBox.TextProperty)
            ?.UpdateTarget();

        ThresholdSlider
            .GetBindingExpression(Slider.ValueProperty)
            ?.UpdateTarget();
    }
}