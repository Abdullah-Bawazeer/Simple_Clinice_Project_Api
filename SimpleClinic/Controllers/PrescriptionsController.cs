using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using SimpleClinic.Dto;
using SimpleClinic.Model;
using SimpleClinic.Services.IServices;
using static SimpleClinic.Model.Enum.enRole;

namespace SimpleClinic.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = RoleNames.Doctor)]
    public class PrescriptionsController : ControllerBase
    {
        private readonly IPrescriptionService _prescriptionService;

        public PrescriptionsController(IPrescriptionService prescriptionService)
        {
            _prescriptionService = prescriptionService;
        }

        [HttpPost("")]
        public async Task<IActionResult> AddNewPrescription(DtoPresciption Dtoprescription)
        {
            var result = await _prescriptionService.AddNew(Dtoprescription);
            if(result == null)
                return BadRequest(new {message ="Fail Add New presciption"});
            return Ok(new {message= "Presciption Added Successfully", presciption = result });
        }

        [HttpGet("GetAllPresciption")]
        public async Task<IActionResult> GetAllPresciption()
        {
            var result = await _prescriptionService.GetPrescriptions();
            if (result == null)
                return BadRequest(new { message = "Not found any Presciption" });
            return Ok(new { result });
        }

        [HttpGet("GetPresciptionById/{prescriptionId}")]
        public async Task<IActionResult> GetPresciptionById(int prescriptionId)
        {
            var result = await _prescriptionService.GetPrescriptionsById(prescriptionId);
            if (result == null)
                return NotFound(new { message = "Not found Presciption with Id " + prescriptionId });
            return Ok(new { presciption = result });
        }


        [HttpGet("GetPresciptionByMedicalRecordId/{MedicalRecordId}")]
        public async Task<IActionResult> GetPresciptionByMedicalRecordId(int MedicalRecordId)
        {
            var result = await _prescriptionService.GetPrescriptionsByMedcialRecordId(MedicalRecordId);
            if (result == null)
                return NotFound(new { message = "Not found Presciption with MedicalRecord Id = " + MedicalRecordId });
            return Ok(new { presciption = result });
        }

        [HttpDelete("DeletePresciption/{presciptionId}")]
        public async Task<IActionResult> DeletePresciption(int presciptionId)
        {
            var IsDeleted = await _prescriptionService.Delete(presciptionId);
            if (IsDeleted)
                return Ok(new { message = " presciption Deleted successfully" });
            return BadRequest(new { message = " Fail delete presciption" });
        }

        [HttpPut("UpdatePresciption/{presciptionId}")]
        public async Task<IActionResult> UpdatePresciption(int presciptionId , DtoPresciption NewDtoprescription)
        {
            var result = await _prescriptionService.Update(presciptionId, NewDtoprescription);
            if (result == null)
                return BadRequest(new { message = "Fail Update  presciption" });
            return Ok(new { message = "Presciption Updated Successfully", presciption = result });
        }
    }
}
