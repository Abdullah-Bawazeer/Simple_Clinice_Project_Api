namespace SimpleClinic.Model
{
    public class MedicalRecord :AuditableEntity
    {
        public int MedicalRecordID { get; set; }
        public string VisitDescription { get; set; }
        public string Diagnosis { get; set; }
        public string AdditionalNotes { get; set; }

        public Prescription? Prescription { get; set; }
        public Appointment Appointment { get; set; }
                
    }
}
