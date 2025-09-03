using System.ComponentModel.DataAnnotations.Schema;

namespace SimpleClinic.Model
{
    public class Prescription :AuditableEntity
    {
        public int PrescriptionID { get; set; }
        [ForeignKey("MedicalRecord")]
        public int MedicalRecordID { get; set; }
        public string MedicationName { get; set; }
        public string  Dosage { get; set; }
        public string Frequency { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string SpecialInstructions { get; set; }

        public MedicalRecord MedicalRecord { get; set; }
    }
}
