# Smart Parking System

ASP.NET Core Web API starter implementation for a smart parking platform based on the provided ER model.

## Solution Structure

```text
SmartParkingSystem.sln
src/
  SmartParking.Api
  SmartParking.Application
  SmartParking.Domain
  SmartParking.Infrastructure
docs/
docker-compose.yml
```

## Implemented Modules

- Authentication with JWT
- Role-based authorization
- Parking location management
- Parking slot management
- Time slot management
- Slot availability search
- Booking creation, listing, and cancellation
- Payment recording and booking confirmation
- Entry and exit operations
- Database seeding for roles, admin user, time slots, and sample parking data

## Default Seed Data

- Admin login:
  - Email: `admin@smartparking.local`
  - Password: `Admin@123`
- Roles:
  - `Admin`
  - `Customer`
- Sample location:
  - `Downtown Central Parking`

## Prerequisites

- .NET SDK 9.0
- Docker Desktop or a reachable SQL Server instance

## Run With Docker SQL Server

Start SQL Server:

```bash
docker compose up -d
```

Run the API:

```bash
dotnet run --project src/SmartParking.Api
```

Run the frontend:

```bash
cd frontend
npm install
npm run dev
```

The API uses the connection string in [appsettings.json](/Users/sainikhilreddyvatti/Desktop/dev/parking-system/src/SmartParking.Api/appsettings.json:1), which points to `localhost:1433`.
The frontend runs on `http://localhost:5173` and talks to the API at `http://localhost:5124`.
Swagger UI is available at `http://localhost:5124/swagger`.

## Notes

- The database is created and updated automatically on startup with EF Core migrations.
- The JWT secret in `appsettings.json` must be replaced before deployment.

## Main Endpoints

- `POST /api/auth/register`
- `POST /api/auth/login`
- `GET /api/locations`
- `GET /api/locations/{locationId}`
- `POST /api/locations`
- `PUT /api/locations/{locationId}`
- `DELETE /api/locations/{locationId}`
- `GET /api/slots`
- `GET /api/slots/{slotId}`
- `GET /api/slots/availability`
- `POST /api/slots`
- `PUT /api/slots/{slotId}`
- `DELETE /api/slots/{slotId}`
- `GET /api/bookings/me`
- `POST /api/bookings`
- `POST /api/bookings/{bookingId}/cancel`
- `POST /api/payments`
- `POST /api/entryexit/check-in`
- `POST /api/entryexit/check-out`
- `GET /api/admin/roles`
- `POST /api/admin/roles`
- `PUT /api/admin/roles/{roleId}`
- `GET /api/admin/users`
- `GET /api/admin/users/{userId}`
- `PUT /api/admin/users/{userId}`
- `GET /api/admin/time-slots`
- `POST /api/admin/time-slots`

## Next Recommended Work

- Add EF Core migrations and versioned database changes
- Add refresh tokens and password reset
- Introduce proper payment gateway integration
- Add tests for booking conflicts and authorization rules
- Add Serilog, Redis, and background notifications
