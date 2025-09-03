using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SimpleClinic.Dto;
using SimpleClinic.Model;
using SimpleClinic.Services.IServices;
using System.Numerics;
using System;
using Microsoft.AspNetCore.Authorization;
using static SimpleClinic.Model.Enum.enRole;

namespace SimpleClinic.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = RoleNames.Admin + " " + RoleNames.Receptionist)]
    public class DoctorsController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IDoctorService _doctorService;

        public DoctorsController(IUnitOfWork unitOfWork , IDoctorService doctorService)
        {
            _unitOfWork = unitOfWork;
            this._doctorService = doctorService;
        }

        [HttpGet]
       
        public async Task<IActionResult> GetAllDoctors()
        {
            var AllDoctors = await _doctorService.GetAllDoctors();
            if(AllDoctors != null) 
                return Ok(AllDoctors);
            return BadRequest(new { message = "We not have any Doctor" });
        }

        [HttpGet("{DoctorId}")]
        public async Task<IActionResult> FindDoctor(int DoctorId)
        {
            if (DoctorId <= 0)
                return BadRequest("Invalid Doctor ID.");

            var DtoDoctor = await _doctorService.FindDoctor(DoctorId);
           if (DtoDoctor != null)
                return Ok(DtoDoctor);

            return BadRequest(new { meassge = "You don't have doctor with ID " + DoctorId });
        }

        [HttpPost]
        public async Task<IActionResult> AddDoctor([FromBody] DtoDoctor dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

           var DtoDoctor =await _doctorService.AddDoctor(dto);
            // بإمكانك إرجاع الكائن بالكامل أو فقط الـ ID
            if (DtoDoctor != null)
            {
                return Ok(new
                {
                    DtoDoctor,

                    //DoctorID = DtoDoctor.DoctorID,
                    Message = "Doctor created successfully"
                });
            }
            return BadRequest(new { meassge = "Fail Add New Doctor" });
           
            
        }

        [HttpDelete("{DoctorId}")]
        public async Task<IActionResult> DeleteDoctor(int DoctorId)
        {
            if (DoctorId <= 0)
                return BadRequest("Invalid Doctor ID.");

           var IsDeletedDoctor = await _doctorService.DeleteDoctor(DoctorId);
            if(!IsDeletedDoctor)
                return Ok(new { message = "Fail Doctor and related person info deleted ." });
            return Ok(new { message = "Doctor and related person info deleted successfully." });
        }




    }
}

