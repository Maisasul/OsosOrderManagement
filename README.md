# Osos Order Management

A full-stack order management system built with **ASP.NET Core Web API** and **Angular**.

The application allows authenticated users to create, manage, and track their orders through a clean and responsive interface.

## Features

* User registration and login
* JWT-based authentication
* Protected routes and API endpoints
* View personal orders
* View detailed order information
* Create orders with multiple products
* Automatic subtotal, discount, and total calculation
* Order status management
* Order status workflow:

  * Pending → Confirmed
  * Confirmed → Shipped
  * Shipped → Delivered
  * Pending / Confirmed → Cancelled
* Product stock and reserved stock management
* Order validation
* Responsive UI

## Tech Stack

### Backend

* C#
* ASP.NET Core Web API
* Entity Framework Core
* SQL Server
* MediatR
* CQRS
* FluentValidation
* JWT Authentication
* LINQ

### Frontend

* Angular
* TypeScript
* RxJS
* Angular Signals
* Reactive Forms
* Tailwind CSS

## Architecture

The backend follows a layered architecture with clear separation of responsibilities:

```text
backend/
│
├── OsosOrderManagement.Api
│   └── API controllers and application entry point
│
├── OsosOrderManagement.Application
│   └── Application logic, CQRS commands, queries, validators, and interfaces
│
├── OsosOrderManagement.Domain
│   └── Entities and domain enums
│
└── OsosOrderManagement.Infrastructure
    └── Entity Framework Core, database context, and infrastructure services
```

The frontend is organized by features:

```text
frontend/
└── osos-order-management/
    └── src/app/
        ├── core/
        └── features/
            ├── auth/
            └── orders/
```

## Authentication

The application uses **JWT Bearer Authentication**.

After a successful login, the API returns a JWT token that is used by the Angular HTTP interceptor to authenticate subsequent API requests.

Protected Angular routes use an authentication guard to prevent unauthenticated users from accessing the order management pages.

## Order Workflow

Orders follow a controlled status workflow to prevent invalid status changes:

```text
Pending
   │
   ├── Confirmed
   │      │
   │      └── Shipped
   │              │
   │              └── Delivered
   │
   └── Cancelled
```

An order can only move through valid transitions.

Stock reservation is also handled during the order lifecycle. Reserved stock is released when an order is cancelled, and reservation is finalized when an order is shipped.

## Getting Started

### Prerequisites

Make sure you have the following installed:

* .NET SDK
* Node.js
* Angular CLI
* SQL Server
* Visual Studio or another compatible IDE

### Backend

1. Clone the repository:

```bash
git clone https://github.com/Maisasul/OsosOrderManagement.git
```

2. Navigate to the backend:

```bash
cd OsosOrderManagement/backend
```

3. Configure the SQL Server connection string in the API project's configuration.

4. Apply Entity Framework Core migrations:

```bash
dotnet ef database update
```

5. Run the API:

```bash
dotnet run
```

The API will start on the configured local HTTPS/HTTP port.

### Frontend

Open another terminal and navigate to:

```bash
cd OsosOrderManagement/frontend/osos-order-management
```

Install dependencies:

```bash
npm install
```

Run the Angular application:

```bash
ng serve
```

Then open the local URL provided by Angular, typically:

```text
http://localhost:4200
```

## Screenshots

### Login

![Login](screenshots/login.png)

### Register

![Register](screenshots/register.png)

### My Orders

![My Orders](screenshots/orders.png)

### Create Order

![Create Order](screenshots/create-order.png)

### Order Details

![Order Details](screenshots/order-details.png)

## API Overview

The application exposes API endpoints for:

* Authentication
* Products
* Orders
* Order status updates

The API uses standard HTTP methods and JSON request/response payloads.

## Technical Highlights

* Clean separation between domain, application, infrastructure, and API layers
* CQRS pattern using MediatR
* FluentValidation for request validation
* Entity Framework Core for database access
* JWT authentication with Angular HTTP interceptors
* Angular route guards for protected pages
* Reactive Forms for order and authentication forms
* Angular Signals for reactive UI state
* Transactional order status updates
* Stock reservation and release logic
* Responsive UI built with Tailwind CSS

## Project Structure

```text
OsosOrderManagement/
│
├── backend/
│   ├── OsosOrderManagement.Api/
│   ├── OsosOrderManagement.Application/
│   ├── OsosOrderManagement.Domain/
│   ├── OsosOrderManagement.Infrastructure/
│   └── OsosOrderManagement.slnx
│
├── frontend/
│   └── osos-order-management/
│
└── .gitignore
```

## Author

**Maisa Alhashmi**

GitHub: https://github.com/Maisasul
LinkedIn: https://www.linkedin.com/in/maisa-alhashmi-b4206723a/
