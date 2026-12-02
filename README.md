# TaskManagerApi

A lightweight, controller-based **ASP.NET Core Web API** (`.NET 10`) demonstrating clean Model–Service–Controller separation, RESTful CRUD endpoints, automatic model validation with `[ApiController]`, and interactive API documentation via Swagger UI.

## Project Structure

```text
TaskManagerApi/
├── Controllers/
│   └── TodoController.cs   # RESTful API controller ([ApiController], [Route("api/[controller]")])
├── Models/
│   └── TodoItem.cs         # Data model with DataAnnotations validation
├── Services/
│   └── TodoService.cs      # In-memory service layer (registered as Singleton)
├── Properties/
│   └── launchSettings.json
├── Program.cs              # DI container & Swagger middleware setup
└── TaskManagerApi.csproj
```

## Endpoints

| Method | Endpoint | Description | Status Codes |
| :--- | :--- | :--- | :--- |
| `GET` | `/api/Todo` | Get all tasks | `200 OK` |
| `GET` | `/api/Todo/{id}` | Get a task by ID | `200 OK`, `404 Not Found` |
| `POST` | `/api/Todo` | Create a new task | `201 Created`, `400 Bad Request` |
| `PUT` | `/api/Todo/{id}` | Update an existing task | `204 No Content`, `400 Bad Request`, `404 Not Found` |
| `DELETE` | `/api/Todo/{id}` | Delete a task by ID | `204 No Content`, `404 Not Found` |

## Run Locally

```bash
dotnet restore
dotnet run
```

Then open Swagger UI in your browser:
- `http://localhost:5150/swagger`
