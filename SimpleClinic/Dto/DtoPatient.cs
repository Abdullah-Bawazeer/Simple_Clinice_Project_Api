using System.ComponentModel.DataAnnotations;

namespace SimpleClinic.Dto
{
    public class DtoPatient
    {
        //personal info
        [Required]
        public int PatientID { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        public DateTime DateOfBirth { get; set; }
        [Required]
        public string Gender { get; set; }
        [Required]
        public string PhoneNumber { get; set; }
        [Required, EmailAddress]
        public string Email { get; set; }
        [Required]
        public string Address { get; set; }
       
    }
}
