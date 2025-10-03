📝 ElkoodTask – Daily Task Management API
📌 Overview

ElkoodTask is a Clean Architecture ASP.NET Core Web API for managing daily tasks with role-based authorization.
It supports:

✅ JWT Authentication & Authorization

✅ Owner & Guest roles

✅ Task CRUD operations (Create, Read, Update, Delete)

✅ Filtering, Searching & Pagination

✅ Entity Framework Core with SQL Server

✅ Unit & Integration Tests

✅ Database Seeding (default users, roles, statuses, etc.)

✅ Swagger API documentation

🏗️ Architecture & Design Decisions

This project follows Clean Architecture principles:

Domain → Entities, core logic, repository interfaces

Application → CQRS (Commands & Queries with MediatR), Validation, DTOs, Result pattern

Infrastructure → EF Core Repositories, Configurations, DbContext

Presentation → Controllers, Middlewares, Authorization Policies

WebAPI → DI, Authentication, Swagger, Docker

✅ Result Pattern

All API responses are wrapped in a Result<T> object with:

Success → whether the operation was successful

Message → human-readable message

Data → returned data (if any)

This ensures consistent and predictable API responses.

✅ Repository Pattern

All database access goes through Repository Interfaces in Domain.IRepositories.

Infrastructure layer implements them using EF Core.

Keeps the application persistence-agnostic and easier to test.

❌ No Mapper Library (e.g., AutoMapper)

Unlike many projects, this API does not use AutoMapper.
Reasoning:

Simple DTO ↔ Entity conversions do not justify an extra abstraction.

AutoMapper can introduce hidden performance issues and debugging complexity.

Manual mapping ensures clarity, control, and maintainability.

⚙️ Setup & Run
1️⃣ Prerequisites

.NET 8 SDK

Docker
 & Docker Compose

SQL Server
 (runs in container)

2️⃣ Run with Docker

	docker-compose up --build


This will spin up:

elkoodtask-api → Web API on https://localhost:5001

elkoodtask-db → SQL Server

3️⃣ Run Locally

Update appsettings.json connection string:

	"ConnectionStrings": {
	"DefaultConnection": "Server=localhost;Database=ElkoodTaskDb;User Id=sa;Password=123qwe!@#;TrustServerCertificate=True;"
	}


Run migrations & update database:

	dotnet ef database update --project Infrastructure --startup-project WebAPI


Run API:

	dotnet run --project WebAPI

🔑 Authentication & Roles

API uses JWT Bearer Tokens.

After login, copy the token and authorize via Swagger (Authorize button).

Roles:

Owner → can create, update, delete their own tasks.

Guest → can only view tasks.

Default Seeded Users:
Role	Email	Password
Owner	lina.yousef@example.com
	password123

📚 API Documentation

Swagger UI is available at:

https://localhost:5001/swagger


Key Endpoints:

POST /api/auth/login → Login & get JWT token

GET /api/daily-task/get-all?page=1&pageSize=10 → Get paginated tasks

POST /api/daily-task/create → Create task (Owner only)

POST /api/daily-task/update → Update task (Owner only)

DELETE /api/daily-task/delete → Delete task (Owner only)

POST /api/daily-task/filter → Filter tasks by categories / name

🌱 Database Seeding

On startup, the following data is seeded:

Roles → Owner, Guest

Users → One Owner & one Guest with hashed passwords

Categories → Example categories (Work, Study, Health, etc.)

Priorities → Low, Medium, High

Statuses → Pending, InProgress, Completed

🧪 Running Tests
Unit Tests
dotnet test Tests/UnitTests

Integration Tests
dotnet test Tests/IntegrationTests


Integration tests use EF Core InMemory provider and test API endpoints with WebApplicationFactory.

🚀 Technologies Used

ASP.NET Core 8 Web API

Entity Framework Core (SQL Server)

MediatR (CQRS)

FluentValidation

JWT Authentication

Swagger / OpenAPI

xUnit, FluentAssertions (Testing)

Docker & Docker Compose

👨‍💻 Author
Ahmad Ramez Ali

	ahmad.ramez.ali@gmail.com