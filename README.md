# Enterprise Policy Portal POC

A Proof of Concept for an Enterprise Insurance Policy Portal, featuring a .NET Core Backend and an Angular Frontend.

## Overview

This project implements a full-stack policy management system where users can:
- View a list of insurance policies.
- Create new policies.
- Edit existing policy details.
- Store data in a SQL Server database (via Entity Framework Core).

## Technology Stack

- **Backend**: .NET 10 (ASP.NET Core Web API), Entity Framework Core, AutoMapper, SQL Server.
- **Frontend**: Angular 16, Angular Material, TypeScript.

## Prerequisites

- .NET 8.0 SDK (or later, project targets .NET 10 preview if available, otherwise adjust to 8)
- Node.js (v18 or later recommended)
- SQL Server (LocalDB or Express)

## Getting Started

### 1. Database Setup
The application is configured to use `(localdb)\\mssqllocaldb`. It will verify/create the database on startup.
- Connection String: `Server=(localdb)\\mssqllocaldb;Database=ChubbPolicyPortal;Trusted_Connection=True;MultipleActiveResultSets=true`

### 2. Backend Setup
Navigate to the Backend API directory and run the application:

```bash
cd Backend/Chubb.PolicyPortal.API
dotnet run
```

- The API will start on `https://localhost:7157`.
- Swagger UI is available at `https://localhost:7157/swagger`.

### 3. Frontend Setup
Navigate to the Frontend directory, install dependencies, and start the server:

```bash
cd Frontend
npm install
npm start
```

- The application will be available at `http://localhost:4200`.

## Features

- **Datagrid**: Sortable and paginated list of policies (Frontend).
- **Forms**: Reactive forms with validation for creating/updating policies.
- **API**: RESTful endpoints following Repository and Unit of Work patterns.
- **DI**: Dependency Injection configured for Services, Repositories, and AutoMapper.
