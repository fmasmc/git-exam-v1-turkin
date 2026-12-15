namespace ToDoApp;

public enum TaskPriority
{
    Low,
    Medium,
    High
}

public sealed class Task
{
    int Id { get; set; }
    string Title { get; set; }
    bool Done { get; set; }
    TaskPriority TaskPriority { get; set; }
}

public sealed class TaskManager
{
    public void AddTask(string title, TaskPriority priority)
    {
        
    }

    public void MarkDone(int id)
    {
        throw new ArgumentException();
    }
}