using MailKit.Net.Smtp;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using MimeKit;
using SimpleClinic.Dto;
using SimpleClinic.Model;
using SimpleClinic.Model.Enum;
using SimpleClinic.Services.IServices;
using static SimpleClinic.Model.Enum.clsEnum;
using static SimpleClinic.Model.Enum.enRole;
using SendGrid;
using SendGrid.Helpers.Mail;
using Microsoft.Extensions.Caching.Memory;
using System.Diagnostics;
using SimpleClinic.Extnations;

namespace SimpleClinic.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = RoleNames.Admin + "," + RoleNames.Doctor + "," + RoleNames.Receptionist)]
    public class AppointmentsController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IAppointmentService _appointmentService;
        private readonly ICurrentUserService _currentUserService;
        private readonly  ILogger<AppointmentsController> _Logger;
        private readonly IMemoryCache _cash;
        private readonly string _TodayAppointmentCashKey = "TodayAppointmentCash";
        private readonly string _AllAppointmentCashKey = "AllAppointmentCash";
        //private readonly string _DoctorAppointments = "DoctorAppointments_{DoctorId}";
        public AppointmentsController(IUnitOfWork unitOfWork , IAppointmentService appointmentService , ICurrentUserService currentUserService ,IMemoryCache cash , ILogger<AppointmentsController> Logger)
        {
            _unitOfWork = unitOfWork;
            _appointmentService = appointmentService;
            _currentUserService  = currentUserService;
            _cash = cash;
            _Logger = Logger;
        }
       
        [Authorize(Roles = RoleNames.Receptionist)]
        [HttpPost]
        public async Task<IActionResult> AddNewAppointment(DtoAppointment dtoAppointment)
        {
            if(!ModelState.IsValid)
                return BadRequest(ModelState);
            var Person = await _unitOfWork.Persons.SelectOneAsync(x => x.Name == dtoAppointment.PatientName);
            DtoAppointment DtoAppointment = new DtoAppointment();
            if (Person != null)
            {

                 DtoAppointment = await _appointmentService.AddNewAppointmentForExistPerson(dtoAppointment ,Person.PersonID);
            }
            else
            {
                 DtoAppointment = await _appointmentService.AddNewAppointment(dtoAppointment);
            }
          
            if(DtoAppointment == null)
                return StatusCode(500, new { message = "Failed to add appointment." });
            await SendRegistrationEmailAsync(DtoAppointment.PatientEmail ,dtoAppointment.PatientName ,dtoAppointment.Date);
            return Ok(new { message = "Appointment added successfully.", AppointmentId = DtoAppointment.AppointmentId });
        }
       
        [Authorize(Roles = RoleNames.Admin  + "," + RoleNames.Receptionist)]
        [HttpGet("TodayAppointment/")]
        public async Task<IActionResult> GetAllTodayAppointment()
        {
            Stopwatch stopwatch = new Stopwatch();
            stopwatch.Start();
            if(_cash.TryGetValue(_TodayAppointmentCashKey, out IEnumerable<AppointmentDisplayDto> AllTodayAppointment))
            {
                _Logger.Log(LogLevel.Information, $"Found appointment in cash");
                //return Ok(CashAppointment);
            }
            else
            {
                _Logger.Log(LogLevel.Information, $" appointment Not found in cash");

                AllTodayAppointment = await _appointmentService.GetAllTodayAppointment();
               
                _cash.Set(_TodayAppointmentCashKey, AllTodayAppointment, CacheOptionsFactory.GetDefaultOptions());
            }
            stopwatch.Stop();
            _Logger.Log(LogLevel.Information, $"pass Time {stopwatch.ElapsedMilliseconds.ToString()} ms");
            if (AllTodayAppointment == null)
                return BadRequest(new {message ="there No Any Appointment Today"});
            return Ok(AllTodayAppointment);
        }


        [Authorize(Roles = RoleNames.Admin + "," + RoleNames.Receptionist)]
        [HttpGet("GetAllAppointment/")]        
        public async Task<IActionResult> GetAllAppointment()
        {
            if(_cash.TryGetValue(_AllAppointmentCashKey ,out IEnumerable<AppointmentDisplayDto> AllAppointments))
            {
                _Logger.Log(LogLevel.Information, "Foud All Apointment In cash");
            }
            else
            {
                AllAppointments = await _appointmentService.GetAllAppointment();
                if (AllAppointments == null)
                    return NotFound("the is No any Appointments");
                _Logger.Log(LogLevel.Information, "Not Found Appointmnets In cash");
                var cacheEntryOptions = new MemoryCacheEntryOptions()
                .SetSlidingExpiration(TimeSpan.FromMinutes(5)) // Cache expires if not accessed for 5 mins
                .SetAbsoluteExpiration(TimeSpan.FromHours(1))  // Cache expires after 1 hour
                .SetPriority(CacheItemPriority.Normal);

                _cash.Set(_AllAppointmentCashKey, AllAppointments, CacheOptionsFactory.GetDefaultOptions());
            }
           
            return Ok(AllAppointments);
        }

       
        [HttpGet("{AppointmentId}")]
       
        public async Task<IActionResult> GetAppointmentById(int AppointmentId)
        {
            if(!ModelState.IsValid) 
                return BadRequest(ModelState);
            var DtoAppointment = await _appointmentService.GetAppointmentById(AppointmentId);
            if (DtoAppointment == null)
            {
                return NotFound("There is no Appointmnet with Id : " + AppointmentId);
            }
            return Ok(DtoAppointment);
        }
       
        [Authorize(Roles = RoleNames.Doctor + "," + RoleNames.Receptionist)]
        [HttpDelete("{AppointmentId}")]
        public async Task<IActionResult> DeleteAppointment(int AppointmentId)
        {
            var appointment =await _unitOfWork.Appointments.FindByIDAsync(AppointmentId);
            if (appointment == null)
                return NotFound("Not have Appointment with ID " + AppointmentId);
            await _unitOfWork.Appointments.DeleteOneAsync(appointment);
            _cash.Remove(_AllAppointmentCashKey);
            _cash.Remove(_TodayAppointmentCashKey);
            return Ok(new { message = "Appointment deleted successfully" });
        }

        [HttpPut("{AppointmentId}")]
        public async Task<IActionResult> UpdateAppointment(int AppointmentId, AppointmentDisplayDto appointmentDisplayDto)
        {
            if (AppointmentId <= 0)
                return BadRequest("AppointmentId not valid");
            var DtoAppointmentDisply =await _appointmentService.UpdateAppointment(AppointmentId, appointmentDisplayDto);
            if (DtoAppointmentDisply == null)
                return Ok(new { message = "Fail Updated Appointment" });
            return Ok(new { message = "Appointment Updated successfully" });
        }
        [HttpGet("GetAllTodayAppointmentByDoctorId/{DoctorId}")]
        [Authorize(Roles = RoleNames.Admin + "," + RoleNames.Doctor + "," + RoleNames.Receptionist)]
        public async Task<IActionResult> GetAllTodayAppointmentByDoctorId(int DoctorId)
        {
            var _DoctorAppointments = GetDoctorAppointmentsCacheKey(DoctorId);
            if (DoctorId <= 0)
                return BadRequest(new { message = "DoctorId " + DoctorId +" is not valid" });
            if (_cash.TryGetValue(_DoctorAppointments, out IEnumerable<AppointmentDisplayDto> listAppointment))
            {
                _Logger.Log(LogLevel.Information, "Doctor Appointmnet Find In cashe");
            }
            else
            {
                listAppointment = await _appointmentService.GetAllTodayAppointmentByDoctorId(DoctorId);
                if (!listAppointment.Any())
                    return NotFound("You dont,y have any appointment Today");
                _cash.Set(_DoctorAppointments, listAppointment , CacheOptionsFactory.GetDefaultOptions());
            }
            return Ok(listAppointment);

        }

        [Authorize(Roles = RoleNames.Admin + "," + RoleNames.Doctor + "," + RoleNames.Receptionist)]
        [HttpGet("GetAllAppointmentByDoctorId/{DoctorId}")]
        public async Task<IActionResult> GetAllAppointmentByDoctorId(int DoctorId)
        {
            var _DoctorAppointments = GetDoctorAppointmentsCacheKey(DoctorId);
            if (DoctorId <= 0)
                return BadRequest(new { message = "DoctorId " + DoctorId + " is not valid" });
            if (_cash.TryGetValue(_DoctorAppointments, out IEnumerable<AppointmentDisplayDto> listAppointment))
            {
                _Logger.Log(LogLevel.Information, "Doctor Appointmnet Find In cashe");
            }
            else
            {
                listAppointment = await _appointmentService.GetAllAppointmentByDoctorId(DoctorId);
                if (!listAppointment.Any())
                    return NotFound("You dont,y have any appointment Today");
                _cash.Set(_DoctorAppointments, listAppointment, CacheOptionsFactory.GetDefaultOptions());
            }
            return Ok(listAppointment);

        }

        [Authorize(Roles = RoleNames.Doctor + "," + RoleNames.Receptionist)]
        [HttpPut("UpdateAppointmentStatus/{appointmentId}/{status}")]
        public async Task<IActionResult> UpdateAppointmentStatus(int appointmentId , enAppointmentStatus status)
        {
           
            if (appointmentId <= 0)
                return BadRequest(new { message = "appointmentId " + appointmentId + " is not valid" });
            var appointmentDisplyDto = await _appointmentService.UpdateAppointmentStatus(appointmentId , status);
            if (appointmentDisplyDto == null)
                return BadRequest(new { message = "Fail update this appointment status" });
            var AppointmnetByStatusKey = GetAppointmentByStatusCacheKey(GetStatusByName(appointmentDisplyDto.AppointmentStatus));
            _cash.Remove(AppointmnetByStatusKey);
            return Ok(appointmentDisplyDto);

        }

        [Authorize(Roles = RoleNames.Admin + "," + RoleNames.Receptionist)]
        [HttpGet("GetTotalAppointmentForEechDoctor/")]
        public async Task<IActionResult> GetTotalAppointmentForEechDoctor()
        {
            var DtoTotalAppointmentForEachDoctor =await _appointmentService.GetTotalAppointmentForEechDoctor();
            if (DtoTotalAppointmentForEachDoctor == null)
                return BadRequest(new { message = "there in no of any Appointmnets" });
            return Ok(DtoTotalAppointmentForEachDoctor);
        }

        [Authorize(Roles = RoleNames.Admin +  "," + RoleNames.Receptionist)]
        [HttpGet("GetTotalTodayAppointmentForEechDoctor/")]
        public async Task<IActionResult> GetTotalTodayAppointmentForEechDoctor()
        {
            var DtoTotalAppointmentForEachDoctor = await _appointmentService.GetTotalTodayAppointmentForEechDoctor();
            if (DtoTotalAppointmentForEachDoctor == null)
                return BadRequest(new { message = "there in no of any Appointmnets" });
            return Ok(DtoTotalAppointmentForEachDoctor);
        }

        [Authorize(Roles = RoleNames.Admin + "," + RoleNames.Receptionist)]
        [HttpGet("GetAllAppointmentByDate/{AppointmentDate}")]
        public async Task<IActionResult> GetAllAppointmentByDate(DateTime AppointmentDate)
        {
            var ListAppointment = await _appointmentService.GetAllAppointmentByDate(AppointmentDate);
            if (ListAppointment == null)
                return BadRequest(new { message = "there in no of any Appointmnets" });
            return Ok(ListAppointment);
        }

        [Authorize(Roles = RoleNames.Admin + "," + RoleNames.Receptionist)]
        [HttpGet("GetAllAppointmentByStatus/{AppointmentStstus}")]
        public async Task<IActionResult> GetAllAppointmentByStatus(enAppointmentStatus AppointmentStstus)
        {
            var AppointmnetByStatusKey = GetAppointmentByStatusCacheKey(AppointmentStstus);
            if(_cash.TryGetValue(AppointmnetByStatusKey ,out IEnumerable<AppointmentDisplayDto> ListAppointment))
            {
                _Logger.Log(LogLevel.Information, "Find appointment by status in cash");
            }
            else
            {
                ListAppointment = await _appointmentService.GetAllAppointmentByStatus(AppointmentStstus);
                if (ListAppointment == null)
                    return BadRequest(new { message = "there in no of any Appointmnets" });
                _cash.Set(ListAppointment, AppointmnetByStatusKey ,CacheOptionsFactory.GetDefaultOptions());
            }
           
            return Ok(ListAppointment);
        } 
        
        [HttpGet("GetAllAppointmentByStatus/")]
        public async Task<IActionResult> GetDailyStatistices()
        {
            var ListAppointment = await _appointmentService.GetDailyStatistices();
            if (ListAppointment == null)
                return BadRequest(new { message = "there in no of any Appointmnets" });
            return Ok(ListAppointment);
        }

        private async Task SendRegistrationEmailAsync(string email, string patientName, DateTime date)
        {
            var message = new MimeMessage();
            message.From.Add(new MailboxAddress("Bawazeer Clinice", "abdullahbawazeer611@gmail.com"));
            message.To.Add(new MailboxAddress(patientName, email));
            message.Subject = "تم حجز موعد بنجاح";
            message.Body = new TextPart("plain")
            {
                Text = $"{patientName} There is Appointment Added Successfully in Bawazeer Clinic at date {date}"
            };

            using var client = new SmtpClient();
            try
            {
                // Gmail SMTP server
                await client.ConnectAsync("smtp.gmail.com", 587, MailKit.Security.SecureSocketOptions.StartTls);

                // كلمة مرور التطبيق (app password) إذا كنت تستخدم 2FA في حساب جوجل
                await client.AuthenticateAsync("abdullahbawazeer611@gmail.com", "abb@712433749");

                await client.SendAsync(message);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error sending email: {ex.Message}");
            }
            finally
            {
                if (client.IsConnected)
                    await client.DisconnectAsync(true);
            }

        }

        private string GetDoctorAppointmentsCacheKey(int doctorId)
        {
            return $"DoctorAppointments_{doctorId}";
        }
        
        private string GetAppointmentByStatusCacheKey(enAppointmentStatus  appointmentStatus)
        {
            return $"AllAppointmentByStatus{appointmentStatus}";
        }

    }
}

   
   

