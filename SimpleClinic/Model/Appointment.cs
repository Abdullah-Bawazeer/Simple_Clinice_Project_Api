using System.ComponentModel.DataAnnotations.Schema;
using static SimpleClinic.Model.Enum.clsEnum;

namespace SimpleClinic.Model
{
   

    public class Appointment :AuditableEntity
    {
       
        public int AppointmentID { get; set; }
        [ForeignKey("Patient")]
        public int PatientID { get; set; }
        [ForeignKey("Doctor")]
        public int DoctorID { get; set; }
        [Column(TypeName ="Date")]
        public DateTime AppointmentDateTime { get; set; }
        public enAppointmentStatus AppointmentStatus { get; set; }
        [ForeignKey("MedicalRecord")]
        public int? MedicalRecordID { get; set; }
        [ForeignKey("Payment")]
        public int? PaymentID { get; set; }
        
        public Patient Patient { get; set; } =null!;
        public Doctor Doctor { get; set; } = null!;
        public Payment? Payment { get; set; }
        public MedicalRecord? MedicalRecord { get; set; }
    }
}
