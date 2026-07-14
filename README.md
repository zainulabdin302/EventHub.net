# EventHub — .NET 8 MVC

> A full-stack event management platform built with **ASP.NET Core 8 MVC**, **Entity Framework Core**, and **SQLite**. Featuring cookie-based authentication, role-based access, and a premium dark emerald UI.

---

## 📋 Table of Contents

- [Overview](#overview)
- [Tech Stack](#tech-stack)
- [Project Structure](#project-structure)
- [Prerequisites](#prerequisites)
- [Getting Started](#getting-started)
- [Database](#database)
- [Authentication](#authentication)
- [Controllers & Routes](#controllers--routes)
- [Models](#models)
- [ViewModels](#viewmodels)
- [Configuration](#configuration)
- [Running the App](#running-the-app)
- [EF Core Migrations](#ef-core-migrations)

---

## Overview

EventHub is a full-stack event management web application that allows users to:

- **Register / Log in** securely (BCrypt password hashing)
- **Create, edit, and delete** their own events
- **Browse** all published events
- **View a personal dashboard** with event statistics
- **Send contact messages** to the platform administrators

This project is a complete backend migration from the original Next.js/Prisma stack to an ASP.NET Core 8 MVC architecture.

---

## Tech Stack

| Layer | Technology |
|---|---|
| Framework | ASP.NET Core 8 MVC |
| ORM | Entity Framework Core 8 |
| Database | SQLite (`eventhub.db`) |
| Auth | Cookie Authentication (ASP.NET Core) |
| Password Hashing | BCrypt.Net-Next 4.0.3 |
| Frontend | Razor Views, Bootstrap 5, Custom CSS |
| Session | ASP.NET Core Session Middleware |
| Runtime | .NET 8 |

---

## Project Structure

```
EventHub.MVC/
├── Controllers/
│   ├── AccountController.cs      # Register, Login, Logout
│   ├── ContactController.cs      # Contact form submission
│   ├── DashboardController.cs    # User dashboard & stats
│   ├── EventsController.cs       # CRUD for events
│   └── HomeController.cs         # Landing page
│
├── Models/
│   ├── AppDbContext.cs            # EF Core DbContext
│   ├── Event.cs                   # Event entity
│   ├── User.cs                    # User entity
│   ├── ContactMessage.cs          # Contact message entity
│   ├── ErrorViewModel.cs
│   └── ViewModels/
│       ├── EventViewModel.cs      # Create/Edit form VM
│       ├── LoginViewModel.cs      # Login form VM
│       ├── RegisterViewModel.cs   # Register form VM
│       └── ContactViewModel.cs    # Contact form VM
│
├── Views/
│   ├── Account/                   # Login, Register views
│   ├── Contact/                   # Contact page
│   ├── Dashboard/                 # User dashboard
│   ├── Events/                    # Event list, detail, form
│   ├── Home/                      # Index (landing page)
│   └── Shared/                    # _Layout, _ValidationScripts
│
├── Migrations/                    # EF Core migration files
├── wwwroot/                       # Static assets (CSS, JS, images)
├── appsettings.json               # App configuration
├── appsettings.Development.json   # Dev overrides
├── Program.cs                     # App entry point & DI setup
└── EventHub.MVC.csproj            # Project file
```

---

## Prerequisites

Before running this project, make sure you have the following installed:

- [**.NET 8 SDK**](https://dotnet.microsoft.com/download/dotnet/8.0)
- **EF Core CLI tools** (see below)

### Install .NET 8 SDK (Ubuntu/Linux)

```bash
# Via Snap
sudo snap install dotnet-sdk --classic --channel=8.0

# Or via APT
sudo apt install dotnet-host-8.0
```

### Install EF Core CLI Tools

```bash
dotnet tool install --global dotnet-ef
```

> Verify installation: `dotnet --version` should output `8.0.x`

---

## Getting Started

### 1. Clone & Navigate

```bash
git clone <your-repo-url>
cd EventHub.MVC
```

### 2. Restore NuGet Packages

```bash
dotnet restore
```

### 3. Apply Database Migrations

```bash
dotnet ef database update
```

This will automatically create `eventhub.db` (SQLite) in the project folder.

### 4. Run the Application

```bash
dotnet run
```

The app will be available at: **http://localhost:5000**

> On first startup, migrations are applied automatically via `db.Database.Migrate()` in `Program.cs`.

---

## Database

- **Engine**: SQLite
- **File**: `eventhub.db` (auto-created on first run)
- **Connection string** (in `appsettings.json`):

```json
"ConnectionStrings": {
  "DefaultConnection": "Data Source=eventhub.db"
}
```

### Tables

| Table | Description |
|---|---|
| `Users` | Registered user accounts |
| `Events` | Events created by users |
| `ContactMessages` | Messages submitted via Contact form |

### Relationships

- **User → Events**: One-to-Many (cascade delete)
- **User email**: Unique index enforced

---

## Authentication

Authentication is handled via **ASP.NET Core Cookie Authentication**.

| Setting | Value |
|---|---|
| Scheme | `Cookies` |
| Login Path | `/Account/Login` |
| Logout Path | `/Account/Logout` |
| Cookie Expiry | 7 days (sliding) |
| HttpOnly | ✅ Yes |
| Secure | Same as request |

Passwords are hashed using **BCrypt.Net-Next** before being stored. Plain-text passwords are never persisted.

```csharp
// Hashing on registration
BCrypt.Net.BCrypt.HashPassword(password);

// Verification on login
BCrypt.Net.BCrypt.Verify(plainPassword, storedHash);
```

---

## Controllers & Routes

| Controller | Route | Description |
|---|---|---|
| `HomeController` | `GET /` | Landing page |
| `AccountController` | `GET/POST /Account/Login` | User login |
| `AccountController` | `GET/POST /Account/Register` | User registration |
| `AccountController` | `POST /Account/Logout` | Log out |
| `EventsController` | `GET /Events` | Browse all events |
| `EventsController` | `GET /Events/Details/{id}` | Event detail view |
| `EventsController` | `GET/POST /Events/Create` | Create new event (auth required) |
| `EventsController` | `GET/POST /Events/Edit/{id}` | Edit event (owner only) |
| `EventsController` | `POST /Events/Delete/{id}` | Delete event (owner only) |
| `DashboardController` | `GET /Dashboard` | User dashboard (auth required) |
| `ContactController` | `GET/POST /Contact` | Contact form |

---

## Models

### `User`

```csharp
public string Id { get; set; }          // GUID (primary key)
public string Name { get; set; }
public string Email { get; set; }       // Unique
public string Password { get; set; }   // BCrypt hash
public string Role { get; set; }       // "user" | "admin"
public DateTime CreatedAt { get; set; }
public DateTime UpdatedAt { get; set; }
public ICollection<Event> Events { get; set; }
```

### `Event`

```csharp
public string Id { get; set; }          // GUID (primary key)
public string Title { get; set; }
public string Description { get; set; }
public DateTime Date { get; set; }
public string Location { get; set; }
public string Category { get; set; }   // e.g. "general", "tech", "music"
public string Status { get; set; }     // "upcoming" | "ongoing" | "past"
public string UserId { get; set; }     // Foreign key → User
public User? User { get; set; }
public DateTime CreatedAt { get; set; }
public DateTime UpdatedAt { get; set; }
```

### `ContactMessage`

Captures messages sent via the contact form, stored in the database for admin review.

---

## ViewModels

| ViewModel | Used In | Purpose |
|---|---|---|
| `LoginViewModel` | `AccountController` | Email + Password login form |
| `RegisterViewModel` | `AccountController` | Name, Email, Password registration |
| `EventViewModel` | `EventsController` | Create/Edit event form |
| `ContactViewModel` | `ContactController` | Contact form submission |

---

## Configuration

### `appsettings.json`

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=eventhub.db"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*",
  "Kestrel": {
    "Endpoints": {
      "Http": {
        "Url": "http://localhost:5000"
      }
    }
  }
}
```

### `appsettings.Development.json`

Used for local development overrides (e.g., verbose logging).

---

## Running the App

```bash
# Development (with hot-reload)
dotnet watch run

# Standard run
dotnet run

# Production publish
dotnet publish -c Release -o ./publish
```

App will be available at: `http://localhost:5000`

---

## EF Core Migrations

### Create a new migration

```bash
dotnet ef migrations add <MigrationName>
```

### Apply pending migrations

```bash
dotnet ef database update
```

### Rollback to a specific migration

```bash
dotnet ef database update <PreviousMigrationName>
```

### Remove the last migration (if not yet applied)

```bash
dotnet ef migrations remove
```

---

## NuGet Packages

| Package | Version | Purpose |
|---|---|---|
| `Microsoft.EntityFrameworkCore.Sqlite` | 8.0.8 | SQLite database provider |
| `Microsoft.EntityFrameworkCore.Design` | 8.0.8 | EF Core design-time tools |
| `Microsoft.EntityFrameworkCore.Tools` | 8.0.8 | CLI migration tools |
| `BCrypt.Net-Next` | 4.0.3 | Password hashing |

---

## License

This project is for educational/portfolio purposes.

---

## 🖥️ Running Locally

### ✅ Step-by-Step: Install .NET 8 SDK on Ubuntu 22.04

#### Step 1 — Add Microsoft package repo

```bash
wget https://packages.microsoft.com/config/ubuntu/22.04/packages-microsoft-prod.deb -O packages-microsoft-prod.deb
sudo dpkg -i packages-microsoft-prod.deb
rm packages-microsoft-prod.deb
```

#### Step 2 — Install .NET 8 SDK

```bash
sudo apt update
sudo apt install -y dotnet-sdk-8.0
```

#### Step 3 — Verify installation

```bash
dotnet --version
# Should output: 8.0.x
```

---

### 🚀 Run the Project

```bash
cd "EventHub.MVC"

# Install EF Core CLI tools (one-time)
dotnet tool install --global dotnet-ef

# Restore packages
dotnet restore

# Apply DB migrations
dotnet ef database update

# Run the app
dotnet run
```

Open your browser at: **http://localhost:5000**
