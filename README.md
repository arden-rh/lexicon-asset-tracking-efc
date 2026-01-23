# Asset Tracking with Entity Framework Core

A .NET console application for tracking company assets across multiple offices with real-time currency conversion using Entity Framework Core.

## Overview

This application allows you to manage company assets (computers, phones, etc.) across different office locations worldwide. It automatically fetches real-time exchange rates and converts asset prices between USD and local currencies.

This project is a Lexicon assignment.

## Features

- **Asset Management**: Add, update, delete, and view company assets
- **Office Management**: Manage multiple office locations with different currencies
- **Real-time Currency Conversion**: Automatic exchange rate fetching and price conversion
- **Database Auto-Setup**: Automatic database creation, migration, and seeding
- **Interactive Console UI**: User-friendly menu-driven interface
- **Multi-Currency Support**: Track assets in local currencies and USD

## Technologies

- **.NET 10**
- **Entity Framework Core** (Code-First approach)
- **SQL Server LocalDB**
- **Exchange Rate API** integration

## Getting Started

### Prerequisites

- Visual Studio 2022 or later (or .NET 10 SDK)
- SQL Server LocalDB (included with Visual Studio)

### Installation

1. **Clone the repository**

2. **Open the solution in Visual Studio**

3. **Configure the connection string (optional)**
- Open `MyDbContext.cs`
- Modify the `connectionString` if needed (default uses LocalDB)
- Default database name: `assets`

4. **Build the project**
- NuGet packages will restore automatically
- Build → Build Solution (or Ctrl+Shift+B)

5. **Run the application**
- Press F5 or click Start
- The application will automatically:
  - Create the database
  - Apply migrations
  - Seed initial data

## Important Warning

**This application will create a database called "assets".** If you already have a database with that name, it will be deleted and recreated. To use a different database name, modify the `databaseName` variable in `MyDbContext.cs`.

## Usage

### Main Menu Options

1.**Company Asset List Menu**
- Sort list of assets by Purchase Date
- Filter assets by End of Life (EOL) status
- Add new assets
- Update existing assets
- Delete assets

2. **Company Office Menu**
- View all offices
- View office statistics
- Manipulate assets within specific offices

3. **Quit**
- Exit the application

### Database Schema

**CompanyOffice Table:**
- OfficeId (Primary Key)
- Location
- CurrencyCode
- ExchangeRate

**CompanyAsset Table:**
- Id (Primary Key)
- Category
- BrandName
- ModelName
- PurchaseDate
- PriceInUSD
- PriceInLocalCurrency
- OfficeId (Foreign Key)

## Migrations

The project uses EF Core Migrations for database schema management. Migrations are applied automatically on startup via `dbContext.Database.Migrate()`.

## Author & Repository

- GitHub: [@arden-rh](https://github.com/arden-rh)
- Repository: [Asset Tracking with EF Core](https://github.com/arden-rh/lexicon-asset-tracking-efc)

## Acknowledgments

- Exchange Rate API for providing currency conversion data

## License

© 2026 Arden Haldorson
