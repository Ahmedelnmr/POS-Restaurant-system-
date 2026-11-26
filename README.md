# Restaurant POS System

A point-of-sale web app for a restaurant. Staff sign in, build orders from a product catalog, and managers review sales reports.

## Features

- **Authentication** with session-based login.
- **Categories and products** management.
- **Orders**: cart, order items, checkout.
- **Reports** on sales.
- SQL Server database through EF Core migrations.

## Tech stack

- C#, ASP.NET Core MVC (Razor views)
- Entity Framework Core with SQL Server
- Session helpers and view models for the cart
- Bootstrap

## Project layout

```
Restaurant POS/
  Controllers/   Account, Category, Product, Order, Report, Home
  Models/        Category, Product, Order, OrderItem, User, ApplicationDbContext
  ViewModel/     CartItemVm
  Migrations/    EF Core migrations
  Program.cs
```

## Getting started

Prerequisites: .NET SDK and SQL Server.

```bash
git clone https://github.com/Ahmedelnmr/POS-Restaurant-system-.git
cd POS-Restaurant-system-
# set the connection string in "Restaurant POS/appsettings.json"
dotnet ef database update --project "Restaurant POS"
dotnet run --project "Restaurant POS"
```

## Author

Ahmed Elnmr, https://github.com/Ahmedelnmr
