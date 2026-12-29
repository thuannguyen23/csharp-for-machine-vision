using System.Windows;
using Lesson06.Collections.ViewModels;

namespace Lesson06.Collections;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();

        DataContext = new MainViewModel();
    }
}