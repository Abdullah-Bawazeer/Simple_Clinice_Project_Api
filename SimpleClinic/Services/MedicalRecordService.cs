using AutoMapper;
using SimpleClinic.Dto;
using SimpleClinic.Model;
using SimpleClinic.Services.IServices;

namespace SimpleClinic.Services
{
    public class MedicalRecordService : IMedicalRecordService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IPdfGeneratorService _pdfGeneratorService;

        public MedicalRecordService(IUnitOfWork unitOfWork , IMapper mapper , IPdfGeneratorService pdfGeneratorService)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _pdfGeneratorService = pdfGeneratorService;
        }

       

        public async Task<DtoMedicalRecord> AddNewMedicalRecord(int appointmentId , DtoMedicalRecord DtomedicalRecord)
        {
            using var transaction = await _unitOfWork._dbContext.Database.BeginTransactionAsync(); // تأكد أن Context موجود في الـ UnitOfWork

            try
            {
               var medicalRecord = _mapper.Map<MedicalRecord>(DtomedicalRecord);
                medicalRecord = await _unitOfWork.MedicalRecords.AddOneAsync(medicalRecord);
                var appointment = await _unitOfWork.Appointments.FindByIDAsync(appointmentId);
                if (appointment == null)
                {
                    return null;
                }
                appointment.MedicalRecord = medicalRecord;
                await _unitOfWork.Appointments.UpdateOneAsync(appointment);
                await _unitOfWork.CommitChangesAsync();
                await transaction.CommitAsync();

                return _mapper.Map<DtoMedicalRecord>(medicalRecord);
            }
            catch (Exception)
            {
                // في حال أي خطأ → تراجع عن كل التغييرات
                await transaction.RollbackAsync();
                return null;
            }
          
        }

        public async Task<IEnumerable<DtoMedicalRecord>> AllRecordsForPatient(int patientId)
        {
         
            var allAppointments = await _unitOfWork.Appointments.SelectListAsync(x=>x.PatientID == patientId, "MedicalRecord");

           
            var allMedicalRecords = allAppointments
                .Where(a => a.MedicalRecord != null) // تأكد من أن السجل الطبي موجود
                .Select(a => a.MedicalRecord)
                .ToList();

            // 3. تحويل قائمة السجلات الطبية إلى قائمة DTOs
            var allPatientRecordsDto = _mapper.Map<List<DtoMedicalRecord>>(allMedicalRecords);

            return allPatientRecordsDto;

        }

        public async Task<bool> DeleteMedicalRecord(int medicalRecordId)
        {
            using var transaction = await _unitOfWork._dbContext.Database.BeginTransactionAsync(); // تأكد أن Context موجود في الـ UnitOfWork

            try
            {
                var MedicalRecord = await _unitOfWork.MedicalRecords.FindByIDAsync(medicalRecordId);
                if (MedicalRecord != null)
                {
                    var appointment = await _unitOfWork.Appointments.SelectOneAsync(x => x.MedicalRecordID == medicalRecordId);
                    appointment.MedicalRecordID = null;
                    await _unitOfWork.Appointments.UpdateOneAsync(appointment);
                    await _unitOfWork.MedicalRecords.DeleteOneAsync(MedicalRecord);
                    await _unitOfWork.CommitChangesAsync();
                    await transaction.CommitAsync();
                    return true;

                }
                return false;
            }
            catch (Exception)
            {
                // في حال أي خطأ → تراجع عن كل التغييرات
                await transaction.RollbackAsync();
                return false;
            }
        }

        public async Task<DtoMedicalRecord> FindMedicalRecord(int medicalRecordId)
        {
            var MedicalRecord =await _unitOfWork.MedicalRecords.FindByIDAsync(medicalRecordId);
            if (MedicalRecord == null)
                return null;
            return _mapper.Map<DtoMedicalRecord>(MedicalRecord);
        }

        public async Task<List<DtoMedicalRecord>> GetAllMedicalRecord()
        {
            var AllMedcialRecord =await _unitOfWork.MedicalRecords.FindAllAsync();
            if (AllMedcialRecord == null)
                return null;
            List<DtoMedicalRecord> listDtoMedicalRecord = _mapper.Map<List<DtoMedicalRecord>>(AllMedcialRecord);
            return listDtoMedicalRecord;
        }

        public async Task<byte[]> GetMedicalRecordAsPdf(int medicalRecordId)
        {
            var BdfBytes = await _pdfGeneratorService.GenerateMedicalRecordPdf(medicalRecordId);
            if (BdfBytes == null)
                return null;
            return BdfBytes;
        }

        public async Task<IEnumerable<MedicalRecordWithPresciptionDto>> GetPatientMedicalRecordsByAppointment(int appointmentId)
        {

            var appointment = await _unitOfWork.Appointments
             .SelectOneAsync(a => a.AppointmentID == appointmentId, "Patient", "Patient.Person", "MedicalRecord");
            // استعلام واحد ومباشر لجلب السجلات الطبية المرتبطة بمعرف الموعد المحدد
            var records = await _unitOfWork.MedicalRecords
                .SelectListAsync(
                    m => m.Appointment.PatientID == appointment.PatientID,
                    "Appointment", "Prescription"
                );

            // إذا لم يتم العثور على سجلات، يتم إرجاع قيمة فارغة (null)
            if (records == null || !records.Any())
            {
                return null;
            }

            // تحويل البيانات المسترجعة إلى DTO (كائن نقل البيانات)
            var result = records
                .OrderByDescending(r => r.Appointment.AppointmentDateTime)
                .Select(r => new MedicalRecordWithPresciptionDto
                {
                    VisitDescription = r.VisitDescription,
                    Diagnosis = r.Diagnosis,
                    AdditionalNotes = r.AdditionalNotes,
                    MedicationName = r.Prescription?.MedicationName ?? "N/A",
                    Dosage = r.Prescription?.Dosage ?? "N/A",
                    Frequency = r.Prescription?.Frequency ?? "N/A",
                    StartDate = r.Prescription?.StartDate ?? DateTime.MinValue,
                    EndDate = r.Prescription?.EndDate ?? DateTime.MinValue,
                    SpecialInstructions = r.Prescription?.SpecialInstructions ?? "N/A"
                })
                .ToList();

            return result;
        }

        public async Task<IEnumerable<MedicalRecordWithPresciptionDto>> GetPatientMedicalRecordsByPatientId(int PatientId)
        {
            // استعلام واحد ومباشر لجلب السجلات الطبية المرتبطة بمعرف الموعد المحدد
            var records = await _unitOfWork.MedicalRecords
                .SelectListAsync(
                    m => m.Appointment.PatientID == PatientId,
                    "Appointment", "Prescription"
                );

            // إذا لم يتم العثور على سجلات، يتم إرجاع قيمة فارغة (null)
            if (records == null || !records.Any())
            {
                return null;
            }

            // تحويل البيانات المسترجعة إلى DTO (كائن نقل البيانات)
            var result = records
                .OrderByDescending(r => r.Appointment.AppointmentDateTime)
                .Select(r => new MedicalRecordWithPresciptionDto
                {
                    VisitDescription = r.VisitDescription,
                    Diagnosis = r.Diagnosis,
                    AdditionalNotes = r.AdditionalNotes,
                    MedicationName = r.Prescription?.MedicationName ?? "N/A",
                    Dosage = r.Prescription?.Dosage ?? "N/A",
                    Frequency = r.Prescription?.Frequency ?? "N/A",
                    StartDate = r.Prescription?.StartDate ?? DateTime.MinValue,
                    EndDate = r.Prescription?.EndDate ?? DateTime.MinValue,
                    SpecialInstructions = r.Prescription?.SpecialInstructions ?? "N/A"
                })
                .ToList();

            return result;
        }

        public async Task<DtoMedicalRecord> UpdateMedicalRecord(int medicalRecordId, DtoMedicalRecord NewmedicalRecord)
        {
            using var transaction = await _unitOfWork._dbContext.Database.BeginTransactionAsync(); // تأكد أن Context موجود في الـ UnitOfWork

            try
            {
                var MedicalRecord = await _unitOfWork.MedicalRecords.FindByIDAsync(medicalRecordId);
                if (MedicalRecord == null)
                    return null;
                MedicalRecord.VisitDescription = NewmedicalRecord.VisitDescription;
                MedicalRecord.Diagnosis = NewmedicalRecord.Diagnosis;
                MedicalRecord.AdditionalNotes = NewmedicalRecord.AdditionalNotes;
                await _unitOfWork.MedicalRecords.UpdateOneAsync(MedicalRecord);
                await _unitOfWork.CommitChangesAsync();
                await transaction.CommitAsync();
                return _mapper.Map<DtoMedicalRecord>(MedicalRecord);
            }
            catch (Exception)
            {
                // في حال أي خطأ → تراجع عن كل التغييرات
                await transaction.RollbackAsync();
                return null;
            }
           
        }

       
    }
}




//using SimpleClinic.Model;
//using SimpleClinic.Services.IServices;

//namespace SimpleClinic.Services
//{
//    public class MedicalRecordService : IMedicalRecordService
//    {
//        private readonly IUnitOfWork _unitOfWork;

//        public MedicalRecordService(IUnitOfWork unitOfWork)
//        {
//            _unitOfWork = unitOfWork;
//        }

       

//        public async Task<MedicalRecord> AddNewMedicalRecord(int appointmentId ,MedicalRecord medicalRecord)
//        {
//            medicalRecord = await _unitOfWork.MedicalRecords.AddOneAsync(medicalRecord);
//            var appointment =await _unitOfWork.Appointments.FindByIDAsync(appointmentId);
//            if (appointment == null)
//            {
//                return null;
//            }
//            appointment.MedicalRecordID = medicalRecord.MedicalRecordID;
//            await _unitOfWork.Appointments.UpdateOneAsync(appointment);
//            return medicalRecord;
//        }

//        public async Task<bool> DeleteMedicalRecord(int medicalRecordId)
//        {
//            var MedicalRecord = await _unitOfWork.MedicalRecords.FindByIDAsync(medicalRecordId);
//            if (MedicalRecord != null)
//            {
//                var appointment = await _unitOfWork.Appointments.SelectOneAsync(x => x.MedicalRecordID == medicalRecordId);
//                appointment.MedicalRecordID = null;
//                await _unitOfWork.Appointments.UpdateOneAsync(appointment);
//                await _unitOfWork.MedicalRecords.DeleteOneAsync(MedicalRecord);
//                return true;

//            }
//            return false;
//        }

//        public async Task<MedicalRecord> FindMedicalRecord(int medicalRecordId)
//        {
//            var MedicalRecord =await _unitOfWork.MedicalRecords.FindByIDAsync(medicalRecordId);
//            if (MedicalRecord == null)
//                return null;
//            return MedicalRecord;
//        }

//        public async Task<MedicalRecord> UpdateMedicalRecord(int medicalRecordId, MedicalRecord NewmedicalRecord)
//        {
//            var MedicalRecord = await _unitOfWork.MedicalRecords.FindByIDAsync(medicalRecordId);
//            if (MedicalRecord == null)
//                return null;
//            MedicalRecord.VisitDescription = NewmedicalRecord.VisitDescription;
//            MedicalRecord.Diagnosis = NewmedicalRecord.Diagnosis;
//            MedicalRecord.AdditionalNotes = NewmedicalRecord.AdditionalNotes;
//            await _unitOfWork.MedicalRecords.UpdateOneAsync(MedicalRecord);
//            return MedicalRecord;
//        }


//    }
//}
