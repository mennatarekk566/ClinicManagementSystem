using AutoMapper;
using ClinicManagementSystem.DTOs.Appointments;
using ClinicManagementSystem.DTOs.Clinics;
using ClinicManagementSystem.DTOs.Doctors;
using ClinicManagementSystem.DTOs.Patients;
using ClinicManagementSystem.Entities;

namespace ClinicManagementSystem.Profiles;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        MapClinic();
        MapDoctor();
        MapPatient();
        MapAppointment();
    }

    private void MapAppointment()
    {
        CreateMap<Appointment, AppointmentDto>()
            .ForMember(dest => dest.PatientName,
                       opt => opt.MapFrom(src => src.Patient != null ? src.Patient.FullName : null))
            .ForMember(dest => dest.DoctorName,
                       opt => opt.MapFrom(src => src.Doctor != null ? src.Doctor.FullName : null));
        CreateMap<CreateAppointmentDto, Appointment>();
    }

    private void MapPatient()
    {
        CreateMap<Patient, PatientDto>();
        CreateMap<CreatePatientDto, Patient>();
        CreateMap<UpdatePatientDto, Patient>();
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
