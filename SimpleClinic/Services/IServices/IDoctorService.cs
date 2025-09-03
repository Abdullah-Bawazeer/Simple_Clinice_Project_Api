using SimpleClinic.Dto;

namespace SimpleClinic.Services.IServices
{
    public interface IDoctorService
    {
        Task<List<DtoDoctor>> GetAllDoctors();
       
        Task<DtoDoctor> FindDoctor(int DoctorId);
        Task<DtoDoctor> FindDoctorByName(string DoctorName);
        Task<DtoDoctor> AddDoctor(DtoDoctor dtoDoctor);

        Task<bool> DeleteDoctor(int DoctorId);
    }
}
