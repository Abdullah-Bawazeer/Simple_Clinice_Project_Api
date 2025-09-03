using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SimpleClinic.Dto;
using SimpleClinic.Services.IServices;

namespace SimpleClinic.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("ResgisterNewUser")]
        public async Task<IActionResult> ResgisterNewUser(DtoUserRegister dtoUserRegister)
        {
            if(!ModelState.IsValid)
                return BadRequest(ModelState);
            if(await _authService.Register(dtoUserRegister))
            {
                return Ok(new { message = "User registered successfully" });
            }

            return BadRequest(new { message = "Registration failed" });
        }

        [HttpPost("Login")]
        public async Task<IActionResult> Login(DtoUserLogin dtoUserLogin)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            var token = await _authService.Login(dtoUserLogin);
            if (token == null)
            {
                return Unauthorized(new { message = "Invalid credentials" });
            }
            return Ok( new { Token = token });
        }


        
       


    }
}
