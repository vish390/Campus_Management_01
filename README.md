# 🏫 Campus Management System

A full-featured **ASP.NET Core MVC** web application for managing campus operations — students, courses, staff, attendance, and more — with secure Identity-based authentication and role-based access control.

---

## 📋 Table of Contents

- [Overview](#overview)
- [Tech Stack](#tech-stack)
- [Features](#features)
- [Architecture](#architecture)
- [Project Structure](#project-structure)
- [Getting Started](#getting-started)
- [Database Setup](#database-setup)
- [Roles & Access Control](#roles--access-control)
- [API Endpoints](#api-endpoints)
- [Screenshots](#screenshots)

---

## Overview

Campus Management System (CMS) is a comprehensive web-based platform built with **ASP.NET Core MVC** and **C#**. It provides a centralized system for educational institutions to manage day-to-day operations including student enrollment, course management, staff records, and attendance tracking — all through a clean, responsive Razor UI.

**Core Highlights:**
- Secure login & registration using **ASP.NET Core Identity**
- Role-based access: `Admin`, `Staff`, `Student`
- Full **CRUD operations** for all modules
- **RESTful APIs** for data interaction
- **Entity Framework Core** with SQL Server
- Responsive UI with **Bootstrap**

---

## Tech Stack

| Layer | Technology |
|-------|-----------|
| Framework | ASP.NET Core MVC (.NET 8) |
| Language | C# |
| Frontend | Razor Pages + Bootstrap 5 |
| Authentication | ASP.NET Core Identity |
| ORM | Entity Framework Core |
| Database | SQL Server |
| Architecture | MVC (Model-View-Controller) |
| Validation | Data Annotations + FluentValidation |
| API Style | RESTful |

---

## Features

### 👨‍🎓 Student Management
- Add, edit, view, delete student records
- Student enrollment into courses
- View attendance history

### 📚 Course Management
- Create and manage courses
- Assign courses to departments
- Enroll/remove students from courses

### 👩‍🏫 Staff Management
- Add and manage staff/faculty records
- Assign staff to courses and departments
- Role assignment (Admin / Staff)

### 📅 Attendance Management
- Mark daily attendance per course
- View attendance reports by student / course / date
- Attendance percentage tracking

### 🔐 Authentication & Authorization
- Secure registration and login via ASP.NET Core Identity
- Role-based access control (`Admin`, `Staff`, `Student`)
- Password hashing, session management

### 🌐 RESTful APIs
- API endpoints for all major modules
- JSON responses for integration-ready data access

---

## Architecture

```
┌─────────────────────────────────────────────────┐
│                   Browser / Client              │
│              Razor Views + Bootstrap UI         │
└──────────────────────┬──────────────────────────┘
                       │ HTTP Request
┌──────────────────────▼──────────────────────────┐
│                  Controller Layer               │
│   StudentController  │  CourseController        │
│   StaffController    │  AttendanceController    │
│   AccountController  │  API Controllers         │
└──────────────────────┬──────────────────────────┘
                       │
┌──────────────────────▼──────────────────────────┐
│                  Service Layer                  │
│   IStudentService  │  ICourseService            │
│   IStaffService    │  IAttendanceService        │
└──────────────────────┬──────────────────────────┘
                       │
┌──────────────────────▼──────────────────────────┐
│               Repository Layer                  │
│         Generic Repository Pattern             │
│         Entity Framework Core + LINQ           │
└──────────────────────┬──────────────────────────┘
                       │
┌──────────────────────▼──────────────────────────┐
│              SQL Server Database                │
│  Students │ Courses │ Staff │ Attendance        │
│  AspNetUsers │ AspNetRoles (Identity tables)    │
└─────────────────────────────────────────────────┘
```

---

## Project Structure

```
CampusManagementSystem/
│
├── Controllers/
│   ├── StudentController.cs         ← CRUD for students
│   ├── CourseController.cs          ← CRUD for courses
│   ├── StaffController.cs           ← CRUD for staff
│   ├── AttendanceController.cs      ← Mark & view attendance
│   ├── AccountController.cs         ← Login, Register, Logout
│   └── API/
│       ├── StudentApiController.cs
│       ├── CourseApiController.cs
│       └── AttendanceApiController.cs
│
├── Models/
│   ├── Student.cs
│   ├── Course.cs
│   ├── Staff.cs
│   ├── Attendance.cs
│   ├── Department.cs
│   └── ViewModels/
│       ├── StudentViewModel.cs
│       ├── LoginViewModel.cs
│       └── RegisterViewModel.cs
│
├── Services/
│   ├── IStudentService.cs
│   ├── StudentService.cs
│   ├── ICourseService.cs
│   ├── CourseService.cs
│   ├── IAttendanceService.cs
│   └── AttendanceService.cs
│
├── Repositories/
│   ├── IGenericRepository.cs
│   ├── GenericRepository.cs
│   └── UnitOfWork.cs
│
├── Data/
│   ├── ApplicationDbContext.cs      ← EF Core DbContext
│   └── Migrations/                  ← EF Core migrations
│
├── Views/
│   ├── Student/
│   │   ├── Index.cshtml
│   │   ├── Create.cshtml
│   │   ├── Edit.cshtml
│   │   └── Details.cshtml
│   ├── Course/
│   ├── Staff/
│   ├── Attendance/
│   ├── Account/
│   │   ├── Login.cshtml
│   │   └── Register.cshtml
│   └── Shared/
│       ├── _Layout.cshtml           ← Main layout with navbar
│       └── _ValidationScripts.cshtml
│
├── wwwroot/
│   ├── css/
│   ├── js/
│   └── lib/                         ← Bootstrap, jQuery
│
├── appsettings.json                 ← DB connection string, Identity config
└── Program.cs                       ← App startup, DI, middleware pipeline
```

---

## Getting Started

### Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download)
- SQL Server (local or [Docker](https://hub.docker.com/_/microsoft-mssql-server))
- Visual Studio 2022 or VS Code

### 1. Clone the Repository

```bash
git clone https://github.com/vish390/Campus_Management_System.git
cd Campus_Management_System
```

### 2. Configure Connection String

Update `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=CampusDB;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

### 3. Apply Database Migrations

```bash
dotnet ef database update
```

This will create the database with all tables including ASP.NET Identity tables.

### 4. Run the Application

```bash
dotnet restore
dotnet run
```

App will be available at: `https://localhost:5001`

### 5. Default Admin Login

```
Email:    admin@campus.com
Password: Admin@123
```

> ℹ️ Seed data is added automatically on first run via `DbInitializer`.

---

## Database Setup

EF Core Migrations handle the schema automatically. Key tables created:

| Table | Description |
|-------|-------------|
| `Students` | Student records with enrollment info |
| `Courses` | Course details and department mapping |
| `Staff` | Faculty and staff records |
| `Attendance` | Daily attendance per student per course |
| `Departments` | Department master data |
| `Enrollments` | Student-Course mapping |
| `AspNetUsers` | Identity users |
| `AspNetRoles` | Roles: Admin, Staff, Student |
| `AspNetUserRoles` | User-Role mapping |

---

## Roles & Access Control

| Feature | Admin | Staff | Student |
|---------|-------|-------|---------|
| Manage Students | ✅ Full CRUD | ✅ View Only | ✅ Own Profile |
| Manage Courses | ✅ Full CRUD | ✅ View | ✅ View Enrolled |
| Manage Staff | ✅ Full CRUD | ✅ Own Profile | ❌ |
| Mark Attendance | ✅ | ✅ | ❌ |
| View Attendance | ✅ All | ✅ Own Courses | ✅ Own Only |
| Role Management | ✅ | ❌ | ❌ |

---

## API Endpoints

### Students

| Method | Endpoint | Description |
|--------|----------|-------------|
| `GET` | `/api/students` | Get all students |
| `GET` | `/api/students/{id}` | Get student by ID |
| `POST` | `/api/students` | Create new student |
| `PUT` | `/api/students/{id}` | Update student |
| `DELETE` | `/api/students/{id}` | Delete student |

### Courses

| Method | Endpoint | Description |
|--------|----------|-------------|
| `GET` | `/api/courses` | Get all courses |
| `GET` | `/api/courses/{id}` | Get course by ID |
| `POST` | `/api/courses` | Create new course |
| `PUT` | `/api/courses/{id}` | Update course |
| `DELETE` | `/api/courses/{id}` | Delete course |

### Attendance

| Method | Endpoint | Description |
|--------|----------|-------------|
| `GET` | `/api/attendance/{studentId}` | Get attendance by student |
| `POST` | `/api/attendance` | Mark attendance |
| `GET` | `/api/attendance/report/{courseId}` | Attendance report by course |

---

## Screenshots

> _Add screenshots of your running application here_

| Page | Description |
|------|-------------|
| `Dashboard` | Admin overview with stats |
| `Student List` | All students with search & filter |
| `Attendance` | Mark and view attendance |
| `Login Page` | Secure Identity login |

---

## 📄 License

This project was developed as an academic/portfolio project using ASP.NET Core MVC and C#.
