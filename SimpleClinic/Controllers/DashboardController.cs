using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using SimpleClinic.Dto;
using SimpleClinic.Extnations;
using static SimpleClinic.Model.Enum.enRole;

namespace SimpleClinic.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = RoleNames.Admin)]
    public class DashboardController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMemoryCache _cash;
        private readonly ILogger<DashboardController> _logger;
        public DashboardController(IUnitOfWork unitOfWork ,IMemoryCache cache , ILogger<DashboardController> logger)
        {
            _unitOfWork = unitOfWork;
            _cash = cache;
            _logger = logger;
        } 

        [HttpGet("stats")]
        public async Task<IActionResult> GetDashboardStats()
        {
            var DashboardStatsCashKey = "DashboardStatsCash";
            if(_cash.TryGetValue(DashboardStatsCashKey ,out DashboardStatsDto stats))
            {
                _logger.Log(LogLevel.Information, "Not found Dashboard Stats int Cash");
            }
            else
            {

                var AllAppointment = await _unitOfWork.Appointments.FindAllAsync("Doctor.Person", "Patient.Person", "Payment");
                var today = DateTime.Today.Date;
                var thisMonth = new DateTime(today.Year, today.Month, 1);
                stats = new DashboardStatsDto
                {
                    TotalPatients = (await _unitOfWork.Appointments.FindAllAsync()).Count(),
                    TotalDoctors = (await _unitOfWork.Doctors.FindAllAsync()).Count(),
                    TotalAppointments = AllAppointment.Count(),
                    TotalIncome = AllAppointment.Sum(x => x.Payment?.AmountPaid ?? 0),
                    AppointmentsToday = AllAppointment.Count(x => x.AppointmentDateTime == today),
                    AppointmentsThisMonth = AllAppointment.Count(a => a.AppointmentDateTime >= thisMonth),
                    IncomeToday = AllAppointment.Where(x => x.AppointmentDateTime == today).Sum(x => x.Payment?.AmountPaid ?? 0),
                    TopDoctors = AllAppointment
                    .GroupBy(a => a.Doctor.DoctorID)
                    .Select(g => new DoctorPerformanceDto
                    {
                        DoctorName = g.First().Doctor.Person.Name,
                        AppointmentCount = g.Count(),
                        TotalIncome = g.Sum(a => a.Payment?.AmountPaid ?? 0)
                    })
                    .OrderByDescending(d => d.AppointmentCount)
                    .Take(3)
                    .ToList(),


                    PaymentMethodStats = AllAppointment
                    .Where(a => a.Payment != null)
                    .GroupBy(a => a.Payment.PaymentMethod)
                    .Select(g => new PaymentMethodStatsDto
                    {
                        PaymentMethod = g.Key,
                        TotalAmount = g.Sum(p => p.Payment.AmountPaid)
                    })
                    .ToList()
                };
                _cash.Set(DashboardStatsCashKey, stats, CacheOptionsFactory.GetDefaultOptions());
            }

            return Ok(stats);

        
        }
    }
}
