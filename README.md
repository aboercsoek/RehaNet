# RehaNet Platform

RehaNet is a modern, modular platform designed for training purposes. It features a collaborative environment with modules for user management, a resource library, and a real-time interactive whiteboard. The project is built on a clean, scalable architecture using .NET, ASP.NET Core, and Blazor.

## Architectural Principles

The application is built following modern and established architectural principles to ensure high code quality, maintainability, and extensibility.

  * **Domain-Driven Design (DDD)**: The application's structure is strongly oriented towards DDD principles.

      * [cite\_start]**Bounded Contexts**: The software is divided into clearly defined business domains such as **User Management**, **Library Management**, and **Whiteboard Collaboration**[cite: 1, 2]. [cite\_start]This is reflected directly in the solution's folder structure[cite: 1, 2].
      * **Layered Structure**: The project follows a clear separation into Domain, Application, Infrastructure, and Presentation layers.

  * **Event-Driven Architecture (EDA)**: The system utilizes an event-driven approach to achieve loose coupling between modules. This enhances maintainability and testability, as changes in one module do not directly impact others.

  * **N-Tier Layered Architecture**: The fundamental structure follows a classic layered model to clearly separate concerns.

    ```
    ┌─────────────────────────────────────┐
    │          Presentation Layer         │  ← Blazor Server/WebAssembly
    ├─────────────────────────────────────┤
    │          Application Layer          │  ← ASP.NET Core Web API
    ├─────────────────────────────────────┤
    │           Business Layer            │  ← Domain Services & Logic
    ├─────────────────────────────────────┤
    │         Data Access Layer           │  ← Entity Framework Core
    ├─────────────────────────────────────┤
    │           Database Layer            │  ← MS SQL Server
    └─────────────────────────────────────┘
    ```

## Technology Stack

### Frontend

  * **Framework**: Hybrid Blazor strategy, combining Blazor Server for secure operations and Blazor WebAssembly for highly interactive components like the digital whiteboard.
  * **Real-time Communication**: SignalR for live collaboration features.
  * **UI/UX**: Bootstrap and/or Tailwind CSS for responsive UI components.
  * **Accessibility**: WCAG 2.1 AA compliance to ensure usability with screen readers and keyboard navigation.

### Backend

  * **Framework**: ASP.NET Core 8.0+.
  * **API Design**: A combination of RESTful Web API controllers and Minimal APIs.
  * **API Documentation**: OpenAPI/Swagger for automatic API documentation generation.
  * **Background Jobs**: Background Services for scheduled tasks.

### Database

  * **System**: Microsoft SQL Server.
  * **Data Access**: Entity Framework Core with a Code-First approach.

### Security

  * **Authentication**: ASP.NET Core Identity with JWT Tokens.
  * **Authorization**: Policy-based, role-based, and claims-based authorization.
  * **Data Privacy**: GDPR-compliant measures such as data encryption and audit logs.

## Solution Structure

The repository is organized into a clean, modular structure that reflects the architecture.

  * `RehaNet.Solution/`
      * `src/`: Contains the main source code for the application.
          * [cite\_start]`1.Core/`: Includes the domain logic (`Domain`) and application services (`Application`) for each module, as well as the `SharedKernel`[cite: 1].
          * [cite\_start]`2.Infrastructure/`: Contains implementations for persistence, identity, caching, and other external services for both shared infrastructure and individual modules[cite: 2, 3, 4].
          * [cite\_start]`3.ApplicationServices/`: Holds the Web API projects, including an API Gateway and module-specific API endpoints[cite: 3, 5].
          * [cite\_start]`4.Presentation/`: Contains the main Blazor UI host and shared or module-specific Blazor component libraries[cite: 5, 6].
      * `tests/`: A comprehensive suite of testing projects.

## Comprehensive Testing Strategy

The project emphasizes a high level of quality through a multi-layered testing strategy.

  * [cite\_start]**Unit Tests**: Isolated tests for components across all layers[cite: 7, 8, 9, 10, 11, 12, 13].
  * [cite\_start]**Integration Tests**: Tests for component integration within layers, such as database integration [cite: 14][cite\_start], application service integration [cite: 16][cite\_start], and cross-module interactions[cite: 17, 18].
  * [cite\_start]**End-to-End (E2E) Tests**: Workflow tests simulating complete user journeys and scenarios[cite: 19, 20].
  * **Specialized Tests**:
      * [cite\_start]**Performance Tests**: Including load and stress testing[cite: 20, 21].
      * [cite\_start]**Accessibility Tests**: For WCAG compliance[cite: 21].
  * **Test Support**:
      * [cite\_start]**Test Utilities**: Shared infrastructure and helpers for testing[cite: 22, 23].
      * [cite\_start]**Test Data**: A dedicated project for managing test data, fixtures, and database seeding scripts[cite: 24, 25, 26, 27].

## Getting Started

To get a local copy up and running, follow these steps.

### Prerequisites

  * .NET 8.0 SDK or later
  * Visual Studio 2022
  * Microsoft SQL Server (Express or Developer edition)
  * Docker (optional, for containerized deployment)

### Installation

1.  Clone the repo
    ```sh
    git clone https://github.com/your_username/RehaNet.git
    ```
2.  Navigate to the solution directory and restore NuGet packages.
    ```sh
    dotnet restore RehaNet.sln
    ```
3.  Update the database connection string in `appsettings.json`.
4.  Apply Entity Framework migrations:
    ```sh
    dotnet ef database update
    ```
5.  Run the application from Visual Studio or using the .NET CLI.

## DevOps & Toolchain

The project is managed using a modern DevOps toolchain to ensure efficient and reliable development workflows.

  * **Platform**: Azure DevOps.
  * **Version Control**: Git (in Azure Repos).
  * **Process Management**: Azure Boards for managing the product backlog, sprints, and user stories.
  * **CI/CD**: Azure Pipelines for automated builds, testing, and deployments.
  * **Deployment**: Container-based deployment via Docker.
  * **Monitoring**: Application Insights, structured logging with Serilog, and Health Checks.

## License

Distributed under the MIT License. See `LICENSE.txt` for more information.