# Product API

A simple ASP.NET Core Web API for managing products. This project demonstrates basic CRUD operations with Entity Framework Core and SQLite.

## Features

- **Get All Products** - Retrieve all products
- **Get Product by ID** - Retrieve a specific product
- **Create Product** - Add a new product
- **Update Product** - Modify an existing product
- **Delete Product** - Remove a product

## API Endpoints

| Method | Endpoint             | Description          |
| ------ | -------------------- | -------------------- |
| GET    | `/api/products`      | Get all products     |
| GET    | `/api/products/{id}` | Get a product by ID  |
| POST   | `/api/products`      | Create a new product |
| PUT    | `/api/products/{id}` | Update a product     |
| DELETE | `/api/products/{id}` | Delete a product     |

## Project Structure

```
ProductAPI/
├── Models/
│   └── Product.cs           # Product entity model
├── Data/
│   └── ApplicationDbContext.cs  # Database context
├── Controllers/
│   └── ProductsController.cs    # API controller
├── Program.cs               # Application startup
├── appsettings.json         # Configuration
└── ProductAPI.csproj        # Project file
```

## Getting Started

### Prerequisites

- .NET 8.0 SDK
- Visual Studio Code or Visual Studio

### Installation

1. Navigate to the project directory:

```bash
cd ProductAPI
```

2. Restore dependencies:

```bash
dotnet restore
```

3. Build the project:

```bash
dotnet build
```

4. Run the project:

```bash
dotnet run
```

The API will be available at `https://localhost:7219` (or `http://localhost:5126` for HTTP).

## Usage

### Example Requests

#### Get All Products

```bash
curl -X GET https://localhost:7219/api/products
```

#### Get Product by ID

```bash
curl -X GET https://localhost:7219/api/products/1
```

#### Create Product

```bash
curl -X POST https://localhost:7219/api/products \
  -H "Content-Type: application/json" \
  -d '{
    "name": "USB-C Cable",
    "description": "Fast charging USB-C cable",
    "price": 19.99,
    "stock": 100
  }'
```

#### Update Product

```bash
curl -X PUT https://localhost:7219/api/products/1 \
  -H "Content-Type: application/json" \
  -d '{
    "id": 1,
    "name": "Updated Product Name",
    "description": "Updated description",
    "price": 99.99,
    "stock": 50
  }'
```

#### Delete Product

```bash
curl -X DELETE https://localhost:7219/api/products/1
```

## Swagger Documentation

Once the application is running, visit:

```
https://localhost:7219/swagger
```

This provides an interactive API documentation interface.

## Database

The application uses SQLite as the database. The database file (`ProductAPI.db`) is automatically created on first run with seed data.

### Seed Data

Three products are automatically created:

1. Laptop - $1299.99 (10 in stock)
2. Mouse - $29.99 (50 in stock)
3. Keyboard - $149.99 (25 in stock)

## Validation

- Product name is required
- Product price must be greater than zero
- Product stock cannot be negative
- Product ID must match in URL and request body during updates

## Error Handling

The API returns appropriate HTTP status codes:

- `200 OK` - Successful GET request
- `201 Created` - Successful POST request
- `204 No Content` - Successful PUT/DELETE request
- `400 Bad Request` - Invalid input data
- `404 Not Found` - Product not found
- `500 Internal Server Error` - Server error

## Logging

The application logs all operations (GET, POST, PUT, DELETE) with the following details:

- Operation type
- Product ID (when applicable)
- Status (success/failure)

View logs in the console output during development.
# productAPI
