using SimpleClinic.Dto;
using SimpleClinic.Model;

namespace SimpleClinic.Services.IServices
{
    public interface IAuthService
    {
        Task<bool> Register(DtoUserRegister dtoUserRegister);
        Task<string> Login(DtoUserLogin dtoUserLogin);
        Task<string> GenerateTokent(ApplicationUser user);
    }
}
