using SimpleClinic.Dto;
using SimpleClinic.Model;
using static SimpleClinic.Model.Enum.clsEnum;

namespace SimpleClinic.Services.IServices
{
    public interface IAppointmentService
    {
        Task<DtoAppointment> AddNewAppointment(DtoAppointment dtoAppointment);
        Task<DtoAppointment> AddNewAppointmentForExistPerson(DtoAppointment dtoAppointment , int PersonID);
        Task<IEnumerable<AppointmentDisplayDto>> GetAllTodayAppointment();
        Task<IEnumerable<AppointmentDisplayDto>> GetAllAppointment();
        Task<AppointmentDisplayDto> GetAppointmentById(int AppointmentId);
        Task<AppointmentDisplayDto> UpdateAppointment (int AppointmentId , AppointmentDisplayDto Appointment);

        Task<IEnumerable<AppointmentDisplayDto>> GetAllTodayAppointmentByDoctorId(int DoctorId);
        Task<IEnumerable<AppointmentDisplayDto>> GetAllAppointmentByDoctorId(int DoctorId);
        Task<IEnumerable<AppointmentDisplayDto>> GetAllAppointmentByDate(DateTime AppointmentDate);
        Task<IEnumerable<AppointmentDisplayDto>> GetAllAppointmentByStatus(enAppointmentStatus AppointmentStatsu);
        Task<AppointmentDisplayDto> UpdateAppointmentStatus(int appointmentId, enAppointmentStatus status);

        Task<IEnumerable<DtoTotalAppointmentForEechDoctor>> GetTotalAppointmentForEechDoctor();
        Task<IEnumerable<DtoTotalAppointmentForEechDoctor>> GetTotalTodayAppointmentForEechDoctor();
        Task<DtoStatsdaily> GetDailyStatistices();
    }
}
