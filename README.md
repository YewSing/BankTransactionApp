# 💸 Bank Transaction App (ASP.NET Core MVC + EF Core)

This is a self-learning project I built by following a [YouTube tutorial](https://www.youtube.com/watch?v=VYmsoCWjvM4) by the channel *CodeWithCal*. The project demonstrates how to create a full-stack .NET Core MVC application with **Entity Framework Core** for database access.

---

## 📚 What I Learned

- ASP.NET Core MVC architecture (Model-View-Controller)
- Entity Framework Core (EF Core) — Code-first approach
- Dependency Injection for database context
- SQL Server Express integration
- Database migrations and schema generation
- View scaffolding using EF
- Basic model validation and layout templating

---

## 🏗️ Project Structure Overview

- `wwwroot/`: Static files (CSS, JS, jQuery, Bootstrap)
- `Models/`: Contains the `Transaction` class with validation attributes
- `Views/`: Razor view pages (CRUD pages + shared layout)
- `Controllers/`: The `TransactionsController` handles CRUD logic
- `appsettings.json`: Stores the database connection string
- `Program.cs`: App startup configuration and dependency injection

---

## ⚙️ Setup Instructions

1. Clone this repository
2. Open the solution in **Visual Studio**
3. Update your database connection string in `appsettings.json`:
   ```json
   "ConnectionStrings": {
       "DefaultConnection": "Server=localhost\\SQLEXPRESS;Database=TransactionDB;Trusted_Connection=True;MARS=True"
   }
4. Open Package Manager Console and run:
    Add-Migration InitialCreate
    Update-Database
5. Run the application

## 🛠️ Features
- Create, Read, Update, and Delete (CRUD) transactions
- Form validation with custom error messages
- Shared layout using _Layout.cshtml
- jQuery client-side validation included
- MVC-based structure with clean code separation
