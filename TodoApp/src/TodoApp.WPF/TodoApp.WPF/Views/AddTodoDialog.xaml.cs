using System.Windows;
using TodoApp.WPF.ViewModels;

namespace TodoApp.WPF.Views;

public partial class AddTodoDialog : Window
{
    public TodoItemViewModel ViewModel { get; }

    public AddTodoDialog(TodoItemViewModel viewModel)
    {
        InitializeComponent();
        ViewModel = viewModel;
        DataContext = ViewModel;
    }

    private void SaveButton_Click(object sender, RoutedEventArgs e)
    {
        // 验证必填字段
        if (string.IsNullOrWhiteSpace(ViewModel.Title))
        {
            MessageBox.Show("请输入标题", "验证错误", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        DialogResult = true;
        Close();
    }

    private void CancelButton_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
        Close();
    }
}