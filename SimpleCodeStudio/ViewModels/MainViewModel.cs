using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using SimpleCodeStudio.Interpreters;
using SimpleCodeStudio.Helpers;

namespace SimpleCodeStudio.ViewModels;

public class MainViewModel : INotifyPropertyChanged
{
    private string _code = @"fn fib(n) {
    if (n <= 1) { return n }
    return fib(n - 1) + fib(n - 2)
}

var count = 10
var i = 0
while (i < count) {
    print ""Число "" + i + "": "" + fib(i)
    i = i + 1
}";

    public string Code
    {
        get => _code;
        set { _code = value; OnPropertyChanged(); }
    }

    private string _output = "";
    public string Output
    {
        get => _output;
        set { _output = value; OnPropertyChanged(); }
    }

    public ObservableCollection<Variable> Variables { get; set; } = new();
    public ObservableCollection<string> CallStack { get; set; } = new();
    public ObservableCollection<FunctionInfo> Functions { get; set; } = new();

    private Interpreter _interpreter;

    public ICommand RunCommand { get; }
    public ICommand SaveCommand { get; }
    public ICommand ToggleThemeCommand { get; }

    private bool _isDarkTheme = false;
    public bool IsDarkTheme
    {
        get => _isDarkTheme;
        set { _isDarkTheme = value; OnPropertyChanged(); }
    }

    public MainViewModel()
    {
        _interpreter = new Interpreter();
        _interpreter.OnPrint += OnPrint;
        _interpreter.OnInputRequest += OnInputRequest;
        _interpreter.OnVariablesChanged += OnVariablesChanged;
        _interpreter.OnCallStackChanged += OnCallStackChanged;

        RunCommand = new RelayCommand(RunCode);
        SaveCommand = new RelayCommand(SaveCode);
        ToggleThemeCommand = new RelayCommand(ToggleTheme);

        AnalyzeFunctions();
    }

    private void RunCode()
    {
        Output = "";
        Variables.Clear();
        CallStack.Clear();

        try
        {
            var lexer = new Lexer(Code);
            var tokens = lexer.Tokenize();
            var parser = new Parser(tokens);
            var program = parser.Parse();
            _interpreter.Execute(program);
            Output = string.Join("\n", _interpreter.Output);
        }
        catch (Exception ex)
        {
            Output = $"Ошибка: {ex.Message}";
        }
    }

    private void OnPrint(string text)
    {
        // Вывод уже добавляется в Output через Interpreter
        // Этот метод нужен для подписки на событие
    }

    private void OnInputRequest(string message)
    {
        // Здесь будет диалог ввода
        // Пока просто выводим сообщение в Output
        Output += $"[Запрос ввода: {message}]\n";
    }

    private void OnVariablesChanged(Dictionary<string, object> vars)
    {
        Variables.Clear();
        foreach (var kv in vars)
            Variables.Add(new Variable { Name = kv.Key, Value = kv.Value.ToString() });
    }

    private void OnCallStackChanged(Stack<string> stack)
    {
        CallStack.Clear();
        foreach (var item in stack.Reverse())
            CallStack.Add(item);
    }

    private void AnalyzeFunctions()
    {
        Functions.Clear();
        var lines = Code.Split('\n');
        foreach (var line in lines)
        {
            if (line.Trim().StartsWith("fn "))
            {
                var parts = line.Trim().Split(' ');
                if (parts.Length > 1)
                {
                    var name = parts[1].Split('(')[0];
                    Functions.Add(new FunctionInfo { Name = name });
                }
            }
        }
    }

    private void SaveCode()
    {
        try
        {
            var dialog = new Microsoft.Win32.SaveFileDialog
            {
                Filter = "Code files (*.scs)|*.scs|All files (*.*)|*.*"
            };
            var result = dialog.ShowDialog();
            if (result == true)
            {
                string? fileName = dialog.FileName;
                if (!string.IsNullOrEmpty(fileName))
                {
                    File.WriteAllText(fileName, Code);
                }
            }
        }
        catch (Exception ex)
        {
            Output = $"Ошибка сохранения: {ex.Message}";
        }
    }

    private void ToggleTheme()
    {
        IsDarkTheme = !IsDarkTheme;
        var uri = IsDarkTheme
            ? new Uri("Themes/DarkTheme.xaml", UriKind.Relative)
            : new Uri("Themes/LightTheme.xaml", UriKind.Relative);
        var dict = new ResourceDictionary { Source = uri };
        Application.Current.Resources.MergedDictionaries.Clear();
        Application.Current.Resources.MergedDictionaries.Add(dict);
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    protected void OnPropertyChanged([CallerMemberName] string? name = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}

public class Variable
{
    public string Name { get; set; } = "";
    public string Value { get; set; } = "";
}

public class FunctionInfo
{
    public string Name { get; set; } = "";
}