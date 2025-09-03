using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using SimpleClinic.Dto;
using SimpleClinic.Model;
using SimpleClinic.Services.IServices;
using static iText.StyledXmlParser.Jsoup.Select.Evaluator;
using static SimpleClinic.Model.Enum.enRole;

namespace SimpleClinic.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = RoleNames.Doctor)]
    public class MedicalRecordsController : ControllerBase
    {
        private readonly IMedicalRecordService _medicalRecordService;

        public MedicalRecordsController(IMedicalRecordService mediicalRecordService)
        {
            _medicalRecordService = mediicalRecordService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllMedicalRecord()
        {
            var AllMedicalRecord = await _medicalRecordService.GetAllMedicalRecord();
            if (AllMedicalRecord == null)
            {
                return NotFound("there in no any medcial Record");
            }
            return Ok(AllMedicalRecord);
        }
        [HttpPost("{appointmnetId}")]
        public async Task<IActionResult> AddNewMedicalRecord(int appointmnetId, [FromBody] DtoMedicalRecord medicalRecord)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            var AddedRecord = await _medicalRecordService.AddNewMedicalRecord(appointmnetId, medicalRecord);
            if (medicalRecord == null)
                return BadRequest(new { message = "Fail Add Medical Record" });
            return Ok(new { message = "Medical Record added successfully.", MedicalRecord = AddedRecord });
        }

        [HttpGet("FindMedicalRecordById/{medicalRecordId}")]
        public async Task<IActionResult> FindMedicalRecordById(int medicalRecordId)
        {
            if (medicalRecordId <= 0)
                return BadRequest(new { message = "Invalid medical RecordId : " + medicalRecordId });
            var medicalRecord = await _medicalRecordService.FindMedicalRecord(medicalRecordId);
            if (medicalRecord == null)
                return BadRequest(new { message = "Not found Record with id : " + medicalRecordId });
            return Ok(medicalRecord);
        }

        [HttpDelete("DeleteMedicalRecord/{medicalRecordId}")]
        public async Task<IActionResult> DeleteMedicalRecord(int medicalRecordId)
        {
            if (medicalRecordId <= 0)
                return BadRequest(new { message = "Invalid medical RecordId : " + medicalRecordId });
            var IsDeletedmedicalRecord = await _medicalRecordService.DeleteMedicalRecord(medicalRecordId);
            if (!IsDeletedmedicalRecord)
                return BadRequest(new { message = "Not Deleted Record with id : " + medicalRecordId });
            return Ok(new { message = "Medical Record Deleted successfully  ." });
        }

        [HttpPut("UpdateMedicalRecord/{medicalRecordId}")]
        public async Task<IActionResult> UpdateMedicalRecord(int medicalRecordId, DtoMedicalRecord medicalRecord)
        {
            if (medicalRecordId <= 0)
                return BadRequest(new { message = "Invalid medical RecordId : " + medicalRecordId });
            var result = await _medicalRecordService.UpdateMedicalRecord(medicalRecordId, medicalRecord);
            if (result == null)
                return BadRequest(new { message = "Fail Update MedicalRecord with id : " + medicalRecordId });
            return Ok(new { message = "Medical Record Upadted successfully  .", MedicalRecord = result });
        }

        [HttpGet("GetPatientMedicalRecordsByAppointment/{AppointmnetId}")]
        public async Task<IActionResult> GetPatientMedicalRecordsByAppointment(int AppointmnetId)
        {
            
            var listMedicalRecords = await _medicalRecordService.GetPatientMedicalRecordsByAppointment(AppointmnetId);
            if (listMedicalRecords == null)
                return NotFound("there is no Micecal Records");
            return Ok(listMedicalRecords);
        }
        [HttpGet("GetPatientMedicalRecordsByPatientId/{PatientId}")]
        public async Task<IActionResult> GetPatientMedicalRecordsByPatientId(int PatientId)
        {
            
            var listMedicalRecords = await _medicalRecordService.GetPatientMedicalRecordsByPatientId(PatientId);
            if (listMedicalRecords == null)
                return NotFound("there is no Micecal Records");
            return Ok(listMedicalRecords);
        }

        [HttpGet("AllRecordsForPatient/{PatientId}")]
        public async Task<IActionResult> AllRecordsForPatient(int PatientId)
        {
            var listMedicalRecords = await _medicalRecordService.AllRecordsForPatient(PatientId);
            if (listMedicalRecords == null)
                return NotFound("there is no Micecal Records");
            return Ok(listMedicalRecords);
        }

        [HttpGet("GeneratePDFMedicalRecord/{medicalReorcdId}")]
        public async Task<IActionResult> DownloadMedicalRecordAsPDF(int medicalReorcdId)
        {
            byte[] pdfBytes = await _medicalRecordService.GetMedicalRecordAsPdf(medicalReorcdId);
            if (pdfBytes == null)
                return NotFound("Fail Generate PDF Medical Record");
            return File(pdfBytes, "application/pdf", $"MedicalRecord-{medicalReorcdId}.pdf");
        }



    }
}
