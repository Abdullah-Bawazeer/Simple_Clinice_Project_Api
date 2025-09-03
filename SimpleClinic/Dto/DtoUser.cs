using SimpleClinic.Model.Enum;
using System.ComponentModel.DataAnnotations;
using static SimpleClinic.Model.Enum.enRole;

namespace SimpleClinic.Dto
{
    public class DtoUserRegister
    {
        [Required]
        public string UserName { get; set; }
        [Required]
        public string Password { get; set; }
        [Required]
        public enUserRoles Role { get; set; }
       

    }

    public class DtoUserLogin
    {
        [Required]
        public string UserName { get; set; }
        [Required]
        public string Password { get; set; }
    }

}
