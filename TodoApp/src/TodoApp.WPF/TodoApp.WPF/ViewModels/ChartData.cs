using CommunityToolkit.Mvvm.ComponentModel;

namespace TodoApp.WPF.ViewModels;

public class ChartData : ObservableObject
{
    private string _label = string.Empty;
    private int _value;
    private double _percentage;
    private string _color = "#0078D4";

    public string Label
    {
        get => _label;
        set => SetProperty(ref _label, value);
    }

    public int Value
    {
        get => _value;
        set => SetProperty(ref _value, value);
    }

    public double Percentage
    {
        get => _percentage;
        set => SetProperty(ref _percentage, value);
    }

    public string Color
    {
        get => _color;
        set => SetProperty(ref _color, value);
    }

    public ChartData() { }

    public ChartData(string label, int value, string color)
    {
        Label = label;
        Value = value;
        Color = color;
    }

    public ChartData(string label, int value, double percentage, string color)
    {
        Label = label;
        Value = value;
        Percentage = percentage;
        Color = color;
    }
}