using System.Windows;
using System.Windows.Input;

namespace SimpleCodeStudio;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private void Editor_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.F5)
        {
            var vm = (ViewModels.MainViewModel)DataContext;
            vm.RunCommand.Execute(null);
            e.Handled = true;
        }

        if (e.Key == Key.S && Keyboard.Modifiers == ModifierKeys.Control)
        {
            var vm = (ViewModels.MainViewModel)DataContext;
            vm.SaveCommand.Execute(null);
            e.Handled = true;
        }
    }
}