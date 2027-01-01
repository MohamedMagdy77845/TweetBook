# TweetBook — RESTful Web API & Client SDK

A multi-project **ASP.NET Core 8.0 Web API** solution containerized with **Docker** and **SQL Server 2022**, featuring JWT authentication, a reusable client SDK, a sample consumer, and baseline integration tests.

## Key Features
- **RESTful API Design:** Structured endpoints with versioned DTO contracts and pagination support.
- **Authentication & Authorization:** User registration, login, and protected endpoints secured with **JWT Bearer** tokens.
- **API Documentation:** Interactive **Swagger / OpenAPI** documentation.
- **Reusable Client SDK:** Dedicated client library demonstrated via `TweetBook.Sdk.Sample`.
- **Integration Testing:** Baseline integration tests (`TweetBook_IntegrationTests`) using `WebApplicationFactory`, `EF Core InMemoryDatabase`, `xUnit`, and `FluentAssertions`.
- **Containerized Setup:** One-command startup for both the API and **SQL Server 2022** using Docker Compose.

## Tech Stack
- **Backend:** C#, .NET 8, ASP.NET Core Web API
- **Database & ORM:** SQL Server 2022, Entity Framework Core
- **Security:** JWT Authentication & Authorization
- **Testing:** xUnit, FluentAssertions, Microsoft.AspNetCore.Mvc.Testing (`WebApplicationFactory`), EF Core InMemoryDatabase
- **Documentation:** Swagger / OpenAPI
- **DevOps / Containerization:** Docker, Dockerfile, Docker Compose

## Solution Structure
- `TweetBook` — Main ASP.NET Core Web API project.
- `TweetBook.Constracts` — Request/Response DTOs and API route definitions.
- `TweetBook.Sdk` — Reusable client SDK for consuming the API.
- `TweetBook.Sdk.Sample` — Sample client app demonstrating SDK usage.
- `TweetBook_IntegrationTests` — Baseline integration tests covering authentication, post creation, and retrieval endpoints.

## Getting Started (with Docker)

### Prerequisites
- [Docker Desktop](https://www.docker.com/products/docker-desktop/) installed and running.

### Run the Application
1. Clone the repository:
   ```bash
   git clone [https://github.com/](https://github.com/)MohamedMagdy77845/TweetBook.git
   cd TweetBook