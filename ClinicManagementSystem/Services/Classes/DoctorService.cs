using AutoMapper;
using ClinicManagementSystem.DTOs.Doctors;
using ClinicManagementSystem.Entities;
using ClinicManagementSystem.Repositories.Interfaces;
using ClinicManagementSystem.Services.Interfaces;

namespace ClinicManagementSystem.Services.Classes;

public class DoctorService(
    IDoctorRepository doctorRepository,
    IMapper mapper
    ) : IDoctorService
{
    public async Task<IEnumerable<DoctorDto>> GetAllAsync(CancellationToken ct = default)
    {
        var doctors = await doctorRepository.GetAllWithClinicAsync(ct);
        return mapper.Map<IEnumerable<DoctorDto>>(doctors);
    }

    public async Task<DoctorDto?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var doctor = await doctorRepository.GetByIdWithClinicAsync(id, ct);
        return mapper.Map<DoctorDto>(doctor);
    }

    public async Task<DoctorDto> CreateAsync(CreateDoctorDto dto, CancellationToken ct = default)
    {

        var doctor = mapper.Map<Doctor>(dto);
        await doctorRepository.AddAsync(doctor, ct);
        return mapper.Map<DoctorDto>(doctor);
    }

    public async Task<bool> UpdateAsync(int id, UpdateDoctorDto dto, CancellationToken ct = default)
    {
        var doctor = await doctorRepository.GetByIdWithClinicAsync(id, ct);
        if (doctor is null) return false;

        mapper.Map(dto, doctor);
        return await doctorRepository.UpdateAsync(doctor, ct) > 0;
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
    {
        var doctor = await doctorRepository.GetByIdWithClinicAsync(id, ct);
        if (doctor is null) return false;
        return await doctorRepository.DeleteAsync(doctor, ct) > 0;
    }
}
