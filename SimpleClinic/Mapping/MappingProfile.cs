using AutoMapper;
using Microsoft.OpenApi.Writers;
using SimpleClinic.Dto;
using SimpleClinic.Model;
using SimpleClinic.Model.Enum;
using static SimpleClinic.Model.Enum.clsEnum;
using static System.Runtime.InteropServices.JavaScript.JSType;
namespace SimpleClinic.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // Patient <-> DtoPatient
            CreateMap<Patient, DtoPatient>()
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Person.Name))
                .ForMember(dest => dest.DateOfBirth, opt => opt.MapFrom(src => src.Person.DateOfBirth))
                .ForMember(dest => dest.Gender, opt => opt.MapFrom(src => src.Person.Gender))
                .ForMember(dest => dest.PhoneNumber, opt => opt.MapFrom(src => src.Person.PhoneNumber))
                .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.Person.Email))
                .ForMember(dest => dest.Address, opt => opt.MapFrom(src => src.Person.Address));

            CreateMap<DtoPatient, Patient>()
                .ForMember(dest => dest.Person, opt => opt.MapFrom(src => new Person
                {
                    Name = src.Name,
                    DateOfBirth = src.DateOfBirth,
                    Gender = src.Gender,
                    PhoneNumber = src.PhoneNumber,
                    Email = src.Email,
                    Address = src.Address
                }));

            // Doctor <-> DtoDoctor
            CreateMap<Doctor, DtoDoctor>()
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Person.Name))
                .ForMember(dest => dest.DateOfBirth, opt => opt.MapFrom(src => src.Person.DateOfBirth))
                .ForMember(dest => dest.Gender, opt => opt.MapFrom(src => src.Person.Gender))
                .ForMember(dest => dest.PhoneNumber, opt => opt.MapFrom(src => src.Person.PhoneNumber))
                .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.Person.Email))
                .ForMember(dest => dest.Address, opt => opt.MapFrom(src => src.Person.Address))
                .ForMember(dest => dest.Specialization, opt => opt.MapFrom(src => src.Specialization));

            CreateMap<DtoDoctor, Doctor>()
                .ForMember(dest => dest.Specialization, opt => opt.MapFrom(src => src.Specialization))
                .ForMember(dest => dest.Person, opt => opt.MapFrom(src => new Person
                {
                    Name = src.Name,
                    DateOfBirth = src.DateOfBirth,
                    Gender = src.Gender,
                    PhoneNumber = src.PhoneNumber,
                    Email = src.Email,
                    Address = src.Address
                }));

            // Appointment <-> DtoAppointment
            CreateMap<Appointment, DtoAppointment>()
                .ForMember(dest => dest.AppointmentId, opt => opt.MapFrom(src => src.AppointmentID))
                .ForMember(dest => dest.Date, opt => opt.MapFrom(src => src.AppointmentDateTime))
                .ForMember(dest => dest.DoctorId, opt => opt.MapFrom(src => src.DoctorID))
                //.ForMember(dest => dest.DoctorName, opt => opt.MapFrom(src => src.Doctor.Person.Name))
                .ForMember(dest => dest.PatientName, opt => opt.MapFrom(src => src.Patient.Person.Name))
                .ForMember(dest => dest.DateOfBirth, opt => opt.MapFrom(src => src.Patient.Person.DateOfBirth))
                .ForMember(dest => dest.PatientGender, opt => opt.MapFrom(src => src.Patient.Person.Gender))
                .ForMember(dest => dest.PatientPhoneNumber, opt => opt.MapFrom(src => src.Patient.Person.PhoneNumber))
                .ForMember(dest => dest.PatientEmail, opt => opt.MapFrom(src => src.Patient.Person.Email))
                .ForMember(dest => dest.PatientAddress, opt => opt.MapFrom(src => src.Patient.Person.Address))
                .ForMember(dest => dest.AppointmentStatus, opt => opt.MapFrom(src => src.AppointmentStatus))
                .ForMember(dest => dest.AmountPaid, opt => opt.MapFrom(src => src.Payment != null ? src.Payment.AmountPaid : 0))
                .ForMember(dest => dest.PaymentMethod, opt => opt.MapFrom(src => src.Payment != null ? src.Payment.PaymentMethod : ""))
                .ForMember(dest => dest.AdditionalNotes, opt => opt.MapFrom(src => src.Payment != null ? src.Payment.AdditionalNotes : ""));

            // Appointment -> AppointmentDisplayDto
            CreateMap<Appointment, AppointmentDisplayDto>()
                .ForMember(dest => dest.AppointmentId, opt => opt.MapFrom(src => src.AppointmentID))
                .ForMember(dest => dest.Date, opt => opt.MapFrom(src => src.AppointmentDateTime))
                .ForMember(dest => dest.PatientName, opt => opt.MapFrom(src => src.Patient.Person.Name))
                .ForMember(dest => dest.PatientPhone, opt => opt.MapFrom(src => src.Patient.Person.PhoneNumber))
                .ForMember(dest => dest.DoctorName, opt => opt.MapFrom(src => src.Doctor.Person.Name))
                .ForMember(dest => dest.DoctorSpecialization, opt => opt.MapFrom(src => src.Doctor.Specialization))
            .ForMember(dest => dest.AppointmentStatus,
               opt => opt.MapFrom(src => clsEnum.GetStatusDisplayName(src.AppointmentStatus)))
                .ForMember(dest => dest.AmountPaid, opt => opt.MapFrom(src => src.Payment != null ? src.Payment.AmountPaid : 0));


            // DtoPatient -> Person (مباشر)
            CreateMap<DtoPatient, Person>()
                .ForMember(dest => dest.PersonID, opt => opt.Ignore()) // يُولد من DB
                .ForMember(dest => dest.Patient, opt => opt.Ignore())
                .ForMember(dest => dest.Doctor, opt => opt.Ignore());

            // DtoDoctor -> Person (مباشر)
            CreateMap<DtoDoctor, Person>()
                .ForMember(dest => dest.PersonID, opt => opt.Ignore())
                .ForMember(dest => dest.Patient, opt => opt.Ignore())
                .ForMember(dest => dest.Doctor, opt => opt.Ignore());

            CreateMap<DtoMedicalRecord, MedicalRecord>();
            CreateMap<MedicalRecord , DtoMedicalRecord>();

            CreateMap<DtoPresciption, Prescription>();
            CreateMap<Prescription, DtoPresciption>();

            // Person -> DtoPatient
            CreateMap<Person, DtoPatient>()
                .ForMember(dest => dest.PatientID, opt => opt.Ignore()); // يُملأ يدويًا من Patient

            // Person -> DtoDoctor
            CreateMap<Person, DtoDoctor>()
                .ForMember(dest => dest.DoctorID, opt => opt.Ignore()) // يُملأ يدويًا من Doctor
                .ForMember(dest => dest.Specialization, opt => opt.Ignore()); // من Doctor

            CreateMap<DtoAppointment, Person>()
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.PatientName))
                .ForMember(dest => dest.Gender, opt => opt.MapFrom(src => src.PatientGender))
                .ForMember(dest => dest.PhoneNumber, opt => opt.MapFrom(src => src.PatientPhoneNumber))
                .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.PatientEmail))
                .ForMember(dest => dest.Address, opt => opt.MapFrom(src => src.PatientAddress));

            CreateMap<Doctor, DtoTotalAppointmentForEechDoctor>()
                .ForMember(dest => dest.DoctorId, opt => opt.MapFrom(src => src.DoctorID))
                .ForMember(dest => dest.DoctorName, opt => opt.MapFrom(src => src.Person.Name))
                .ForMember(dest => dest.Specialization, opt => opt.MapFrom(src => src.Specialization))
                .ForMember(dest => dest.TotalAppointment, opt => opt.MapFrom(src => src.Appointments.Count))
                .ForMember(dest => dest.New, opt => opt.MapFrom(src => src.Appointments.Where(x => x.AppointmentStatus == enAppointmentStatus.New).Count()))
                .ForMember(dest => dest.Complate, opt => opt.MapFrom(src => src.Appointments.Where(x => x.AppointmentStatus == enAppointmentStatus.Completed).Count()))
                .ForMember(dest => dest.Canceled, opt => opt.MapFrom(src => src.Appointments.Where(x => x.AppointmentStatus == enAppointmentStatus.Canceled).Count()));
        }
    }
    
}
