using System.ComponentModel.DataAnnotations.Schema;

namespace SimpleClinic.Model
{
    public class Doctor
    {
        public int DoctorID { get; set; }

        [ForeignKey("PersonID")]
        public int PersonID { get; set; }
        public Person Person { get; set; }
        public string Specialization { get; set; }

        public string? UserId { get; set; }
        public ApplicationUser? User { get; set; }
        public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();

    }
}
