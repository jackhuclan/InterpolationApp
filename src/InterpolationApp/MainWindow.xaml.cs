using System.Windows;
using InterpolationApp.ViewModels;

namespace InterpolationApp;

/// <summary>插补算法主窗口：布局与绑定全部在 XAML；代码后台只做 InitializeComponent。</summary>
public partial class MainWindow : Window
{
    public MainWindow(InterpolationMainViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
