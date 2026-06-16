# Personal Finance Dashboard

**Personal Finance Dashboard** is a diploma web application for personal finance management. The system allows users to manage income, expenses, categories, savings goals and basic financial analytics in one modern dashboard.

## Technologies

- ASP.NET Core MVC
- .NET 8
- Entity Framework Core
- SQL Server / LocalDB
- ASP.NET Core Identity
- Razor Views
- HTML, CSS, Bootstrap 5
- JavaScript
- Chart.js

## Main functionality

- User registration, login and logout
- Identity-based authorization
- User data isolation by `UserId`
- Dashboard with total income, expenses, balance, transaction count, top expense category, recent transactions and savings progress
- CRUD for transactions
- Separate pages for income and expenses
- CRUD for categories with transaction type: `Income` or `Expense`
- CRUD for savings goals
- Adding saved amount to a savings goal
- Analytics page with Chart.js charts:
  - expense distribution by categories
  - income and expenses by months
  - balance dynamics
- Filters by date, month, year, category and transaction type
- User profile editing
- Password change
- Responsive light interface

## Project structure

```text
PersonalFinanceDashboard/
├── Controllers/
├── Data/
├── Migrations/
├── Models/
├── Services/
├── ViewModels/
├── Views/
├── wwwroot/
│   ├── css/
│   └── js/
├── appsettings.json
├── Program.cs
└── PersonalFinanceDashboard.csproj
```

## How to run the project

### 1. Requirements

Install:

- .NET SDK 8
- SQL Server LocalDB or SQL Server Express
- Visual Studio 2022 or VS Code

### 2. Open the project folder

```bash
cd PersonalFinanceDashboard
```

### 3. Restore NuGet packages

```bash
dotnet restore
```

### 4. Check connection string

Open `appsettings.json` and check this line:

```json
"DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=PersonalFinanceDashboardDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"
```

For SQL Server Express, you can use for example:

```json
"DefaultConnection": "Server=.\\SQLEXPRESS;Database=PersonalFinanceDashboardDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"
```

### 5. Create database and apply migrations

The project already contains an initial migration. Run:

```bash
dotnet ef database update
```

If `dotnet ef` is not installed, install it:

```bash
dotnet tool install --global dotnet-ef
```

Then run:

```bash
dotnet ef database update
```

### 6. Run the project

```bash
dotnet run
```

Open the URL shown in the terminal, for example:

```text
https://localhost:5001
```

## Test user

During the first run the application creates a demo user and default categories.

```text
Email: test@example.com
Password: Test123!
```

## Default categories

Income categories:

- Зарплата
- Фріланс
- Подарунки
- Інвестиції
- Інше

Expense categories:

- Їжа
- Транспорт
- Комунальні послуги
- Розваги
- Навчання
- Здоров’я
- Покупки
- Інше

Default categories are created separately for every new user after registration.

## Security notes

- All finance pages are protected by `[Authorize]`.
- Every finance entity has a `UserId` field.
- Services and controllers always filter data by the current authenticated user.
- Users cannot view, edit or delete other users' transactions, categories or savings goals.

## Useful commands

Create a new migration:

```bash
dotnet ef migrations add MigrationName
```

Apply migrations:

```bash
dotnet ef database update
```

Build project:

```bash
dotnet build
```

Run project:

```bash
dotnet run
```
