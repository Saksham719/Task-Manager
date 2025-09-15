 # Task Manager (Week 1) — .NET 8 + React + SQLite

A simple Task Manager application to practice full-stack fundamentals: CRUD operations, filtering/searching tasks, status toggling, and building a clean modern UI.

# 📸 Screenshots

- list.png – Task list with filters/search
- create.png – Create form
- edit.png – Edit form
- filter.png – Filtering in action

# 🛠 Tech Stack

- Backend: ASP.NET Core 8, EF Core 8, SQLite
- Frontend: Vite + React 18, React Router, React Query, Axios, react-icons

# ✅ Features

- Create, edit, delete tasks
- Mark tasks as Todo / InProgress / Done
- Search and filter tasks by status, category, and keyword
- Sort tasks by due date, priority, or created date
- Responsive and modern UI with reusable components

# ⚙️ Prerequisites

- .NET 8 SDK
- Node.js 18+
-(Optional) Postman or curl for API testing

# 🚀 Setup & Run

- cd task-manager

# Step 1 — Backend Setup

# Navigate to the backend folder:
    - cd backend/TaskApi
    - Restore dependencies:
    - dotnet restore
    - Apply EF Core migrations (creates SQLite DB):
    - dotnet ef database update


# Run the API:

 - dotnet run


# The backend will start on:
# 👉 http://localhost:5237/api/tasks

# Step 2 — Frontend Setup

 - Open a new terminal and go to frontend:
 - cd frontend/taskmanager


# Install dependencies:

 - npm install

# Start the frontend:

 - npm run dev


# Open in browser:
# 👉 http://localhost:5173