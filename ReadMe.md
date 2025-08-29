# Task API (ASP.NET Core Web API)

This is a simple **Task Management API** built with ASP.NET Core Web API.  
It demonstrates how to use controllers, routing, and basic CRUD operations (Create, Read, Update, Delete).

---

## 📌 Features
- Get all tasks
- Get a task by Id
- Add a new task
- Update an existing task
- Delete a task
- Proper responses (`Ok`, `NotFound`, `Conflict`, `CreatedAtAction`)

---

## 📂 Project Structure
MyApiApp/
├── Controllers/
│ └── TaskAssController.cs
├── Program.cs
└── README.md


# 1. Clone the project
git clone

# 2. Move into the project folder
cd myapiapp

# 3. Restore dependencies
dotnet restore

# 4. Build the project
dotnet build

# 5. Run the project
dotnet run

# 6. Open Swagger UI in your browser (replace port if different)
https://localhost:5001/swagger
