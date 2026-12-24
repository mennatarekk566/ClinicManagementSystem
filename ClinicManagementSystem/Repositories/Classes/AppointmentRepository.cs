using ClinicManagementSystem.Contexts;
using ClinicManagementSystem.Entities;
using ClinicManagementSystem.Entities.Enums;
using ClinicManagementSystem.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ClinicManagementSystem.Repositories.Classes;

public class AppointmentRepository : GenericRepository<Appointment, int>, IAppointmentRepository
{
    private readonly ClinicDbContext _dbContext;

    public AppointmentRepository(ClinicDbContext dbContext) : base(dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IEnumerable<Appointment>> GetAllWithDetailsAsync(CancellationToken ct = default)
    {
        return await _dbContext.Appointments
            .AsNoTracking()
            .Include(a => a.Patient)
            .Include(a => a.Doctor)
            .OrderBy(a => a.StartTime)
            .ToListAsync(ct);
    }

    public async Task<Appointment?> GetByIdWithDetailsAsync(int id, CancellationToken ct = default)
    {
        return await _dbContext.Appointments
            .Include(a => a.Patient)
            .Include(a => a.Doctor)
            .FirstOrDefaultAsync(a => a.Id == id, ct);
    }

    public async Task<IEnumerable<Appointment>> GetByPatientIdAsync(int patientId, CancellationToken ct = default)
    {
        return await _dbContext.Appointments
            .AsNoTracking()
            .Include(a => a.Patient)
            .Include(a => a.Doctor)
            .Where(a => a.PatientId == patientId)
            .OrderBy(a => a.StartTime)
            .ToListAsync(ct);
    }

    public async Task<bool> HasOverlappingAppointmentAsync(int patientId, DateTime startTime, DateTime endTime, CancellationToken ct = default)
    {
        return await _dbContext.Appointments.AnyAsync(a =>
            a.PatientId == patientId &&
            a.Status == AppointmentStatus.Scheduled &&
            a.StartTime < endTime &&
            startTime < a.EndTime, ct);
    }

    public async Task<bool> HasAnyForPatientAsync(int patientId, CancellationToken ct = default)
    {
        return await _dbContext.Appointments.AnyAsync(a => a.PatientId == patientId, ct);
    }

    public async Task<bool> HasUpcomingForDoctorAsync(int doctorId, DateTime from, CancellationToken ct = default)
    {
        return await _dbContext.Appointments.AnyAsync(a =>
            a.DoctorId == doctorId &&
            a.Status == AppointmentStatus.Scheduled &&
            a.StartTime >= from, ct);
    }
}
