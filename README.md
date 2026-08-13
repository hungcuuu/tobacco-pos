# Tobacco POS

A modern retail **Point of Sale (POS)** system designed for tobacco retail stores in Vietnam.

The system is built with **ASP.NET Core** and **React + TypeScript**, with a focus on sales, inventory, purchasing, reporting, and day-to-day store operations.

## Tech Stack

### Backend

* .NET / ASP.NET Core Web API
* Entity Framework Core
* PostgreSQL
* FluentValidation
* Serilog

### Frontend

* React
* TypeScript
* Vite
* React Router
* TanStack Query
* React Hook Form
* Zod

### Infrastructure

* PostgreSQL
* Docker / Docker Compose
* Redis *(planned)*

## Project Structure

```text
tobacco-pos/
│
├── src/
│   ├── api/
│   │   ├── TobaccoPos.Api/
│   │   ├── TobaccoPos.Application/
│   │   ├── TobaccoPos.Domain/
│   │   └── TobaccoPos.Infrastructure/
│   │
│   └── web/
│       ├── src/
│       ├── package.json
│       └── vite.config.ts
│
├── tests/
│   ├── TobaccoPos.UnitTests/
│   └── TobaccoPos.IntegrationTests/
│
├── docker-compose.yml
├── .gitignore
└── README.md
```

## Core Features

### Point of Sale

* Barcode scanning
* Product search
* Shopping cart
* Multiple payment methods
* Discounts
* Receipt printing
* Sale cancellation and returns

### Product Management

* Product categories
* Brands
* Multiple barcodes
* Cost and selling prices
* Product status
* Unit conversion

Example:

```text
1 Carton = 10 Packs
1 Pack   = 20 Cigarettes
```

### Inventory

* Current stock
* Stock receiving
* Stock adjustments
* Stocktake
* Inventory transaction history
* Low-stock alerts

### Purchasing

* Supplier management
* Purchase orders
* Goods receiving
* Purchase history

### Reporting

* Daily sales
* Revenue
* Gross profit
* Best-selling products
* Inventory value
* Cashier reports

### User Management

Initial roles:

* Owner
* Manager
* Cashier

## Localization

The application is designed to support multiple languages.

Initial languages:

* English
* Vietnamese (`vi-VN`)

## Architecture

The application initially follows a **modular monolith** architecture.

```text
React + TypeScript
        │
        │ HTTPS / REST
        ▼
ASP.NET Core API
        │
        ├── Application
        ├── Domain
        └── Infrastructure
                │
                ▼
           PostgreSQL
```

This keeps the application simple while allowing individual business modules to be separated later if necessary.

## Planned Modules

```text
Catalog
├── Products
├── Categories
├── Brands
└── Units

Sales
├── Sales
├── Sale Items
├── Payments
└── Returns

Inventory
├── Stock
├── Stock Transactions
└── Stocktake

Purchasing
├── Suppliers
├── Purchases
└── Goods Receiving

Store
├── Stores
├── Registers
└── Cashier Shifts

Identity
├── Users
└── Roles

Reporting
└── Reports
```

## Development Roadmap

### Phase 1 — MVP

* Product management
* POS screen
* Barcode scanning
* Sales
* Payments
* Inventory
* Basic receipt printing

### Phase 2

* Purchasing
* Suppliers
* Stocktake
* Sales and inventory reports

### Phase 3

* Customers
* Promotions
* Returns
* Cashier shifts
* Advanced reporting

### Phase 4

* Multi-store support
* Advanced permissions
* Offline capabilities
* Accounting integration
* Electronic invoice integration

## Vietnam Compliance

The system is intended for retail operation in Vietnam.

Features involving tobacco retail regulations, taxation, invoices, accounting, and electronic invoices must be implemented according to applicable Vietnamese regulations.

Compliance requirements will be reviewed before implementing production tax and invoicing functionality.

## Getting Started

Prerequisites: .NET 10 SDK, Node.js 20.19+ or 22.12+, npm, and Docker.

```powershell
dotnet restore TobaccoPos.sln
dotnet build TobaccoPos.sln
dotnet test TobaccoPos.sln

cd src/web
npm install
npm run build
```

Copy the example environment file and replace its local-only password:

```powershell
Copy-Item .env.example .env
```

Start PostgreSQL from the repository root. Its named Docker volume keeps data when the container restarts or is removed.

```powershell
docker compose up -d
docker compose logs -f postgres
docker compose down
```

Set the API connection string for the current PowerShell session. Use the same values as `.env`; the double underscore maps to `ConnectionStrings:DefaultConnection` without committing a password.

```powershell
$env:ConnectionStrings__DefaultConnection='Host=localhost;Port=5432;Database=tobacco_pos;Username=tobacco_pos;Password=<your-local-password>'
```

Apply migrations, then start the API locally:

```powershell
dotnet ef database update --project src/api/TobaccoPos.Infrastructure --startup-project src/api/TobaccoPos.Api
dotnet run --project src/api/TobaccoPos.Api
```

Development startup seeds a few clearly marked sample products when the catalog is empty. Seeding only runs when `ASPNETCORE_ENVIRONMENT` is `Development`; migrations are never applied automatically.

In a second terminal, start the React application:

```powershell
cd src/web
npm install
npm run dev
```

Open `http://localhost:5173/products`. The frontend defaults to the API's HTTP launch profile at `http://localhost:5147`. To use another API address, set `VITE_API_URL` in an ignored `src/web/.env.local` file.

To verify the repository:

```powershell
dotnet build TobaccoPos.sln
dotnet test TobaccoPos.sln
cd src/web
npm run build
```

## Status

🚧 **Under active development**

The initial focus is building the core domain model and POS workflow.

## License

Private project. All rights reserved.
