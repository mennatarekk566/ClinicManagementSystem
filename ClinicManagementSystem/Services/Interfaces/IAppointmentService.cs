using ClinicManagementSystem.DTOs.Appointments;

namespace ClinicManagementSystem.Services.Interfaces;

public interface IAppointmentService
{
    Task<IEnumerable<AppointmentDto>> GetAllAsync(CancellationToken ct = default);
    Task<AppointmentDto?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<AppointmentDto> CreateAsync(CreateAppointmentDto dto, CancellationToken ct = default);
}
