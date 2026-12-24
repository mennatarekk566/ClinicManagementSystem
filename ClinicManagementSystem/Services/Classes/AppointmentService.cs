using AutoMapper;
using ClinicManagementSystem.DTOs.Appointments;
using ClinicManagementSystem.Entities;
using ClinicManagementSystem.Entities.Enums;
using ClinicManagementSystem.Exceptions;
using ClinicManagementSystem.Repositories.Interfaces;
using ClinicManagementSystem.Services.Interfaces;

namespace ClinicManagementSystem.Services.Classes;

public class AppointmentService(
    IAppointmentRepository appointmentRepository,
    IGenericRepository<Patient, int> patientRepository,
    IGenericRepository<Doctor, int> doctorRepository,
    IMapper mapper
    ) : IAppointmentService
{
    public async Task<IEnumerable<AppointmentDto>> GetAllAsync(CancellationToken ct = default)
    {
        var appointments = await appointmentRepository.GetAllWithDetailsAsync(ct);
        return mapper.Map<IEnumerable<AppointmentDto>>(appointments);
    }

    public async Task<AppointmentDto?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var appointment = await appointmentRepository.GetByIdWithDetailsAsync(id, ct);
        return mapper.Map<AppointmentDto>(appointment);
    }

    public async Task<AppointmentDto> CreateAsync(CreateAppointmentDto dto, CancellationToken ct = default)
    {
        if (dto.DurationMinutes <= 0)
            throw new AppException("duration minutes must be greater than zero", StatusCodes.Status400BadRequest);

        var patient = await patientRepository.GetByIdAsync(dto.PatientId, ct);
        if (patient is null)
            throw new NotFouncException($"patient with id: {dto.PatientId} was not found");

        var doctor = await doctorRepository.GetByIdAsync(dto.DoctorId, ct);
        if (doctor is null)
            throw new NotFouncException($"doctor with id: {dto.DoctorId} was not found");

        var endTime = dto.StartTime.AddMinutes(dto.DurationMinutes);

        if (await appointmentRepository.HasOverlappingAppointmentAsync(dto.PatientId, dto.StartTime, endTime, ct))
            throw new ConflictException($"patient {dto.PatientId} already has a scheduled appointment in that time");

        var appointment = mapper.Map<Appointment>(dto);
        appointment.EndTime = endTime;
        appointment.Status = AppointmentStatus.Scheduled;

        await appointmentRepository.AddAsync(appointment, ct);

        appointment.Patient = patient;
        appointment.Doctor = doctor;

        return mapper.Map<AppointmentDto>(appointment);
    }
}
