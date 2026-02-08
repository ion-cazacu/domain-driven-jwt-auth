Domain-Driven authentication system using JWT and ASP.NET Core Identity

🚀 Project Overview

It includes built-in ASP.NET Core Identity for user management and JWT authentication with refresh tokens for secure, stateless authorization.

The project is configured to use PostgreSQL as its primary database.

🗄️ Database Setup

The project uses Entity Framework Core migrations to manage the database schema.

From the root project directory, run the following commands to create and update the database:

dotnet ef database update --context AppIdentityDbContext --project .\Web.Api.Infrastructure\ --startup-project .\Web.Api\
dotnet ef database update --context AppDbContext --project .\Web.Api.Infrastructure\ --startup-project .\Web.Api\

▶️ Running the Application
Using Visual Studio

Open the solution file DomainDriverJwtAuth.sln in Visual Studio.
Restore dependencies, build the solution, and run the Web API project.

🧪 API Exploration with Swagger

Swagger (OpenAPI) is enabled out of the box to make it easy to discover and test endpoints.

🔐 Available Endpoints

The API currently exposes the following core endpoints:

POST /api/employee
Creates a new employee record (requires authentication).

POST /api/auth/sign-in
Authenticates a user and returns an access token and refresh token.

POST /api/auth/refresh-token
Issues a new access token using a valid refresh token.

GET /api/protected
A secured endpoint used to validate authentication and role-based authorization.
