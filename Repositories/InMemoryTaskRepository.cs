using TaskTrackerApi.Models;

namespace TaskTrackerApi.Repositories;

public class InMemoryTaskRepository : ITaskRepository
{
    private readonly List<BaseTask> _tasks = new();

    public InMemoryTaskRepository()
    {
        var bug1 = new BugReportTask("Login button does not work", "High");
        var bug2 = new BugReportTask("Profile image is stretched", "Low");
        var feature1 = new FeatureRequestTask("Add dark mode", 10);
        var feature2 = new FeatureRequestTask("Export report to PDF", 6);

        bug1.OnTaskCompleted += task => Console.WriteLine($"Task completed: {task.Title}");
        bug2.OnTaskCompleted += task => Console.WriteLine($"Task completed: {task.Title}");
        feature1.OnTaskCompleted += task => Console.WriteLine($"Task completed: {task.Title}");
        feature2.OnTaskCompleted += task => Console.WriteLine($"Task completed: {task.Title}");

        _tasks.Add(bug1);
        _tasks.Add(bug2);
        _tasks.Add(feature1);
        _tasks.Add(feature2);
    }

    public IEnumerable<BaseTask> GetAll() => _tasks;

    public BaseTask? GetById(Guid id) => _tasks.FirstOrDefault(t => t.Id == id);

    public void Add(BaseTask task)
    {
        task.OnTaskCompleted += t => Console.WriteLine($"Task completed: {t.Title}");
        _tasks.Add(task);
    }

    public bool Complete(Guid id)
    {
        var task = GetById(id);
        if (task is null)
            return false;

        task.CompleteTask();
        return true;
    }
}
