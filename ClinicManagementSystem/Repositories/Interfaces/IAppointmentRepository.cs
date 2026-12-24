using ClinicManagementSystem.Entities;

namespace ClinicManagementSystem.Repositories.Interfaces;

public interface IAppointmentRepository : IGenericRepository<Appointment, int>
{
    Task<IEnumerable<Appointment>> GetAllWithDetailsAsync(CancellationToken ct = default);
    Task<Appointment?> GetByIdWithDetailsAsync(int id, CancellationToken ct = default);
    Task<IEnumerable<Appointment>> GetByPatientIdAsync(int patientId, CancellationToken ct = default);
    Task<bool> HasOverlappingAppointmentAsync(int patientId, DateTime startTime, DateTime endTime, CancellationToken ct = default);
    Task<bool> HasAnyForPatientAsync(int patientId, CancellationToken ct = default);
    Task<bool> HasUpcomingForDoctorAsync(int doctorId, DateTime from, CancellationToken ct = default);
}
