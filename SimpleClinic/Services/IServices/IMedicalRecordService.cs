using SimpleClinic.Dto;
using SimpleClinic.Model;

namespace SimpleClinic.Services.IServices
{
    public interface IMedicalRecordService
    {
        Task<List<DtoMedicalRecord>> GetAllMedicalRecord();
        Task<DtoMedicalRecord> AddNewMedicalRecord(int appointmentId , DtoMedicalRecord medicalRecord);
        Task<DtoMedicalRecord> FindMedicalRecord(int medicalRecordId);
        Task<bool> DeleteMedicalRecord(int medicalRecordId);
        Task<DtoMedicalRecord> UpdateMedicalRecord(int medicalRecordId , DtoMedicalRecord NewmedicalRecord);
        Task<IEnumerable<MedicalRecordWithPresciptionDto>> GetPatientMedicalRecordsByAppointment(int appointmnetId );
        Task<IEnumerable<MedicalRecordWithPresciptionDto>> GetPatientMedicalRecordsByPatientId(int PatientId );
        Task<IEnumerable<DtoMedicalRecord>> AllRecordsForPatient(int patientId );
        Task<byte[]> GetMedicalRecordAsPdf(int medicalRecordId);
    }
}
