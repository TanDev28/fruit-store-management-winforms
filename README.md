# Fruit Store Management

Desktop application for managing a fruit store, built as a course project for Windows Programming.

## Features

- Login and role-based employee management.
- Product and fruit category management.
- Supplier, customer, purchase receipt and inventory management.
- Sales workflow, invoice generation and payment calculation.
- Revenue and best-selling product reports with ReportViewer.

## Technology

- C# WinForms (.NET Framework 4.7.2)
- SQL Server and ADO.NET
- Layered architecture: GUI / BUS / DAO / DTO
- Guna UI2 WinForms and Microsoft ReportViewer

## Screenshots

| Sales | Product management |
| --- | --- |
| ![Sales screen](docs/screenshots/sales.png) | ![Product management screen](docs/screenshots/products.png) |

| Employee management |
| --- |
| ![Employee management screen](docs/screenshots/employees.png) |

## Run locally

### Prerequisites

- Visual Studio 2019 or later with .NET desktop development workload.
- SQL Server and SQL Server Management Studio.

### Database setup

1. Open `database/QLCHTraiCay.sql` in SQL Server Management Studio.
2. Execute the script. It creates database `QLCHTraiCay` and inserts sample data.
3. Ensure SQL Server Local/Default instance is available as `.`. The project uses Windows Authentication.

### Start the application

1. Open `QLCuaHangTraiCay.sln` in Visual Studio.
2. Set `QLCuaHangTraiCayGUI` as the startup project.
3. Restore NuGet packages if Visual Studio prompts you, then press `F5`.

## Notes

The database includes sample accounts and sample business data for demonstration only.
