using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Collections.Generic;

namespace TodoApp.WPF;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    private class StyleOption
    {
        public string? Name { get; set; }
        public string? Icon { get; set; }
        public string? TemplateKey { get; set; }
    }

    public MainWindow()
    {
        InitializeComponent();
        InitializeStyleComboBox();
    }

    private void InitializeStyleComboBox()
    {
        var styleOptions = new List<StyleOption>
        {
            new StyleOption { Name = "卡片风格", Icon = "\uE8A2", TemplateKey = "TodoCardTemplate" },
            new StyleOption { Name = "简约列表", Icon = "\uE8C7", TemplateKey = "TodoListTemplate" },
            new StyleOption { Name = "时间线", Icon = "\uE121", TemplateKey = "TodoTimelineTemplate" },
            new StyleOption { Name = "突出显示", Icon = "\uE734", TemplateKey = "TodoHighlightTemplate" }
        };

        StyleComboBox.ItemsSource = styleOptions;
        StyleComboBox.SelectedIndex = 0;
    }

    private void StyleComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (StyleComboBox.SelectedItem is StyleOption selectedStyle && TodoListBox != null)
        {
            var template = Resources[selectedStyle.TemplateKey] as DataTemplate;
            if (template != null)
            {
                TodoListBox.ItemTemplate = template;
            }
        }
    }
}