using SimpleClinic.Model;
using static SimpleClinic.Model.Enum.clsEnum;

namespace SimpleClinic.Dto
{
    public class AppointmentDisplayDto
    {
        public int AppointmentId { get; set; }
        public DateTime Date { get; set; }

        // معلومات مختصرة عن المريض
        public string PatientName { get; set; }
        public string PatientPhone { get; set; }
        public string AppointmentStatus { get; set; }
        

        // اسم الدكتور فقط
        public string DoctorName { get; set; }
        public string DoctorSpecialization { get; set; }

        // معلومات الدفع
        public decimal AmountPaid { get; set; }
    }
}
