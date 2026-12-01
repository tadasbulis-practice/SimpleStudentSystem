using System.Windows;

namespace SimpleStudentWpf;

/// <summary>
/// No logic here on purpose: everything the window shows and does comes from MainViewModel
/// through {Binding ...} in MainWindow.xaml (compare with the WinForms app, where the form does the work).
/// </summary>
public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }
}
