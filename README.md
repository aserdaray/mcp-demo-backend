# Product Catalog Backend

ASP.NET Core Web API backend for the Product Catalog demo.

## Stack

- .NET 10
- ASP.NET Core Web API
- Entity Framework Core InMemory

## Features

- List products
- Get product by id
- Create product
- Update product
- Delete product
- In-memory seeded sample data

## Run locally

```bash
cd ProductCatalog.API
dotnet restore
dotnet run
```

The API runs with the local launch settings and exposes product endpoints under:

```text
http://localhost:5221/api/products
```

## Project structure

```text
ProductCatalog.slnx
ProductCatalog.API/
  Controllers/
  Data/
  Models/
  Properties/
  Program.cs
```

## Notes

- Data is stored in memory and resets when the app restarts.
- CORS is configured for the frontend running on `http://localhost:5173`.
