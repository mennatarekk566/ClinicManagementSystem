using AutoMapper;
using ClinicManagementSystem.DTOs.Clinics;
using ClinicManagementSystem.DTOs.Doctors;
using ClinicManagementSystem.Entities;

namespace ClinicManagementSystem.Profiles;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        MapClinic();
        MapDoctor();
    }

    private void MapDoctor()
    {
        CreateMap<Doctor, DoctorDto>()
            .ForMember(dest => dest.ClinicName,
                       opt => opt.MapFrom(src => src.Clinic != null ? src.Clinic.Name : null));
        CreateMap<CreateDoctorDto, Doctor>();
        CreateMap<UpdateDoctorDto, Doctor>();
    }

    private void MapClinic()
    {
        CreateMap<Clinic, ClinicDto>();
        CreateMap<CreateClinicDto, Clinic>();
        CreateMap<UpdateClinicDto, Clinic>();
    }
}
