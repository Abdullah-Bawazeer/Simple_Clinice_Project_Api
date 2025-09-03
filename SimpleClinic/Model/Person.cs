using System.ComponentModel.DataAnnotations.Schema;

namespace SimpleClinic.Model
{
    public class Person
    {
        public int PersonID { get; set; }
        public string Name { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string Gender { get; set; }
        public string PhoneNumber { get; set;}
        public string Email { get; set;}
        public string Address { get; set;}

        [InverseProperty("Person")]
        public Patient? Patient { get; set; }
        [InverseProperty("Person")]
        public Doctor? Doctor { get; set; }
    }
}
