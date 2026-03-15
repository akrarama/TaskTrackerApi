using Microsoft.AspNetCore.Mvc;
using TaskTrackerApi.DTOs;
using TaskTrackerApi.Models;
using TaskTrackerApi.Repositories;
using TaskTrackerApi.Services;

namespace TaskTrackerApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TasksController : ControllerBase
{
    private readonly ITaskRepository _taskRepository;

    public TasksController(ITaskRepository taskRepository)
    {
        _taskRepository = taskRepository;
    }

    [HttpGet]
    public IActionResult GetAllTasks()
    {
        var tasks = _taskRepository.GetAll();

        var result = new
        {
            AllTasks = tasks,
            HighSeverityIncompleteBugs = TaskFilterService.GetHighSeverityIncompleteBugs(tasks),
            TotalEstimatedHoursForIncompleteFeatures = TaskFilterService.GetTotalEstimatedHoursForIncompleteFeatures(tasks)
        };

        return Ok(result);
    }

    [HttpPost("bug")]
    public IActionResult CreateBugReport([FromBody] CreateBugReportRequest request)
    {
        var bugTask = new BugReportTask(request.Title, request.SeverityLevel);
        _taskRepository.Add(bugTask);

        return CreatedAtAction(nameof(GetAllTasks), new { id = bugTask.Id }, bugTask);
    }

    [HttpPut("{id:guid}/complete")]
    public IActionResult CompleteTask(Guid id)
    {
        var success = _taskRepository.Complete(id);

        if (!success)
            return NotFound(new { Message = "Task not found" });

        return Ok(new { Message = "Task marked as completed" });
    }
}
