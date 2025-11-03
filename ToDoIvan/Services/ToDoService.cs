using System.Collections.ObjectModel;
using ToDoIvan.Models;

namespace ToDoIvan.Services;

public class ToDoService
{
    public ObservableCollection<ToDoItem> Tasks { get; set; } = new();

    public void AddTask(string text)
    {
        if (!string.IsNullOrWhiteSpace(text))
            Tasks.Add(new ToDoItem { Text = text });
    }

    public void RemoveTask(ToDoItem item)
    {
        if (item != null)
            Tasks.Remove(item);
    }
}
