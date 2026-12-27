using System.Windows;
using Lesson04.PropertyChanged.ViewModels;

namespace Lesson04.PropertyChanged;

public partial class MainWindow : Window
{
    private readonly InspectionViewModel _viewModel;

    public MainWindow()
    {
        InitializeComponent();

        _viewModel = new InspectionViewModel();

        DataContext = _viewModel;
    }

    private void Ok_Click(
        object sender,
        RoutedEventArgs e)
    {
        _viewModel.RecordOk();
    }

    private void Ng_Click(
        object sender,
        RoutedEventArgs e)
    {
        _viewModel.RecordNg();
    }

    private void Error_Click(
        object sender,
        RoutedEventArgs e)
    {
        _viewModel.RecordError();
    }

    private void Reset_Click(
        object sender,
        RoutedEventArgs e)
    {
        _viewModel.Reset();
    }
    
    private void Connect_Click(
        object sender,
        RoutedEventArgs e)
    {
        _viewModel.Connect();
    }

    private void Disconnect_Click(
        object sender,
        RoutedEventArgs e)
    {
        _viewModel.Disconnect();
    }
}