using System.Windows;
using APRILSI.ViewModels;

namespace APRILSI;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        DataContext = new MainViewModel();
    }
}