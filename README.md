# Hospital Patient Registration System

This project is a Hospital Patient Registration System built as an ASP.NET Core Web API. It manages patient records, hospital departments, and patient registrations, backed by Entity Framework Core (EF Core) and a SQL Server database.

## Features

- **Patient Management:** Create, read, update, and delete patient records.
- **Registration Tracking:** Manage patient registrations and consultation fees.
- **Department Association:** Associate patients and registrations with hospital departments.
- **RESTful API:** Exposes endpoints to interact with the underlying patient and registration models.
- **Swagger/OpenAPI Support:** Automatically generated API documentation using OpenAPI.

## Tech Stack

- **Framework:** .NET / ASP.NET Core
- **Database ORM:** Entity Framework Core (EF Core)
- **Database:** Microsoft SQL Server
- **JSON Serialization:** Handles object cycles using reference handler configurations.

## Project Structure

- `PatientRegistrationAPI/` - The core Web API project.
  - `Models/` - Contains domain models (`Patient`, `Registration`, `Department`, etc.).
  - `Data/` - Contains the `AppDbContext` for EF Core operations.
  - `Controllers/` - API endpoints for managing the system.
- `HospitalPatientRegistrationSystem/` - The solution and other related projects.

## Setup Instructions

1. Ensure you have the .NET SDK installed.
2. Update the `DefaultConnection` string in `PatientRegistrationAPI/appsettings.json` to point to your local SQL Server instance.
3. Run Entity Framework migrations to create the database:
   ```bash
   dotnet ef database update --project PatientRegistrationAPI
   ```
4. Run the API project:
   ```bash
   dotnet run --project PatientRegistrationAPI
   ```
5. Navigate to the Swagger UI page (usually `https://localhost:<port>/swagger` or similar depending on environment) to explore and test the endpoints.
