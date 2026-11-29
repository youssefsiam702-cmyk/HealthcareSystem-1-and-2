# Healthcare System API — Original Implementation

This is a fresh implementation for the Healthcare project, built from scratch around the assignment entities. It uses the same *categories of techniques* demonstrated in the supplied reference repository, but does not copy its source files or project structure.

## Domain
- Patient: Id, Name, DateOfBirth
- Doctor: Id, Name, Specialization
- Appointment: PatientId, DoctorId, AppointmentDate
- Patient ↔ Doctor is many-to-many through Appointment.

## Features
- ASP.NET Core Web API, EF Core, SQLite, async operations.
- DTOs and AutoMapper profiles.
- BaseEntity with Id, IsDeleted, CreateAt, ModifiedAt.
- EF Core SaveChanges interceptor for audit timestamps and soft delete.
- Generic repository for CRUD.
- Patient-specific repository with pagination and name search.
- JWT authentication and ASP.NET Core Identity (register/login).
- Action execution logging, action timing, exception filter.
- Request ID header middleware, request timing middleware, per-IP rate limiting.
- Swagger bearer-token support.

## Open and run
1. Extract the ZIP.
2. Open `HealthcareSystem.sln` in Visual Studio.
3. Restore NuGet packages.
4. Build the solution.
5. Run with Ctrl+F5 and open `/swagger`.
6. The SQLite database `healthcare.db` is created automatically.

Requires .NET 10 SDK.

## Authentication
Register: `POST /api/account/register`
```json
{"email":"student@example.com","password":"Pass123!","fullName":"Healthcare Student"}
```
Login: `POST /api/account/login`
```json
{"email":"student@example.com","password":"Pass123!"}
```
Copy the returned JWT token, click **Authorize** in Swagger, and enter the bearer token. The Patients, Doctors and Appointments controllers require authentication.

## CRUD routes
- Patients: `/api/patients` — GET (supports `pageNumber`, `pageSize`, `searchTerm`), GET `/{id}`, POST, PUT `/{id}`, DELETE `/{id}`.
- Doctors: `/api/doctors` — GET, GET `/{id}`, POST, PUT `/{id}`, DELETE `/{id}`.
- Appointments: `/api/appointments` — GET, GET `/{id}`, POST, PUT `/{id}`, DELETE `/{id}`.

## Important
The JWT key in appsettings.json is a development placeholder. Change it before deployment and do not commit production secrets. This project uses EnsureCreated for simple local startup; if you change the schema later, use EF Core migrations or recreate the development database.
