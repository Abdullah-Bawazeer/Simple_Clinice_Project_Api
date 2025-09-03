using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SimpleClinic.Dto;
using SimpleClinic.Model;
using SimpleClinic.Services.IServices;
using static SimpleClinic.Model.Enum.enRole;

[Route("api/[controller]")]
[ApiController]
[Authorize(Roles = RoleNames.Admin + " " + RoleNames.Receptionist)]
public class PatientsController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IPatientService _patientService;

    public PatientsController(IUnitOfWork unitOfWork, IPatientService patientService)
    {
        _unitOfWork = unitOfWork;
        this._patientService = patientService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAllPatients()
    {
       var DtoPatients = await  _patientService.GetAllPatients();
        if(DtoPatients != null) 
           return Ok(DtoPatients);
        return BadRequest(new {message= "There is No Patient"});
    }

    [HttpGet("{Patientid:int}")]
    public async Task<IActionResult> FindPatient(int Patientid)
    {
        if (Patientid <= 0)
            return BadRequest(new { message = "Invalid patient ID " + Patientid});

       var dtoPatient= await _patientService.FindPatient(Patientid);
        if(dtoPatient != null)
            return Ok(dtoPatient);
        return BadRequest(new {message ="The is no Patient with ID " + Patientid});
    }

    [HttpPost]
    public async Task<IActionResult> AddPatient([FromBody] DtoPatient dtoPatient)
    {
        if (dtoPatient == null)
            return BadRequest(new { message = "Invalid patient data." });
       var PatientID  = await _patientService.AddPatient(dtoPatient);
        if(PatientID == 0)
            return Ok(new { message = " Fail Patient added ." });

        return Ok(new { message = "Patient added successfully.", patientId = PatientID });
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeletePatient(int id)
    {
        if (id <= 0)
            return BadRequest(new { message = "Invalid patient ID." });

       var IsDeleted = await _patientService.DeletePatient(id);
        if(!IsDeleted)
            return Ok(new { message = "Fail Delete Patient and related person ." });
        return Ok(new { message = "Patient and related person deleted successfully." });
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdatePatient(int id, [FromBody] DtoPatient dtoPatient)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var DtoPatient = await _patientService.UpdatePatient(id, dtoPatient);
        if(DtoPatient ==  null)
            return BadRequest(new { message = "Fail update Patient ." });

        return Ok(new { message = "Patient updated successfully." });
    }
}
