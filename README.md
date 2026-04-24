# 📚 Digital Library Management System

A full-stack web application for managing library materials, built with ASP.NET Core. It supports cataloging, user authentication, loans, reservations, image uploads, and material reviews.

---

## 🗂️ Table of Contents

- [Overview](#overview)
- [Tech Stack](#tech-stack)
- [Project Structure](#project-structure)
- [Features](#features)
- [Prerequisites](#prerequisites)
- [Database Setup](#database-setup)
- [Configuration](#configuration)
- [Running the Application](#running-the-application)
- [Default Ports](#default-ports)
- [Architecture](#architecture)

---

## Overview

This system allows library staff (administrators) and registered users to manage the full lifecycle of library materials — from cataloging and image management to borrowing, reservations, and reviews. It is composed of two independent projects that communicate via REST API.

---

## Tech Stack

| Layer        | Technology                                      |
|--------------|-------------------------------------------------|
| Backend API  | ASP.NET Core 10.0, Dapper, SQL Server (LocalDB) |
| Frontend     | ASP.NET Core MVC, Razor Views, Bootstrap 5      |
| Auth         | Session-based authentication, BCrypt.Net-Next   |
| Email        | MailKit (Gmail SMTP)                            |
| API Docs     | Swagger / OpenAPI (Swashbuckle)                 |
| Database     | SQL Server LocalDB, Stored Procedures           |

---

## Project Structure

```
Proyecto_PrograAvanzadaWeb/
├── API_Proyecto_PrograAvanzadaWeb/
│   └── API_Proyecto_PrograAvanzadaWeb/
│       ├── Controllers/          # 7 API controllers
│       ├── Repositories/         # 10 data access repositories
│       ├── Services/             # AuthService, EmailService
│       ├── Models/               # Domain models
│       ├── DTOs/                 # 11 Data Transfer Objects
│       ├── Helpers/              # PasswordHelper
│       └── Program.cs
├── Proyecto_PrograAvanzadaWeb/
│   ├── Controllers/              # 7 MVC controllers
│   ├── Services/                 # HTTP client services (consume API)
│   ├── Models/                   # 20 ViewModels
│   ├── Views/                    # Razor templates by feature
│   │   ├── Catalogo/
│   │   ├── Prestamos/
│   │   ├── Reserva/
│   │   ├── Resena/
│   │   ├── Usuario/
│   │   └── Shared/
│   ├── Filters/                  # SessionAuthorizeAttribute
│   └── wwwroot/                  # Static assets
├── DB.sql
├── Tablas_inserts_SPs_catálogo.sql
├── Prestamos Inserts y Procedimientos.sql
├── Reserva.sql
├── Imagen.sql
├── Resena.sql
├── Procedimientos Devolcion Prestamos.sql
└── Manejo Errores.sql
```

---

## Features

### 👤 User Management
- Register and log in with session-based authentication
- Password recovery via email token (Gmail SMTP)
- Change password
- Role-based access control: **Administrator** and **User**

### 📖 Material Catalog
- Browse materials with filtering by state and category
- View material details (title, author, description, availability)
- Admin: register new materials with code, title, and quantity
- Admin: edit material information
- Material states: Available, In Use, Damaged, Lost, Borrowed

### 📦 Loans / Borrowing
- Users request loans for available materials
- Admin approves and manages loan requests
- Tracks loan and due dates
- Handles returns with state transitions
- Blocks new loans if the user has overdue items

### 🔖 Reservations
- Users can reserve materials that are currently on loan
- State management: Reserved, Fulfilled, Cancelled
- Email notifications on reservation status changes

### 🖼️ Image Management
- Upload and manage material cover images
- Local file storage (configurable path)
- File size limit: 50 MB

### ⭐ Reviews & Ratings
- Users can leave reviews for materials
- Admin moderation of reviews

---

## Prerequisites

- [.NET SDK 10.0](https://dotnet.microsoft.com/download)
- [SQL Server / LocalDB](https://learn.microsoft.com/en-us/sql/database-engine/configure-windows/sql-server-express-localdb)
- A Gmail account with an [App Password](https://support.google.com/accounts/answer/185833) enabled

---

## Database Setup

Run the SQL scripts in the following order against your SQL Server LocalDB instance:

1. `DB.sql` — Base schema (states, roles, users, password recovery)
2. `Tablas_inserts_SPs_catálogo.sql` — Catalog, categories, authors, stored procedures
3. `Prestamos Inserts y Procedimientos.sql` — Loan management tables and stored procedures
4. `Reserva.sql` — Reservation tables
5. `Imagen.sql` — Image management tables
6. `Resena.sql` — Review and rating tables
7. `Procedimientos Devolcion Prestamos.sql` — Return procedures
8. `Manejo Errores.sql` — Error handling setup

---

## Configuration

Edit `API_Proyecto_PrograAvanzadaWeb/appsettings.json` with your own values:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=Proyecto_PrograAvanzadaWeb;Trusted_Connection=True;"
  },
  "EmailSettings": {
    "Host": "smtp.gmail.com",
    "Port": 587,
    "SenderEmail": "your-email@gmail.com",
    "AppPassword": "your-app-password"
  },
  "ImageStorage": {
    "Path": "C:\\BibliotecaImagenes\\Materiales"
  }
}
```

> ⚠️ **Never commit real credentials to source control.** Use environment variables or a secrets manager for production.

---

## Running the Application

Both projects must run simultaneously in separate terminals.

**1. Start the API backend (port 7115):**
```bash
cd API_Proyecto_PrograAvanzadaWeb/API_Proyecto_PrograAvanzadaWeb
dotnet run
```

**2. Start the MVC frontend (port 7050):**
```bash
cd Proyecto_PrograAvanzadaWeb/Proyecto_PrograAvanzadaWeb
dotnet run
```

Then open your browser at: [https://localhost:7050](https://localhost:7050)

---

## Default Ports

| Project         | URL                      |
|-----------------|--------------------------|
| MVC Frontend    | https://localhost:7050   |
| REST API        | https://localhost:7115   |

---

## Architecture

The application follows a **layered, two-project architecture**:

```
Browser
  └── MVC Frontend (Razor + Bootstrap)
        └── HTTP Client Services
              └── REST API (ASP.NET Core)
                    └── Repository Layer (Dapper)
                          └── SQL Server (Stored Procedures)
```

- **Repository Pattern** — all database access is isolated in repository classes using Dapper.
- **Service Layer** — the MVC project consumes the API via typed HTTP clients, keeping business logic out of controllers.
- **Session Auth** — user authentication state is stored server-side using ASP.NET Core Session middleware, enforced by `SessionAuthorizeAttribute`.
- **Stored Procedures** — complex business operations (loans, returns, reservations) are handled at the database level for consistency and performance.
