# TaskTrackerApi

This project is a Task Management microservice built with ASP.NET Core Web API.

## Features

- Abstract base class BaseTask
- Derived classes:
  - BugReportTask
  - FeatureRequestTask
- Encapsulation for Id and CreatedAt
- Delegate and event OnTaskCompleted
- LINQ filtering in TaskFilterService
- REST API with TasksController
- Dependency Injection with ITaskRepository
- In-memory repository
- Dockerfile with multi-stage build
- docker-compose support

## API Endpoints

GET /api/tasks  
Retrieve all tasks.

POST /api/tasks/bug  
Create a new bug report.

PUT /api/tasks/{id}/complete  
Mark task as completed.

## Block 3 answer

For integrating a future NotificationService that sends an email when a task is completed, an asynchronous integration pattern is preferable.

Using asynchronous messaging with a message broker such as RabbitMQ allows the Task Service to publish a "TaskCompleted" event without waiting for the NotificationService to respond. This improves scalability and reliability because email sending can be slow or temporarily unavailable.

If synchronous communication like HTTP/REST were used, the Task Service would depend directly on the NotificationService being available, which increases coupling between services and may slow down request processing.

Therefore, an asynchronous approach with RabbitMQ is more suitable for microservice communication.
