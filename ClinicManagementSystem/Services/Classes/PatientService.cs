using AutoMapper;
using ClinicManagementSystem.DTOs.Appointments;
using ClinicManagementSystem.DTOs.Patients;
using ClinicManagementSystem.Entities;
using ClinicManagementSystem.Exceptions;
using ClinicManagementSystem.Repositories.Interfaces;
using ClinicManagementSystem.Services.Interfaces;

namespace ClinicManagementSystem.Services.Classes;

public class PatientService(
    IGenericRepository<Patient, int> patientRepository,
    IAppointmentRepository appointmentRepository,
    IMapper mapper
    ) : IPatientService
{
    public async Task<IEnumerable<PatientDto>> GetAllAsync(CancellationToken ct = default)
    {
        var patients = await patientRepository.GetAllAsync(ct);

        return mapper.Map<IEnumerable<PatientDto>>(patients);
    }

    public async Task<PatientDto?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var patient = await patientRepository.GetByIdAsync(id, ct);
        return mapper.Map<PatientDto>(patient);
    }

    public async Task<IEnumerable<AppointmentDto>> GetAppointmentsAsync(int id, CancellationToken ct = default)
    {
        if (await patientRepository.GetByIdAsync(id, ct) is null)
            throw new NotFouncException($"patient with id: {id} was not found");

        var appointments = await appointmentRepository.GetByPatientIdAsync(id, ct);

        return mapper.Map<IEnumerable<AppointmentDto>>(appointments);
    }

    public async Task<PatientDto> CreateAsync(CreatePatientDto dto, CancellationToken ct = default)
    {
        if (await patientRepository.AnyAsync(P => P.Phone == dto.Phone))
            throw new ConflictException($"this phone: {dto.Phone} is already exists");

        var patient = mapper.Map<Patient>(dto);

        await patientRepository.AddAsync(patient);

        return mapper.Map<PatientDto>(patient);
    }

    public async Task<bool> UpdateAsync(int id, UpdatePatientDto dto, CancellationToken ct = default)
    {
        var patient = await patientRepository.GetByIdAsync(id, ct);
        if (patient is null) return false;

        if (await patientRepository.AnyAsync(P => P.Phone == dto.Phone && P.Id != id))
            throw new ConflictException($"this phone: {dto.Phone} is already exists");

        mapper.Map(dto, patient);

        return await patientRepository.UpdateAsync(patient, ct) > 0;
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
    {

        var patient = await patientRepository.GetByIdAsync(id, ct);
        if (patient is null) return false;

        if (await appointmentRepository.HasAnyForPatientAsync(id, ct))
            throw new ConflictException($"patient {id} has appointments and cannot be deleted");

        return await patientRepository.DeleteAsync(patient, ct) > 0;
    }

}
