using SimpleClinic.Model;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using static SimpleClinic.Model.Enum.clsEnum;

namespace SimpleClinic.Dto
{
    public class DtoAppointment
    {
        public int AppointmentId { get; set; }
        public DateTime Date { get; set; }

        // الدكتور يتم اختياره من قائمة موجودة
        public int DoctorId { get; set; }
        //public string DoctorName { get; set; }
        // بيانات المريض (سيتم إنشاؤه من هذا الكائن)
        public string PatientName { get; set; }
        [Required]
        public DateTime DateOfBirth { get; set; }
        [Required]
        public string PatientGender { get; set; }
        [Required]
        public string PatientPhoneNumber { get; set; }
        [Required, EmailAddress]
        public string PatientEmail { get; set; }
        [Required]
        public string PatientAddress { get; set; }
        public enAppointmentStatus AppointmentStatus { get; set; }
        // الدفع
        public decimal AmountPaid { get; set; }
        public string PaymentMethod { get; set; } = "Cash";
        public string AdditionalNotes { get; set; } = "No";
    }
}
