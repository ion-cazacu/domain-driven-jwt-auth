Domain-Driven authentication system using JWT and ASP.NET Core Identity

🗄️ Database Setup

The project is configured to use PostgreSQL as its primary database.

From the root project directory, run the following commands to create and update the database:

dotnet ef database update --context AppIdentityDbContext --project .\Web.Api.Infrastructure\ --startup-project .\Web.Api\
dotnet ef database update --context AppDbContext --project .\Web.Api.Infrastructure\ --startup-project .\Web.Api\

🧪 Available Endpoints

POST /api/employee
Creates a new employee record (requires authentication).

POST /api/auth/sign-in
Authenticates a user and returns an access token and refresh token.

POST /api/auth/refresh-token
Issues a new access token using a valid refresh token.

GET /api/protected
A secured endpoint used to validate authentication and role-based authorization.
