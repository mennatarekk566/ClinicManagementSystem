# ClinicManagementSystem

ASP.NET Core Web API for a clinic: clinics, doctors, patients and appointments.
EF Core (SQL Server), repository and service layers, AutoMapper, Swagger, and a global exception handler that turns `AppException` into a problem response.

## Run it

1. Check the connection string in `appsettings.json` (default: LocalDB, database `ClinicManagementSystem`).
2. Apply the migrations:

```
dotnet ef database update
```

3. Run it:

```
dotnet run
```

Swagger opens at **http://localhost:5282/swagger**. The app also applies pending migrations and seeds the database on startup, so a plain `dotnet run` works too.

Seed data: 5 clinics, 8 doctors, 6 patients, and 2 appointments - patient 1 has a Scheduled appointment tomorrow with doctor 1 and a Completed one last week with doctor 2.

## Session 03: appointments and the four rules

| # | Rule | Request | Where it is enforced |
|---|------|---------|----------------------|
| 1 | A patient cannot hold two overlapping **Scheduled** appointments → 409 | `POST /api/appointments` | `AppointmentService.CreateAsync` calls `IAppointmentRepository.HasOverlappingAppointmentAsync` (the `StartTime < newEnd && newStart < EndTime` check over that patient's `Scheduled` appointments) and throws `ConflictException` |
| 2 | A patient's appointment history, 404 for an unknown patient | `GET /api/patients/{id}/appointments` | `PatientService.GetAppointmentsAsync` looks the patient up first and throws `NotFouncException`, then returns `IAppointmentRepository.GetByPatientIdAsync` |
| 3 | A patient with appointments cannot be deleted → 409 | `DELETE /api/patients/{id}` | `PatientService.DeleteAsync` calls `IAppointmentRepository.HasAnyForPatientAsync` and throws `ConflictException`; the patient foreign key is also `DeleteBehavior.Restrict` in `AppointmentConfigurations` |
| 4 | A doctor with upcoming appointments cannot be deleted → 409 | `DELETE /api/doctors/{id}` | `DoctorService.DeleteAsync` calls `IAppointmentRepository.HasUpcomingForDoctorAsync(id, DateTime.UtcNow)` and throws `ConflictException` |

Rule 1 only counts `Scheduled` appointments, so a cancelled or completed slot can be booked again.
The doctor foreign key cascades, so a doctor with only past appointments can be deleted and their old appointment rows go with them.

## Requests that show each 409 and 404

```
POST http://localhost:5282/api/appointments
{ "patientId": 1, "doctorId": 2, "startTime": "<tomorrow>T09:15:00", "durationMinutes": 30 }
```

→ 409 `patient 1 already has a scheduled appointment in that time`

```
GET http://localhost:5282/api/patients/999/appointments
```

→ 404 `patient with id: 999 was not found`

```
DELETE http://localhost:5282/api/patients/1
```

→ 409 `patient 1 has appointments and cannot be deleted`

```
DELETE http://localhost:5282/api/doctors/1
```

→ 409 `doctor 1 has upcoming appointments and cannot be deleted`, while `DELETE /api/doctors/2` (only a past appointment) returns 204.

## What was added in Session 03

```
Entities/Appointment.cs, Entities/Enums/AppointmentStatus.cs
Configurations/AppointmentConfigurations.cs
Repositories/IAppointmentRepository, AppointmentRepository
Services/IAppointmentService, AppointmentService
DTOs/Appointments/AppointmentDto, CreateAppointmentDto
Controllers/AppointmentsController.cs
Migrations/<timestamp>_AddAppointmentEntity.cs
```

Existing files touched: `ClinicDbContext` (DbSet), `Patient` and `Doctor` (navigation), `MappingProfile`, `PatientService`/`IPatientService`, `DoctorService`, `PatientsController` (history endpoint), `Program.cs` (DI), `ClinicDataSeeder` (appointment seed), `ClinicManagementSystem.http`.
