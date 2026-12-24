using ClinicManagementSystem.Contexts;
using ClinicManagementSystem.Entities;
using ClinicManagementSystem.Entities.Enums;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace ClinicManagementSystem.DataSeeding;

public static class ClinicDataSeeder
{
    public static async Task SeedAsync(ClinicDbContext dbContext, string folderPath, ILogger logger, CancellationToken ct = default)
    {

        if (!await dbContext.Clinics.AnyAsync())
        {
            var clinics = LoadFromJson<Clinic>(folderPath, "clinics.json");
            dbContext.Clinics.AddRange(clinics);
            logger.LogInformation($"Seeded {clinics.Count} Clinic");
        }

        if (!await dbContext.Doctors.AnyAsync())
        {
            var doctors = LoadFromJson<Doctor>(folderPath, "doctors.json");
            dbContext.Doctors.AddRange(doctors);
            logger.LogInformation($"Seeded {doctors.Count} Doctors");
        }

        if (!await dbContext.Patients.AnyAsync())
        {
            var patients = LoadFromJson<Patient>(folderPath, "patients.json");
            dbContext.Patients.AddRange(patients);
            logger.LogInformation($"Seeded {patients.Count} Patients");
        }

        if (dbContext.ChangeTracker.HasChanges())
        {
            await dbContext.SaveChangesAsync(ct);
        }

        if (!await dbContext.Appointments.AnyAsync())
        {
            var patientIds = await dbContext.Patients.OrderBy(p => p.Id).Select(p => p.Id).Take(2).ToListAsync(ct);
            var doctorIds = await dbContext.Doctors.OrderBy(d => d.Id).Select(d => d.Id).Take(2).ToListAsync(ct);

            if (patientIds.Count > 0 && doctorIds.Count > 1)
            {
                var upcomingStart = DateTime.UtcNow.Date.AddDays(1).AddHours(9);
                var pastStart = DateTime.UtcNow.Date.AddDays(-7).AddHours(11);

                var appointments = new List<Appointment>
                {
                    new()
                    {
                        PatientId = patientIds[0],
                        DoctorId = doctorIds[0],
                        StartTime = upcomingStart,
                        EndTime = upcomingStart.AddMinutes(30),
                        Status = AppointmentStatus.Scheduled
                    },
                    new()
                    {
                        PatientId = patientIds[0],
                        DoctorId = doctorIds[1],
                        StartTime = pastStart,
                        EndTime = pastStart.AddMinutes(30),
                        Status = AppointmentStatus.Completed
                    }
                };

                dbContext.Appointments.AddRange(appointments);
                logger.LogInformation($"Seeded {appointments.Count} Appointments");
                await dbContext.SaveChangesAsync(ct);
            }
        }

    }

    private static List<T> LoadFromJson<T>(string folderPath, string fileName)
    {
        var fullPath = Path.Combine(folderPath, fileName);
        if (!File.Exists(fullPath)) throw new FileNotFoundException($"Seed file not found: {fullPath}");

        var options = new JsonSerializerOptions() { PropertyNameCaseInsensitive = true };
        return JsonSerializer.Deserialize<List<T>>(File.ReadAllText(fullPath), options) ?? [];
    }
}
