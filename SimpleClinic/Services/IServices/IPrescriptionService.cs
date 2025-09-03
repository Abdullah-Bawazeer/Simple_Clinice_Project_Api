using SimpleClinic.Dto;
using SimpleClinic.Model;

namespace SimpleClinic.Services.IServices
{
    public interface IPrescriptionService
    {
        Task<DtoPresciption> AddNew(DtoPresciption Dtopresciption);
        Task<DtoPresciption> Update(int PresciptionId , DtoPresciption NewDtoprescription);
        Task<bool> Delete(int PresciptionId);
        Task<IEnumerable<DtoPresciption>> GetPrescriptions();
        Task<DtoPresciption> GetPrescriptionsById(int PresciptionId);
        Task<DtoPresciption> GetPrescriptionsByMedcialRecordId(int MedicalRecordId);
    }
}
