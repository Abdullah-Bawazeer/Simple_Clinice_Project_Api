namespace SimpleClinic.Services.IServices
{
    public interface IPdfGeneratorService
    {
        Task<byte[]> GenerateMedicalRecordPdf(int medicalRecordId);
    }
}
