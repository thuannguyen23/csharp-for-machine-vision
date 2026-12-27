using System.Windows;
using Lesson05.Commands.ViewModels;

namespace Lesson05.Commands;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();

        DataContext = new InspectionViewModel();
    }
}