# VRLBioVeriSys

**VRLBioVeriSys** is a modular, scalable, and maintainable .NET 10 Web API project that implements **CQRS**, centralized **logging**, and **AutoMapper** to build a clean architecture with separation of concerns and high testability for a biometric verification system.

---

## Table of Contents

- [Project Overview](#project-overview)  
- [Architecture](#architecture)  
- [Features](#features)  
- [Tech Stack](#tech-stack)  
- [Getting Started](#getting-started)  
- [Configuration](#configuration)  
- [Usage](#usage)  
- [Logging](#logging)  
- [Object Mapping (AutoMapper)](#object-mapping-automapper)  
- [CQRS Pattern](#cqrs-pattern)  
- [Testing](#testing)  
- [Contributing](#contributing)  
- [License](#license)  

---

## Project Overview

VRLBioVeriSys is designed to provide a robust framework for enterprise-grade Web APIs following best practices such as **CQRS** (Command Query Responsibility Segregation), **centralized structured logging** with Serilog, and **object mapping** using AutoMapper. This separation promotes maintainability, scalability, and cleaner code.

---

## Architecture

The solution is divided into layered projects, each with a clear responsibility:

| Layer                        | Responsibility                                       |
|------------------------------|------------------------------------------------------|
| **VRLBioVeriSys.WebAPI**     | REST API endpoints, request validation, controllers  |
| **VRLBioVeriSys.Application**| Application services, business logic, validation     |
| **VRLBioVeriSys.Domain**     | Core business entities and domain logic              |
| **VRLBioVeriSys.EntityFrameWork** | Data access implementation with Entity Framework |

---

## Features

- CQRS pattern separating reads and writes via MediatR  
- Centralized logging using Serilog with file sinks and console output  
- AutoMapper for mapping between domain entities and DTOs  
- Clean architecture ensuring testability and maintainability  
- Integration with Entity Framework Core for data persistence  
- Global error handling and structured API responses  
- Unit and integration tests covering business logic and data access  

---

## Tech Stack

- **.NET 10**  
- **MediatR** for CQRS and mediator pattern  
- **Serilog** for structured logging  
- **AutoMapper** for object-to-object mapping  
- **Entity Framework Core** for ORM and database interaction  
- **Swagger / OpenAPI** for API documentation  
- **xUnit / NUnit** for testing  

---

## Security

### Authentication

This project uses **JWT (JSON Web Token)** for authentication, ensuring secure and stateless user sessions. Tokens are issued after successful login and must be included in the `Authorization` header of API requests as a Bearer token.

### Authorization

Two levels of authorization are implemented:

- **Role-Based Authorization**: Access to API endpoints is controlled based on user roles (e.g., Admin, User, Manager). Roles are embedded within the JWT claims and enforced via `[Authorize(Roles = "Admin")]` attributes or policies.

- **Permission-Based Authorization**: For more granular control, permissions (such as `CanEditUsers`, `CanViewReports`) are managed and checked against user claims or a custom permission handler, enabling fine-grained access control beyond roles.

### How to Use

- Assign roles and permissions when creating users.
- Protect controllers or actions with appropriate `[Authorize]` attributes specifying roles or policies.
- Ensure clients include the JWT token in the `Authorization` header:


## Getting Started

### Prerequisites

- [.NET 10.0 SDK](https://dotnet.microsoft.com/en-us/download)  
- PostgreSQL  
- IDE like Visual Studio or VS Code  

### Clone & Run

```bash
git clone https://github.com/your-repo/clean-architecture.git
cd clean-architecture
dotnet restore
dotnet build
dotnet run --project VRLBioVeriSys.WebAPI
```

---

## Configuration

- **Database**: Update the `DefaultConnection` string in `appsettings.json` to point to your PostgreSQL instance.  
- **Migrations**: Apply Entity Framework Core migrations using:

```bash
dotnet ef database update --project VRLBioVeriSys.EntityFrameWork --startup-project VRLBioVeriSys.WebAPI
```

- **JWT Settings**: Set `JwtSetting:Key`, `Issuer`, `Audience`, and `DurationsInMinutes` in `appsettings.json` to match your environment.

---

## Usage

- Start the API and navigate to the Swagger UI (usually at `https://localhost:{port}/swagger`) to explore and test endpoints.  
- Use the authentication endpoints to obtain a JWT, then authorize requests in Swagger using the generated token.  
- Typical modules include users, roles, role claims, permissions, biometric devices, and related operations.

---

## Logging

- Logging is configured with **Serilog** for structured logs.  
- Logs can be written to console and file sinks (configure in `appsettings.json` or Serilog configuration).  
- Use log correlation IDs and structured properties to trace requests across layers.

---

## Object Mapping (AutoMapper)

- AutoMapper profiles live in the application layer and handle mapping between domain entities and DTOs.  
- Keep mappings centralized to avoid repetitive code inside controllers or services.

---

## CQRS Pattern

- Commands and queries are handled via **MediatR** in the application layer.  
- Write operations (commands) and read operations (queries) are separated to keep responsibilities clear and easier to test.

---

## Testing

- Unit tests cover domain logic and application services.  
- Integration tests can validate API endpoints, database interactions, and authentication flows.  
- Run tests with:

```bash
dotnet test
```

---

## Contributing

- Fork the repository and create a feature branch.  
- Follow existing coding patterns and architecture guidelines.  
- Open a pull request with a clear description of the changes and any necessary migration or configuration steps.

---

## License

This project is licensed under your chosen license. Update this section with the specific license (e.g., MIT, Apache 2.0).
