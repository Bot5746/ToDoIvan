using Microsoft.Maui.Controls;
using ToDoIvan.Models;
using ToDoIvan.Services;

namespace ToDoIvan;

public partial class ToDoPage : ContentPage
{
    private readonly ToDoService _todo;

    public ToDoPage()
    {
        InitializeComponent();
        _todo = App.Services.GetService<ToDoService>()!;
        BindingContext = _todo;
    }

    private void OnAddClicked(object sender, EventArgs e)
    {
        _todo.AddTask(NewTaskEntry.Text ?? string.Empty);
        NewTaskEntry.Text = string.Empty;
    }

    private void DeleteClicked(object sender, EventArgs e)
    {
        if (sender is Button button && button.BindingContext is ToDoItem item)
        {
            _todo.RemoveTask(item);
        }
    }
}
