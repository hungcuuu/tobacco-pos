# Tobacco POS — Agent Instructions

## Project Overview

Tobacco POS is a retail Point of Sale system for tobacco stores operating in Vietnam.

The application is a monorepo containing:

* ASP.NET Core backend
* React + TypeScript frontend
* PostgreSQL database
* Docker-based local infrastructure

The system should remain simple, maintainable, and suitable for a small-to-medium retail business.

---

## Architecture

Use a **modular monolith**.

Do not introduce microservices unless explicitly requested.

```text
src/
├── api/
│   ├── TobaccoPos.Api/
│   ├── TobaccoPos.Application/
│   ├── TobaccoPos.Domain/
│   └── TobaccoPos.Infrastructure/
│
└── web/
```

Dependency direction:

```text
Api
 │
Application
 │
Domain

Infrastructure
 ├── Application
 └── Domain
```

The `Domain` project must not depend on Infrastructure, EF Core, ASP.NET Core, or external services.

---

# Backend

## Technology

Use:

* ASP.NET Core
* C#
* Entity Framework Core
* PostgreSQL
* FluentValidation
* Serilog

Use the latest stable .NET version configured by the repository.

Do not introduce additional frameworks or NuGet packages without a clear reason.

---

## Backend Principles

Prefer:

* Feature-oriented organization
* Dependency injection
* Async APIs
* CancellationToken
* Strongly typed models
* Explicit domain concepts
* Simple code over unnecessary abstractions

Avoid:

* Generic repository abstractions over EF Core unless justified
* Business logic inside controllers
* Business logic inside EF Core configurations
* Static service locators
* Premature microservices
* Premature event-driven architecture

Controllers/endpoints should remain thin.

Business rules belong in the Domain or Application layer.

---

## Domain Modules

Initial modules are:

```text
Catalog
Sales
Inventory
Purchasing
Customers
Suppliers
Stores
Identity
Reporting
```

Keep module boundaries clear even though the application is a monolith.

---

## Important Domain Concepts

Primary entities will include concepts such as:

```text
Product
ProductCategory
Brand
Barcode
UnitOfMeasure

Sale
SaleItem
Payment
Return

InventoryTransaction
StockBalance

Purchase
PurchaseItem
Supplier

Customer

Store
Register
CashierShift

User
Role
```

Do not create all entities upfront unless required by the current feature.

Implement features incrementally.

---

# Product Units

Tobacco products may be sold using different units.

Example:

```text
1 Carton = 10 Packs
1 Pack = 20 Cigarettes
```

Inventory design must support unit conversion.

Do not assume that one Product always has exactly one inventory unit.

Avoid storing duplicated inventory quantities for every unit.

Use a base inventory unit with explicit conversion rules where appropriate.

---

# Inventory

Every inventory quantity change should be traceable.

Posted stock receipts and stock movements are append-only. Do not update or physically delete them; use a separate corrective inventory operation when one is introduced.

`ProductStock` is the optimized current-balance projection, while stock movements are the historical source of truth. Update `ProductStock` atomically in the same database transaction that creates the corresponding stock movement so the balance and ledger cannot diverge.

Prefer an inventory transaction model such as:

```text
Purchase
Sale
Return
Adjustment
Stocktake
Transfer
```

Do not directly modify stock quantities from unrelated application code.

Inventory operations should go through the Inventory module.

---

# Sales

A completed sale should preserve historical information required to understand the transaction later.

Do not rely entirely on current Product values when displaying historical sales.

Sale items may need snapshots such as:

* Product name
* Barcode
* Unit
* Unit price
* Quantity
* Discount
* Tax information

Changes to a Product must not unexpectedly change historical receipts.

---

# Money

Never use `float` or `double` for monetary values.

Use `decimal` in .NET.

Database monetary columns must use an appropriate PostgreSQL numeric/decimal representation.

Currency should initially support:

```text
VND
```

Do not assume that VND values require decimal fractions in the UI.

---

# Database

Use PostgreSQL.

Use EF Core migrations for schema changes.

Entity configurations should use `IEntityTypeConfiguration<T>` when configuration becomes non-trivial.

Do not manually modify production database schemas.

Use appropriate:

* Primary keys
* Foreign keys
* Unique constraints
* Indexes
* Concurrency handling

Barcodes that identify products must be appropriately constrained.

---

# Frontend

## Technology

Use:

* React
* TypeScript
* Vite
* React Router
* TanStack Query
* React Hook Form
* Zod

Prefer functional React components.

Do not use class components.

---

## Frontend Structure

Use feature-based organization.

Example:

```text
src/web/src/
├── app/
├── assets/
├── components/
├── features/
│   ├── catalog/
│   ├── sales/
│   ├── inventory/
│   ├── purchasing/
│   └── authentication/
├── hooks/
├── services/
├── types/
└── utils/
```

Feature-specific components should remain inside their feature.

Only move components into shared `components/` when they are genuinely reusable.

---

# API Communication

HTTP/API access should be centralized.

Do not call `fetch` or Axios directly throughout UI components.

Use:

```text
Component
    ↓
Feature hook
    ↓
API/service
    ↓
ASP.NET Core API
```

Use TanStack Query for server state.

Do not duplicate server state unnecessarily in Zustand or React Context.

---

# State Management

Prefer:

* TanStack Query → server state
* React local state → component state
* React Context → small application-wide concerns
* Zustand → complex client-side global state when actually necessary

Do not introduce Redux unless explicitly requested.

---

# Localization

The application must support:

* English
* Vietnamese

Do not hardcode user-facing text where localization is expected.

Design new UI features so translation can be added without rewriting components.

Use locale:

```text
en
vi-VN
```

---

# Vietnam Business Requirements

This system is intended for operation in Vietnam.

Tobacco is a regulated product.

Features involving:

* Tobacco sales
* Age restrictions
* Taxes
* VAT
* Special consumption tax
* Electronic invoices
* Accounting
* Product regulations

must not be implemented based on assumptions.

Before implementing regulatory behavior, verify the current applicable Vietnamese requirements.

Keep tax and regulatory rules configurable where practical rather than scattering constants throughout the codebase.

---

# Security

Never commit:

```text
.env
.env.*
appsettings.*.json containing secrets
database passwords
JWT signing secrets
API keys
certificates/private keys
```

Use environment variables or development secret management.

Validate input on the server even if it has already been validated by React.

Never trust prices, totals, discounts, tax calculations, or permissions supplied by the frontend.

The backend is the source of truth.

---

# Testing

Backend business rules should have unit tests.

Important workflows should eventually have integration tests.

Prioritize tests for:

* Price calculation
* Unit conversion
* Inventory changes
* Discounts
* Payments
* Returns
* Tax calculations
* Permissions

Tests should describe business behavior rather than implementation details.

---

# Implementation Workflow

When implementing a feature:

1. Understand the business requirement.
2. Identify the owning module.
3. Update the domain model if required.
4. Implement application behavior.
5. Add persistence changes.
6. Create/update EF Core migration when necessary.
7. Expose the API.
8. Implement frontend API integration.
9. Implement UI.
10. Add relevant tests.
11. Update documentation when behavior changes.

Do not generate large amounts of unused infrastructure for future features.

---

# Code Quality

Prefer readable code over clever code.

Use meaningful names.

Avoid methods with excessive responsibilities.

Avoid unnecessary comments that merely repeat the code.

Comments should explain **why**, not **what**.

Follow existing repository conventions before introducing new patterns.

When uncertain between an advanced abstraction and straightforward implementation, choose the straightforward implementation.

---

# Agent Rules

Before making significant changes:

1. Inspect the existing repository.
2. Understand existing conventions.
3. Reuse existing patterns where reasonable.
4. Check whether similar functionality already exists.
5. Keep changes scoped to the requested feature.

Do not silently redesign unrelated parts of the system.

Do not add dependencies without explaining why they are needed.

Do not change public API contracts unnecessarily.

When requirements are ambiguous and the decision could significantly affect business behavior, ask before implementing.

For small implementation details, use reasonable defaults and continue.

After implementation:

1. Build affected projects.
2. Run relevant tests.
3. Run lint/type checking for frontend changes.
4. Report any remaining warnings or failures.
