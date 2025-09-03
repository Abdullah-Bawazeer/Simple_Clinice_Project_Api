using SimpleClinic.Dto;

namespace SimpleClinic.Services.IServices
{
    public interface IPatientService
    {
        Task<List<DtoPatient>> GetAllPatients();
        Task<DtoPatient> FindPatient(int PatientId);
        Task<int> AddPatient(DtoPatient Patient);
        Task<bool> DeletePatient(int PatientId);
        Task<DtoPatient> UpdatePatient(int id, DtoPatient Patient);
    }
}
