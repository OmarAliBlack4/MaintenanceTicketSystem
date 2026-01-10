# Maintenance Ticket System

A full-stack maintenance ticket management system built with .NET 8.0 backend and Angular 17 frontend.

## Table of Contents

- [Prerequisites](#prerequisites)
- [How to Run the Backend Locally](#how-to-run-the-backend-locally)
- [How to Run the Angular Frontend Locally](#how-to-run-the-angular-frontend-locally)
- [API Request Examples](#api-request-examples)
- [Architectural and Design Decisions](#architectural-and-design-decisions)
- [Frontend Structure and State Handling](#frontend-structure-and-state-handling)

## Prerequisites

### Backend Requirements
- .NET 8.0 SDK
- SQL Server (LocalDB or SQL Server Express)
- Visual Studio 2022 or VS Code with C# extension

### Frontend Requirements
- Node.js (v18 or higher)
- npm (v9 or higher)
- Angular CLI 17

## How to Run the Backend Locally

1. **Navigate to the backend project directory:**
   ```bash
   cd MaintenanceTicketSystem.PL/MaintenanceTicketSystem.PL
   ```

2. **Update the database connection string** (if needed):
   - Open `appsettings.json`
   - Verify the connection string matches your SQL Server instance:
     ```json
     "ConnectionStrings": {
       "DefaultConnection": "Server=.;Database=MaintenanceTicketDb;Trusted_Connection=true;TrustServerCertificate=true"
     }
     ```

3. **Apply database migrations:**
   ```bash
   dotnet ef database update --project ../MaintenanceTicketSystem.DAL
   ```
   Or if you need to create migrations:
   ```bash
   dotnet ef migrations add YourMigrationName --project ../MaintenanceTicketSystem.DAL --startup-project .
   ```

4. **Run the backend:**
   ```bash
   dotnet run
   ```
   Or use Visual Studio and press F5.

5. **The API will be available at:**
   - HTTPS: `https://localhost:7016`
   - HTTP: `http://localhost:5152`
   - Swagger UI: `https://localhost:7016/swagger`

6. **Default Admin Account:**
   - Email: `admin@system.com`
   - Username: `admin`
   - Password: `Admin@123`

## How to Run the Angular Frontend Locally

1. **Navigate to the frontend project directory:**
   ```bash
   cd MaintenanceTicketSystem
   ```

2. **Install dependencies:**
   ```bash
   npm install
   ```

3. **Start the development server:**
   ```bash
   npm start
   ```
   Or:
   ```bash
   ng serve
   ```

4. **The application will be available at:**
   - `http://localhost:4200`

5. **Note:** Make sure the backend is running before using the frontend, as it makes API calls to `https://localhost:7016`.

## API Request Examples

### Authentication Endpoints

#### 1. Register a New User

**cURL:**
```bash
curl -X POST https://localhost:7016/api/Auth/register \
  -H "Content-Type: application/json" \
  -d '{
    "userName": "john_doe",
    "email": "john@example.com",
    "password": "Password123",
    "fullName": "John Doe",
    "role": "User"
  }'
```

**Postman:**
- Method: `POST`
- URL: `https://localhost:7016/api/Auth/register`
- Headers: `Content-Type: application/json`
- Body (raw JSON):
  ```json
  {
    "userName": "john_doe",
    "email": "john@example.com",
    "password": "Password123",
    "fullName": "John Doe",
    "role": "User"
  }
  ```

#### 2. Login

**cURL:**
```bash
curl -X POST https://localhost:7016/api/Auth/login \
  -H "Content-Type: application/json" \
  -d '{
    "userName": "admin",
    "password": "Admin@123"
  }'
```

**Postman:**
- Method: `POST`
- URL: `https://localhost:7016/api/Auth/login`
- Headers: `Content-Type: application/json`
- Body (raw JSON):
  ```json
  {
    "userName": "admin",
    "password": "Admin@123"
  }
  ```

**Response:**
```json
{
  "message": "logged in successfully",
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..."
}
```

#### 3. Get All Users

**cURL:**
```bash
curl -X GET https://localhost:7016/api/Auth/users \
  -H "Content-Type: application/json"
```

**Postman:**
- Method: `GET`
- URL: `https://localhost:7016/api/Auth/users`
- Headers: `Content-Type: application/json`

### Ticket Endpoints (Require Authentication)

**Note:** All ticket endpoints require a Bearer token. Include the token from the login response in the Authorization header.

#### 4. Get All Tickets

**cURL:**
```bash
curl -X GET "https://localhost:7016/api/Tickets?status=0&priority=1" \
  -H "Authorization: Bearer YOUR_TOKEN_HERE" \
  -H "Content-Type: application/json"
```

**Postman:**
- Method: `GET`
- URL: `https://localhost:7016/api/Tickets?status=0&priority=1`
- Headers:
  - `Authorization: Bearer YOUR_TOKEN_HERE`
  - `Content-Type: application/json`

**Query Parameters:**
- `status` (optional): 0 = Open, 1 = InProgress, 2 = Resolved, 3 = Closed
- `priority` (optional): 0 = Low, 1 = Medium, 2 = High, 3 = Critical

#### 5. Get Ticket by ID

**cURL:**
```bash
curl -X GET https://localhost:7016/api/Tickets/{ticket-id} \
  -H "Authorization: Bearer YOUR_TOKEN_HERE" \
  -H "Content-Type: application/json"
```

**Postman:**
- Method: `GET`
- URL: `https://localhost:7016/api/Tickets/{ticket-id}`
- Headers:
  - `Authorization: Bearer YOUR_TOKEN_HERE`
  - `Content-Type: application/json`

#### 6. Create a New Ticket

**cURL:**
```bash
curl -X POST https://localhost:7016/api/Tickets \
  -H "Authorization: Bearer YOUR_TOKEN_HERE" \
  -H "Content-Type: application/json" \
  -d '{
    "title": "Network connectivity issue",
    "description": "Unable to connect to the server",
    "priority": 2
  }'
```

**Postman:**
- Method: `POST`
- URL: `https://localhost:7016/api/Tickets`
- Headers:
  - `Authorization: Bearer YOUR_TOKEN_HERE`
  - `Content-Type: application/json`
- Body (raw JSON):
  ```json
  {
    "title": "Network connectivity issue",
    "description": "Unable to connect to the server",
    "priority": 2
  }
  ```

**Priority Values:**
- 0 = Low
- 1 = Medium
- 2 = High
- 3 = Critical

#### 7. Assign Engineer to Ticket

**cURL:**
```bash
curl -X PATCH https://localhost:7016/api/Tickets/{ticket-id}/assign/{engineer-id} \
  -H "Authorization: Bearer YOUR_TOKEN_HERE" \
  -H "Content-Type: application/json"
```

**Postman:**
- Method: `PATCH`
- URL: `https://localhost:7016/api/Tickets/{ticket-id}/assign/{engineer-id}`
- Headers:
  - `Authorization: Bearer YOUR_TOKEN_HERE`
  - `Content-Type: application/json`

#### 8. Change Ticket Status

**cURL:**
```bash
curl -X PATCH https://localhost:7016/api/Tickets/{ticket-id}/status \
  -H "Authorization: Bearer YOUR_TOKEN_HERE" \
  -H "Content-Type: application/json" \
  -d '{
    "newStatus": 1
  }'
```

**Postman:**
- Method: `PATCH`
- URL: `https://localhost:7016/api/Tickets/{ticket-id}/status`
- Headers:
  - `Authorization: Bearer YOUR_TOKEN_HERE`
  - `Content-Type: application/json`
- Body (raw JSON):
  ```json
  {
    "newStatus": 1
  }
  ```

**Status Values:**
- 0 = Open
- 1 = InProgress
- 2 = Resolved
- 3 = Closed

#### 9. Add Comment to Ticket

**cURL:**
```bash
curl -X POST https://localhost:7016/api/Tickets/{ticket-id}/comments \
  -H "Authorization: Bearer YOUR_TOKEN_HERE" \
  -H "Content-Type: application/json" \
  -d '{
    "content": "Working on this issue now"
  }'
```

**Postman:**
- Method: `POST`
- URL: `https://localhost:7016/api/Tickets/{ticket-id}/comments`
- Headers:
  - `Authorization: Bearer YOUR_TOKEN_HERE`
  - `Content-Type: application/json`
- Body (raw JSON):
  ```json
  {
    "content": "Working on this issue now"
  }
  ```

#### 10. Upload Attachment to Ticket

**cURL:**
```bash
curl -X POST https://localhost:7016/api/Tickets/{ticket-id}/attachments \
  -H "Authorization: Bearer YOUR_TOKEN_HERE" \
  -F "file=@/path/to/your/file.pdf"
```

**Postman:**
- Method: `POST`
- URL: `https://localhost:7016/api/Tickets/{ticket-id}/attachments`
- Headers:
  - `Authorization: Bearer YOUR_TOKEN_HERE`
- Body: Select `form-data`
  - Key: `file` (type: File)
  - Value: Select your file

## Architectural and Design Decisions

### Backend Architecture

The backend follows a **3-layer architecture** pattern:

1. **Presentation Layer (PL)** - `MaintenanceTicketSystem.PL`
   - Contains API controllers
   - Handles HTTP requests/responses
   - Manages authentication/authorization middleware
   - Configures CORS, Swagger, and dependency injection

2. **Business Logic Layer (BLL)** - `MaintenanceTicketSystem.BLL`
   - Contains service interfaces and implementations
   - Implements business rules and validation
   - Handles DTOs (Data Transfer Objects) for API contracts
   - Services: `AuthService`, `TicketService`

3. **Data Access Layer (DAL)** - `MaintenanceTicketSystem.DAL`
   - Contains Entity Framework DbContext
   - Defines domain models (User, Ticket, TicketComment, etc.)
   - Manages database migrations
   - Uses Code-First approach with EF Core

### Key Design Decisions

1. **JWT Authentication:**
   - Secure token-based authentication
   - Tokens stored in localStorage on frontend
   - Bearer token authentication for protected endpoints

2. **Identity Framework:**
   - Uses ASP.NET Core Identity for user management
   - Role-based authorization (Admin, Engineer, User)
   - Automatic role seeding on application startup

3. **Entity Framework Core:**
   - Code-First database approach
   - SQL Server as the database provider
   - Migrations for database versioning

4. **CORS Configuration:**
   - Configured to allow requests from `http://localhost:4200` (Angular dev server)
   - Supports credentials for authenticated requests

5. **Swagger/OpenAPI:**
   - API documentation available at `/swagger`
   - JWT Bearer token support in Swagger UI
   - Interactive API testing interface

6. **File Upload Handling:**
   - Attachments stored in `wwwroot/uploads` directory
   - Supports file uploads via multipart/form-data

7. **Dependency Injection:**
   - Services registered with scoped lifetime
   - Interface-based design for testability

## Frontend Structure and State Handling

### Project Structure

```
MaintenanceTicketSystem/
├── src/
│   ├── app/
│   │   ├── components/          # Feature components
│   │   │   ├── login/           # Login component
│   │   │   ├── ticket-list/     # Ticket listing component
│   │   │   └── ticket-details/  # Ticket detail view component
│   │   ├── models/              # TypeScript interfaces/models
│   │   │   ├── auth.ts          # Authentication models
│   │   │   └── ticket.ts        # Ticket models
│   │   ├── services/            # Angular services
│   │   │   ├── auth.service.ts  # Authentication service
│   │   │   └── ticket.service.ts # Ticket management service
│   │   ├── app-routing.module.ts # Route configuration
│   │   ├── app.module.ts        # Root module
│   │   └── app.component.*      # Root component
│   └── ...
```

### State Handling

The frontend uses a **service-based state management** approach:

#### 1. **Authentication State**
- **Storage:** JWT token stored in `localStorage`
- **Service:** `AuthService`
- **Methods:**
  - `login()` - Authenticates user and stores token
  - `logout()` - Removes token from localStorage
  - `getToken()` - Retrieves stored token
- **Token Usage:** Automatically included in HTTP headers via `TicketService.getHeaders()`

#### 2. **Ticket State**
- **Storage:** Component-level state (no global state management library)
- **Service:** `TicketService`
- **State Management Pattern:**
  - Each component maintains its own local state
  - Services handle API communication
  - Components subscribe to observables for reactive updates
  - State refreshed by calling service methods

#### 3. **Component State Management**

**TicketListComponent:**
```typescript
tickets: TicketSummary[] = [];           // List of tickets
selectedStatus?: TicketStatus;           // Filter state
selectedPriority?: TicketPriority;       // Filter state
newTicket = { ... };                     // Form state
alertMessage: string | null = null;      // UI feedback state
```

**State Flow:**
1. Component initializes → calls `loadTickets()`
2. Service makes HTTP request → returns Observable
3. Component subscribes → updates local `tickets` array
4. UI re-renders with new data

#### 4. **HTTP Interceptors**
- Not currently implemented, but token is manually added via `getHeaders()` method
- Could be enhanced with an HTTP interceptor for automatic token injection

#### 5. **Reactive Programming**
- Uses RxJS Observables for async operations
- Components subscribe to service methods
- Automatic unsubscription handled by Angular (in most cases)

### Routing

**Routes:**
- `/login` - Login page
- `/tickets` - Ticket list view
- `/tickets/:id` - Ticket detail view
- `/` - Redirects to `/login`

### Key Frontend Technologies

- **Angular 17** - Framework
- **RxJS** - Reactive programming
- **Bootstrap 5** - UI styling
- **TypeScript** - Type safety
- **Angular Forms** - Form handling (ReactiveFormsModule)

### Future State Management Considerations

For larger applications, consider:
- **NgRx** - For complex state management
- **Akita** - Lightweight state management
- **Angular Signals** (Angular 16+) - Built-in reactive primitives

---

## Project Structure Overview

```
MaintenanceTicketSystem/
├── MaintenanceTicketSystem/              # Angular Frontend
│   ├── src/
│   │   └── app/
│   └── package.json
│
└── MaintenanceTicketSystem.PL/          # .NET Backend
    ├── MaintenanceTicketSystem.PL/      # Presentation Layer
    │   ├── Controllers/
    │   ├── Program.cs
    │   └── appsettings.json
    ├── MaintenanceTicketSystem.BLL/    # Business Logic Layer
    │   ├── Services/
    │   └── DTOs/
    └── MaintenanceTicketSystem.DAL/     # Data Access Layer
        ├── Context/
        ├── Models/
        └── Migrations/
```

---

## Troubleshooting

### Backend Issues

- **Database connection errors:** Verify SQL Server is running and connection string is correct
- **Port conflicts:** Change ports in `launchSettings.json` or `appsettings.json`
- **Migration errors:** Ensure Entity Framework tools are installed: `dotnet tool install --global dotnet-ef`

### Frontend Issues

- **CORS errors:** Ensure backend CORS is configured for `http://localhost:4200`
- **API connection errors:** Verify backend is running on `https://localhost:7016`
- **Token expiration:** Re-login to get a new token

---

## License

This project is for educational/demonstration purposes.
