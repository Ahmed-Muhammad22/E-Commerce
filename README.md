# E-Commerce API

E-Commerce API is an ASP.NET Core 8 backend for an e-commerce application. It provides product catalog, identity and JWT authentication, Redis-backed baskets and cache, order management, delivery options, and Stripe payment intents and webhooks.

The API uses an Onion Architecture and stores application data in SQL Server, basket and cache data in Redis, and static product images in `wwwroot/images/products`.

## Features

- Product catalog with pagination, search, sorting, brand filtering, and type filtering
- Product brands and types
- Redis-backed shopping basket CRUD
- Redis response caching for product listings
- User registration and login with ASP.NET Core Identity and JWT bearer tokens
- Current-user profile and persisted shipping address management
- Order creation, order lookup, order history, and delivery methods
- Stripe payment intent creation/update and Stripe webhook handling
- Automatic database migration and data/identity seeding at startup
- Swagger/OpenAPI documentation and JWT authentication support in Development
- Global exception handling and standardized API validation/error responses
- CORS configuration for the Angular frontend configured in `URLS:FrontUrl`

## Tech Stack

- **Framework:** ASP.NET Core 8 / .NET 8
- **Language:** C#
- **Database:** SQL Server with Entity Framework Core 8
- **Identity:** ASP.NET Core Identity
- **Authentication:** JWT bearer tokens
- **Caching and baskets:** Redis with StackExchange.Redis
- **Object mapping:** AutoMapper
- **Payments:** Stripe.net
- **API documentation:** Swashbuckle / Swagger

## Onion Architecture

The solution separates responsibilities into Core, Infrastructure, Shared, and API projects:

```text
E-Commerce/
|-- E-Commerce.API/
|   |-- Extensions/          # Dependency injection and middleware registration
|   |-- Factories/           # API validation response factory
|   |-- Middlewares/         # Global exception handling
|   |-- Properties/          # Launch profiles
|   `-- wwwroot/images/products/
|
|-- Core/
|   |-- Domain/
|   |   |-- Entities/        # Product, basket, identity, and order domain entities
|   |   |-- Contacts/        # Repository and unit-of-work contracts
|   |   `-- Exceptions/      # Domain-specific exceptions
|   |-- Services.Abstraction/
|   |   `-- Contracts/       # Product, basket, order, payment, cache, and auth contracts
|   `-- Services/
|       |-- Implementations/ # Application service implementations
|       |-- MappingProfiles/ # AutoMapper profiles and picture URL resolution
|       `-- Specifications/  # Query and paging specifications
|
|-- Infrastructure/
|   |-- Presistence/
|   |   |-- Data/            # StoreDbContext, EF migrations, configuration, and seeding
|   |   |-- Identity/        # IdentityStoreDbContext and identity migrations
|   |   `-- Repositories/    # EF, Redis basket, and cache repository implementations
|   `-- Presentation/
|       |-- Controllers/     # ASP.NET Core API controllers
|       `-- Attributes/      # Redis cache action filter
|
`-- Shared/
    |-- Dtos/                # API request and response models
    |-- Common/              # Shared configuration options
    |-- Enums/               # Product sorting options
    `-- ErrorModels/         # Standard error response models
```

Dependency flow is directed inward:

1. `E-Commerce.API` composes the application and registers services.
2. `Infrastructure.Presentation` exposes HTTP controllers.
3. `Infrastructure.Presistence` implements persistence contracts and external storage access.
4. `Core.Services` implements application behavior against domain contracts.
5. `Core.Services.Abstraction` defines service contracts.
6. `Core.Domain` contains the core entities, contracts, and domain exceptions.
7. `Shared` contains DTOs and configuration/error models used across layers.

The presentation project depends on service abstractions, while persistence depends on core services and domain contracts. Domain entities and contracts do not depend on ASP.NET Core, SQL Server, Redis, or Stripe implementations.

## Prerequisites

- .NET SDK 8.0 or later
- SQL Server
- Redis
- A Stripe account and Stripe test credentials for payment endpoints
- Visual Studio 2022 or another IDE with C#/.NET support

SQL Server and Redis must be reachable using the connection strings in the application configuration. The repository currently targets Windows-style SQL Server integrated authentication with `Server=.;Trusted_Connection=True`.

## Setup

1. Clone the repository:

   ```bash
   git clone https://github.com/Ahmed-Muhammad22/E-Commerce.git
   cd E-Commerce
   ```

2. Restore and build the solution:

   ```bash
   dotnet restore E-Commerce.sln
   dotnet build E-Commerce.sln
   ```

3. Configure SQL Server:

   `DefaultConnection` manages products, brands, types, delivery methods, and orders.

   `IdentityConnection` manages ASP.NET Core Identity users and roles.

   Update `E-Commerce.API/appsettings.json`, or provide environment variables, with database connection strings appropriate for your SQL Server instance.

4. Start Redis and configure `ConnectionStrings:RedisConnection`.

   The current development value is `localHost`, so a Redis server must be available on the local Redis default endpoint.

5. Configure Stripe in `StripeSettings`:

   - `SecretKey`: Stripe secret key
   - `EndPointSecret`: Stripe webhook signing secret

6. Configure JWT and frontend values:

   - `JwtOptions:Issuer`
   - `JwtOptions:Audience`
   - `JwtOptions:SecretKey`
   - `JwtOptions:ExpirationInDays`
   - `URLS:BaseUrl`
   - `URLS:FrontUrl`

   `URLS:BaseUrl` is used to build product image URLs. It should match the API URL used by clients.

> **Security:** Replace the development secrets before deployment and do not commit real JWT or Stripe credentials. Environment variables and .NET user secrets are recommended.

## Run the API

Run the API project:

```bash
dotnet run --project E-Commerce.API/E-Commerce.API.csproj
```

Launch profiles are available in `E-Commerce.API/Properties/launchSettings.json`:

| Profile | URL |
|---|---|
| `http` | `http://localhost:5177` |
| `https` | `https://localhost:7232` and `http://localhost:5177` |
| `IIS Express` | Uses the IIS Express launch URL |

In the `Development` environment, Swagger is available from `/swagger`. The launch profiles open that route automatically.

At startup, the application:

- Applies pending Store and Identity migrations
- Seeds product brands, types, products, and delivery methods
- Creates `Admin` and `SuperAdmin` Identity roles and seeded users

Seeded development passwords contain uppercase, lowercase, digit, and special-character requirements. Change or remove them for production use.

## Configuration

The application reads configuration from `appsettings.json` and `appsettings.Development.json`.

| Section/key | Purpose |
|---|---|
| `ConnectionStrings:DefaultConnection` | Store SQL Server database |
| `ConnectionStrings:IdentityConnection` | ASP.NET Core Identity SQL Server database |
| `ConnectionStrings:RedisConnection` | Redis server |
| `JwtOptions:Issuer` | JWT issuer |
| `JwtOptions:Audience` | JWT audience |
| `JwtOptions:SecretKey` | JWT signing key |
| `JwtOptions:ExpirationInDays` | JWT lifetime |
| `StripeSettings:SecretKey` | Stripe secret key |
| `StripeSettings:EndPointSecret` | Stripe webhook endpoint secret |
| `URLS:BaseUrl` | Public API base URL for product image URLs |
| `URLS:FrontUrl` | Allowed Angular frontend origin |

For environment variables, use the standard ASP.NET Core double-underscore hierarchy, for example:

```bash
ConnectionStrings__DefaultConnection="Server=...;Database=ECommerceG01;..."
ConnectionStrings__IdentityConnection="Server=...;Database=ECommerceG01.Identity;..."
ConnectionStrings__RedisConnection="localhost:6379"
JwtOptions__SecretKey="replace-with-a-development-secret"
StripeSettings__SecretKey="replace-with-a-stripe-secret"
StripeSettings__EndPointSecret="replace-with-a-webhook-secret"
URLS__BaseUrl="https://localhost:7232/"
URLS__FrontUrl="http://localhost:4200"
```

## Main API Endpoints

Unless otherwise noted, routes use the base `/api`.

### Products

| Method | Endpoint | Access | Description |
|---|---|---|---|
| `GET` | `/api/Products` | Public | Paginated product list |
| `GET` | `/api/Products/Brands` | Public | All product brands |
| `GET` | `/api/Products/Types` | Public | All product types |
| `GET` | `/api/Products/{id}` | Public | Product by integer ID |

`GET /api/Products` supports these query parameters:

| Parameter | Type | Description |
|---|---|---|
| `BrandId` | `int` | Filter by brand |
| `TypeId` | `int` | Filter by type |
| `Sort` | enum | Product sorting option |
| `Search` | string | Product name search |
| `PageIndex` | `int` | Page number; default `1` |
| `PageSize` | `int` | Page size; default `5`, maximum `10` |

Product listings are cached in Redis for 120 seconds by default.

### Authentication

| Method | Endpoint | Access | Description |
|---|---|---|---|
| `POST` | `/api/Authentication/Register` | Public | Register a user |
| `POST` | `/api/Authentication/Login` | Public | Login and receive a JWT |
| `GET` | `/api/Authentication/EmailExist?email={email}` | Public | Check whether an email exists |
| `GET` | `/api/Authentication` | Bearer | Get the current user |
| `GET` | `/api/Authentication/Address` | Bearer | Get the current user's address |
| `PUT` | `/api/Authentication/Address` | Bearer | Create or update the current user's address |

Send authenticated requests with:

```http
Authorization: Bearer <token>
```

### Basket

| Method | Endpoint | Access | Description |
|---|---|---|---|
| `GET` | `/api/Basket?id={basketId}` | Bearer | Get a basket |
| `POST` | `/api/Basket` | Bearer | Create or update a basket |
| `DELETE` | `/api/Basket/{id}` | Bearer | Delete a basket |

### Orders

| Method | Endpoint | Access | Description |
|---|---|---|---|
| `POST` | `/api/Orders` | Bearer | Create an order |
| `GET` | `/api/Orders` | Bearer | Get all orders for the current user |
| `GET` | `/api/Orders/{id}` | Bearer | Get an order by GUID |
| `GET` | `/api/Orders/DeliveryMethods` | Bearer | Get available delivery methods |

### Payments

| Method | Endpoint | Access | Description |
|---|---|---|---|
| `POST` | `/api/Payments/{basketId}` | Public | Create or update a Stripe payment intent |
| `POST` | `/api/Payments/Webhook` | Stripe webhook | Update payment status from Stripe events |

The webhook endpoint requires the `Stripe-Signature` header and the configured endpoint signing secret.
