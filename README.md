# 🚀 Cookbook App

> Web application for creating and managing personal recipes.

![.NET Version](https://img.shields.io/badge/.NET-8.0-purple)
![ASP.NET Core](https://img.shields.io/badge/ASP.NET_Core-8.0-blue)
![License](https://img.shields.io/badge/license-MIT-green)

---

## 📋 Table of Contents

- [About the Project](#-about-the-project)
- [Technologies](#technologies)
- [Prerequisites](#-prerequisites)
- [Getting Started](#-getting-started)
- [Project Structure](#-project-structure)
- [Usage](#-usage)
- [License](#-license)

---

## 📖 About the Project

CookbookApp helps users keep their favorite recipes organized in a personal digital cookbook. Registered users can create recipes, specify ingredients and quantities, write cooking instructions, and organize recipes by category.

The application uses a layered architecture to separate the web interface, business logic, data access, and domain models. Recipe management is restricted to authenticated users, with ownership checks protecting access to individual recipes.

---

## Technologies

| Technology                    | Version | Purpose                    |
| ----------------------------- | ------- | -------------------------- |
| ASP.NET Core MVC              | 8.0     | Web framework              |
| Entity Framework Core         | 8.0     | ORM / Database access      |
| SQL Server                    | -       | Database                   |
| ASP.NET Core Identity         | -       | Identity management        |
| Bootstrap                     | 5.3     | Frontend styling           |
| Razor Pages / Views rendering | -       | Server-side HTML rendering |

---

## ✅ Prerequisites
Make sure you have the following installed before running the project:

- [.NET SDK 8.0+](https://dotnet.microsoft.com/download)
- [Visual Studio 2022](https://visualstudio.microsoft.com/)
- [LocalDB](https://learn.microsoft.com/en-us/sql/database-engine/configure-windows/sql-server-express-localdb?view=sql-server-ver17#install-localdb) or [SQL Server](https://www.microsoft.com/en-us/sql-server)
- [Git](https://git-scm.com/)

---

## 🚀 Getting Started

Follow these steps to get the project running locally.
Run all commands from the repository root, which contains the `CookbookApp` and `Cookbook.Data` directories.

### 1. Clone the repository

```bash
git clone https://github.com/GalinaTeneva/CookbookApp.git
cd CookbookApp
```

### 2. Restore dependencies

```bash
dotnet restore
```

### 3. Configure the database connection
The application reads the configuration key:
`ConnectionStrings:SqlServerConnection`

The committed `CookbookApp/appsettings.json` contains this local development default:
```json
  "ConnectionStrings": {
    "SqlServerConnection": "Server=(localdb)\\mssqllocaldb;Database=CookbookDb;Trusted_Connection=True;Encrypt=False;"
  }
```

If LocalDB is installed, no connection-string change should be necessary. EF Core migrations create the `CookbookDB` database.

#### Optional: Use Another SQL Server Instance
Override the default using User Secrets rather than editing commited settings:
```bash
dotnet user-secrets set "ConnectionStrings:SqlServerConnection" "Server=localhost\SQLEXPRESS;Database=CookbookDb;Trusted_Connection=True;Encrypt=False;" --project CookbookApp/Cookbook.csproj
```
Replace `localhost\SQLEXPRESS` with an SQL Server instance available on your computer. Your Window account must have permission to connect and create or update the database.

User Secrets override the default configuration when running in Development.
They are local to the developer's computer and are not included in the repository.

If you previously configured a connection-string override and want to return to the commited LocalDb, remove it:
```bash
dotnet user-secrets remove "ConnectionStrings:SqlServerConnection" --project CookbookApp/Cookbook.csproj
```

`Encrypt=False` is intended for local development only. Production requires a secured database connection.

### 4. Configure seed accounts

Startup requires administrator credentials. Development startup also requires test-user credentials.

Store these values in User Secrets before applying migrations and running the application:
```bash
dotnet user-secrets set "UserSeed:AdminAccount:Email" "admin@example.com" --project CookbookApp/Cookbook.csproj

dotnet user-secrets set "UserSeed:AdminAccount:Password" "<choose-admin-password>" --project CookbookApp/Cookbook.csproj
```
```bash
dotnet user-secrets set "UserSeed:TestUser:Email" "test@example.com" --project CookbookApp/Cookbook.csproj

dotnet user-secrets set "UserSeed:TestUser:Password" "<choose-test-password>" --project CookbookApp/Cookbook.csproj
```
Replace both password placeholders with your own passwords before running these commands.

On application startup, the application seeds its default roles and administrator account. In Development, it also initializes the test account.

### 5. Install the EF Core CLI Tool
If `dotnet ef` is not already available, install the EF Core 8 tool:
```bash
dotnet tool install --global dotnet-ef --version 8.0.31
```

If a gobal installation already exists and needs to be aligned with this project, use:
```bash
dotnet tool update --global dotnet-ef --version 8.0.31
```

### 6. Create or update the database

Apply the migrations already included in the repository:
```bash
dotnet ef database update --project Cookbook.Data/Cookbook.Data.csproj --startup-project CookbookApp/Cookbook.csproj -- --environment Development
```

Complete this step before starting the application because startup seeding expects the database tables to exist.

### 7. Run the application

Trust the local ASP.NET Core development HTTPS certificate if necessary:
```bash
dotnet dev-certs https --trust
```

Start the HTTPS launch profile:
```bash
dotnet run --project CookbookApp/Cookbook.csproj --launch-profile https
```
The `https` launch profile sets the environment to `Development`, which enables User Secrets, development Identity settings, and test-user seeding.

The app will be available at `https://localhost:7254` or `http://localhost:5187`.

Swagger is available in Development at: `https://localhost:7254/swagger`

---

## 📁 Project Structure

| Project | Responsibility |
| --- | --- |
| `CookbookApp` | Web application, controllers, views, Identity pages, and static assets |
| `Cookbook.Common` | Shared constants and validation definitions |
| `Cookbook.Data.Common` | Shared data-layer definitions |
| `Cookbook.Data.Models` | Database entities |
| `Cookbook.Data` | Database context, repositories, migrations, and seeding |
| `Cookbook.Services.Core` | Application services and service contracts |
| `Cookbook.Services.Data` | Service request and response models |
| `Cookbook.Web.Infrastructure` | Web configuration extensions and infrastructure |
| `Cookbook.Web.ViewModels` | View models and form input models |

---

## 💻 Usage

1. Open `https://localhost:7254` and register at `/Identity/Account/Register`, or log in at `/Identity/Account/Login`.
2. Visit `/Recipes` for your cookbook overview, including recipe totals, category counts, and your latest recipe.
3. Open `/Recipes/MyRecipes` to browse your collection, or `/Recipes/Add` to create a recipe.
4. Enter a title, select a category, and enter ingredients and cooking instruction steps. Description and image URL are optional.
5. Use the recipe actions to view details, edit, or delete your own recipes. Other users' recipes are not accessible from your account.

---

## 📄 License

This project is licensed under the **MIT License**. See the [LICENSE](LICENSE) file for details.

---

*Built as part of the **C# Web** module.*