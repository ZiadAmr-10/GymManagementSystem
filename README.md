# 🏋️ Power Fitness – Gym Management System
A comprehensive gym management web application built with **ASP.NET Core MVC and .NET 9**, designed to manage members, trainers, membership plans, sessions, bookings, and attendance through a clean and maintainable architecture.

![.NET](https://img.shields.io/badge/.NET-9.0-512BD4?logo=dotnet)
![C#](https://img.shields.io/badge/Language-C%23-239120?logo=csharp)
![ASP.NET Core](https://img.shields.io/badge/ASP.NET_Core-MVC-512BD4?logo=dotnet)
![EF Core](https://img.shields.io/badge/EF_Core-9.0-512BD4)
![SQL Server](https://img.shields.io/badge/Database-SQL_Server-CC2927?logo=microsoftsqlserver)
![Bootstrap](https://img.shields.io/badge/Frontend-Bootstrap-7952B3?logo=bootstrap)

**Features · Architecture · Business Rules · Tech Stack · Getting Started · Roadmap**
## 📖 Overview

**Power Fitness** is a gym management system that provides a centralized platform for handling daily gym operations.

The application allows administrators to manage members and trainers, create membership plans, assign memberships, schedule training sessions, organize member bookings, and track attendance.

The project focuses on applying practical software engineering concepts through a **3-Tier Architecture**, separating presentation, business logic, and data access responsibilities.

It also uses established development patterns and tools such as Generic Repository, Unit of Work, Dependency Injection, AutoMapper, FluentValidation, and a unified Result Pattern.

## ✨ Features
### 🧩 Core Modules

| Module | Description |
|---|---|
| 🔐 **Authentication** | User authentication using ASP.NET Core Identity, login, logout, and access-denied handling. |
| 👥 **Members** | Manage gym members with profile information and profile photo upload. |
| 🧑‍🏫 **Trainers** | Manage trainers and their specialties. |
| 💳 **Membership Plans** | Manage available plans, activate or deactivate plans, and control plan availability. |
| 🎫 **Memberships** | Assign plans to members, calculate membership dates, and manage active memberships. |
| 📅 **Sessions** | Create and manage training sessions, including trainers, categories, capacity, and scheduling. |
| 🗓️ **Bookings** | Book members into sessions, check available slots, and cancel eligible bookings. |
| ✅ **Attendance** | Track member attendance for completed sessions. |
| 📊 **Analytics Dashboard** | Display dynamic statistics about members, trainers, and sessions. |
| 🌱 **Data Seeding** | Initialize plan data from JSON files and seed initial Identity roles and users. |

### ⚙️ Technical Highlights

- 🏗️ **3-Tier Architecture** – Clear separation between Presentation, Business Logic, and Data Access layers.
- 🗂️ **Generic Repository** – Reusable data access operations across entities.
- 🔄 **Unit of Work** – Coordinates database operations and commits changes through a centralized SaveChanges operation.
- 🛡️ **ASP.NET Core Identity** – Authentication, user management, roles, and cookie configuration.
- ✅ **FluentValidation** – Centralized validation rules for ViewModels.
- 🔁 **AutoMapper** – Handles mapping between entities and ViewModels.
- 📦 **Result Pattern** – Consistent handling of successful operations and different failure scenarios.
- 🖼️ **File Upload Service** – Handles member profile photo upload, retrieval, and deletion.
- 📊 **Dynamic Analytics** – Retrieves dashboard statistics directly from the database.
- 🔌 **Dependency Injection** – Registers application services and dependencies.
---

## 🏗️ Architecture

The application follows a **3-Tier Architecture**, where each layer has a specific responsibility.

| Layer | Project | Responsibility |
|---|---|---|
| 🎨 Presentation Layer | `GymManagementSystem.PL` | Controllers, Razor Views, application configuration, and user interface. |
| 🧠 Business Logic Layer | `GymManagementSystem.BLL` | Services, interfaces, business rules, ViewModels, validation, and mapping. |
| 💾 Data Access Layer | `GymManagementSystem.DAL` | Entities, DbContext, configurations, repositories, Unit of Work, migrations, and data seeding. |

### 🔄 Application Flow
```mermaid
flowchart TD
    A["👤 User"] --> B["🎨 Presentation Layer (PL)"]
    B --> C["🧠 Business Logic Layer (BLL)"]
    C --> D["💾 Data Access Layer (DAL)"]
    D --> E[("🗄️ SQL Server Database")]
    E --> D
    D --> C
    C --> B
    B --> A

    style A fill:#070093,color:#fff
    style B fill:#e8e7ff,color:#070093
    style C fill:#e8e7ff,color:#070093
    style D fill:#e8e7ff,color:#070093
    style E fill:#070093,color:#fff
```
Each layer communicates through defined responsibilities, keeping the Presentation Layer independent of direct Data Access Layer operations.

### 🧱 Design Patterns & Principles
| Pattern / Principle | Usage |
|---|---|
| 3-Tier Architecture | Separates application responsibilities. |
| Repository Pattern | Encapsulates database access logic. |
| Generic Repository | Provides reusable CRUD and query operations. |
| Unit of Work | Coordinates repository operations and database commits. |
| Dependency Injection | Manages service and repository dependencies. |
| Result Pattern | Standardizes operation results and error handling. |
| DTO / ViewModel Pattern | Separates UI data from database entities. |
---

## 📏 Business Rules
The application enforces business rules through the Business Logic Layer to maintain data consistency and prevent invalid operations.

| Area | Business Rules |
|---|---|
| **Members** | Member information is validated before creating or updating records. |
| **Member Photos** | Profile photos are validated by file size, extension, and content type. |
| **Plans** | Plans can be activated or deactivated instead of being hard-deleted. |
| **Memberships** | A member can have only one active membership at a time. Only active plans can be assigned. |
| **Sessions** | End date must be after start date. Capacity is limited to 1–25 members. |
| **Bookings** | Only upcoming sessions can be booked. Members need an active membership and cannot book the same session twice. |
| **Booking Capacity** | Bookings cannot exceed the session capacity. |
| **Booking Cancellation** | Bookings can only be cancelled before the session starts. |
| **Attendance** | Attendance is recorded for completed sessions. |
---

## 🛠️ Tech Stack
| Category | Technology |
|---|---|
| Framework | ASP.NET Core MVC – .NET 9 |
| Language | C# |
| ORM | Entity Framework Core 9 |
| Database | Microsoft SQL Server |
| Authentication | ASP.NET Core Identity |
| Validation | FluentValidation |
| Mapping | AutoMapper |
| Logging | ILooger |
| Dependency Injection | Microsoft Dependency Injection / Scrutor |
| Frontend | Razor Views, HTML, CSS, JavaScript |
| UI Framework | Bootstrap 5 |
| Development Tools | Visual Studio, SQL Server Management Studio, Git & GitHub |

## 📁 Project Structure
GymManagementSystem/
│
├── GymManagementSystem.PL/
│   ├── Controllers/
│   ├── Views/
│   ├── wwwroot/
│   │   └── SeedData/
│   │       └── PlanModel/
│   ├── Extensions/
│   ├── Program.cs
│   └── appsettings.json
│
├── GymManagementSystem.BLL/
│   ├── Services/
│   │   ├── Members/
│   │   ├── Trainers/
│   │   ├── Plans/
│   │   ├── Memberships/
│   │   ├── Sessions/
│   │   ├── Booking/
│   │   ├── Analytics/
│   │   ├── Attachment/
│   │   └── Account/
│   ├── ViewModels/
│   ├── Validators/
│   ├── Mapping/
│   └── Common/
│       └── Result/
│
├── GymManagementSystem.DAL/
│   ├── Entities/
│   ├── Data/
│   │   ├── Configurations/
│   │   ├── Migrations/
│   │   └── Seeding/
│   ├── Repositories/
│   ├── UnitOfWork/
│   └── GymDbContext.cs
│
├── GymManagementSystem.slnx
└── README.md

*The structure above presents the main project organization.*

## 🚀 Getting Started
### Prerequisites
- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- Microsoft SQL Server
- [Visual Studio 2022](https://visualstudio.microsoft.com/) or another compatible IDE
- SQL Server Management Studio (SSMS)

### Installation
**1. Clone the repository**
```bash
git clone https://github.com/ZiadAmr-10/GymManagementSystem.git
cd GymManagementSystem
```
**2. Configure the database connection**
Open `appsettings.json` in the Presentation Layer and configure your SQL Server connection string:

{
  "ConnectionStrings": {
    "DefaultConnection": "YOUR_SQL_SERVER_CONNECTION_STRING"
  }
}
```
**3. Configure the startup project**
Set `GymManagementSystem.PL` as the startup project in Visual Studio.

**4. Apply database migrations**
Make sure the database migrations are applied before running the application, if they are not already handled by the startup configuration.

**5. Run the application**
Run the project using Visual Studio or:

dotnet run --project GymManagementSystem.PL

---
## 📊 Dashboard Analytics
The dashboard provides dynamic statistics retrieved from the database:
- 👥 Total Members
- 💚 Active Members
- 🧑‍🏫 Total Trainers
- 📅 Upcoming Sessions
- 🔄 Ongoing Sessions
- ✅ Completed Sessions

Statistics are calculated through the Business Logic Layer and displayed in the Presentation Layer.
---

## 🖼️ Screenshots
Screenshots of the application will be added here.
| Dashboard | Members |
|---|---|
| *Coming Soon* | *Coming Soon* |
| Sessions | Memberships |
|---|---|
| *Coming Soon* | *Coming Soon* |
---
## 🗺️ Roadmap
- [x] 3-Tier Architecture
- [x] Generic Repository & Unit of Work
- [x] Members Management
- [x] Member Profile Photo Upload
- [x] Trainers Management
- [x] Membership Plans
- [x] Membership Management
- [x] Sessions Management
- [x] Booking & Attendance
- [x] Dynamic Dashboard Analytics
- [x] JSON-Based Plan Seeding
- [x] ASP.NET Core Identity Authentication
- [x] Initial Identity Roles & Users Seeding
## 👨‍💻 Author
**Ziad Amr**
GitHub: [@ZiadAmr-10](https://github.com/ZiadAmr-10)

---

⭐ If you find this project interesting, consider giving it a star!
