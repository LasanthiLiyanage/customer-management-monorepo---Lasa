# Customer Management Monorepo

Minimal customer management app: an ASP.NET Core Web API backend (controllers, SQLite) and a React + Vite + TypeScript frontend.

## Prerequisites

- .NET 9 SDK
- Node.js 18+ and npm

## Backend

```
cd backend
dotnet run --urls="http://localhost:5000"
```

- Runs on `http://localhost:5000`.
- Uses SQLite (`customers.db`, created automatically on first run via `EnsureCreated()` — there are no EF Core migrations).
- Endpoints:
  - `GET /api/customers`
  - `POST /api/customers`
  - `PUT /api/customers/{id}`
  - `DELETE /api/customers/{id}`

## Frontend

```
cd frontend
npm install
npm run dev
```

- Dev server runs on `http://localhost:3000`.
- Requests to `/api/*` are proxied to `http://localhost:5000` (see `vite.config.ts`), so start the backend first — the frontend's `/api` calls won't resolve otherwise.

## Architecture

**Backend: attribute-routed controllers + an interface-backed service layer, no repository layer.**

- `Controllers/CustomersController.cs` is HTTP-only: it maps each verb to an `ICustomerService` call and translates the result into a status code (`200`/`201`/`400`/`404`/`409`). It doesn't touch `AppDbContext` or know about SQLite.
- `Services/ICustomerService.cs` + `Services/CustomerService.cs` own the business rules — required-field validation, case-insensitive duplicate-email checks, and persistence via `AppDbContext`. It reports outcomes through `CustomerResult` (`Services/CustomerResult.cs`) — a small result type with named states (`Ok`, `Invalid`, `Conflict`, `NotFoundResult`) — rather than throwing exceptions for expected outcomes like validation failure or a duplicate email.
- `ICustomerService` is registered in DI (`AddScoped<ICustomerService, CustomerService>()` in `Program.cs`) so the controller depends on the abstraction, not the concrete class — the controller can be tested against a fake/mock `ICustomerService` without a database, and `CustomerService` can be tested without ASP.NET Core in the loop.
- No repository/unit-of-work on top of `CustomerService`: EF Core's `DbSet`/`AppDbContext` already fills that role for a single entity, so a repository interface here would just be a same-shaped wrapper with one implementation — the interface boundary that actually earns its keep at this scope is the service layer (business rules vs. HTTP), not persistence.
- Given the time box, this is the layering that pays for itself: `Program.cs` only wires the host, the controller only shapes HTTP responses, and the service is the one place validation/duplicate-email rules live — so a future rule change or a second consumer (a background job, a CLI) doesn't require touching the controller at all.

**Frontend: local component state, no global store/router.**

- `useState`/`useEffect` in `App.tsx`, no Redux/Zustand/React Query — there's one list, one form, and one data source, so a global store would add ceremony with nothing to coordinate.
- `CustomerForm` is one component reused for both create and edit (switches on whether a `customer` prop is passed), rather than two near-duplicate forms.

## Assumptions

- A single `Customer` entity (`FirstName`, `LastName`, `Email`, `DateCreated`, `Guid Id`) is sufficient scope; no related entities (addresses, orders, etc.).
- Email is the uniqueness key for a customer, enforced case-insensitively (`admin@x.com` and `Admin@X.com` collide) at the API layer rather than via a DB unique index/collation.
- Local development only: SQLite + `EnsureCreated()` is acceptable for now; no need for migrations, a production-grade database, or environment-based configuration.
- The dev-only CORS policy (`AllowAnyOrigin/AnyMethod/AnyHeader`) is enabled unconditionally. It isn't actually required for the Vite proxy path (the browser sees same-origin requests), but is left in to allow hitting the API directly on port 5000. It should be scoped down before any real deployment.
- No authentication/authorization — anything that can reach the API can read/write all customer data.
- Frontend stays a single page with a plain stylesheet and no CSS framework/router, matching the minimal scope of the original scaffold.

## Known gaps / intentionally incomplete

- No automated tests (backend or frontend).
- No pagination/sorting/filtering on `GET /api/customers` — the whole table is returned every call.
- No optimistic concurrency handling on `PUT` — if two clients edit the same customer at once, last write wins.
- Validation only checks that fields are non-blank; there's no email format check on either the API or the form.
- No delete confirmation in the UI — clicking "Delete" removes the customer immediately.
- The Delete button has no in-flight/disabled state, unlike the form's Create/Save button.
