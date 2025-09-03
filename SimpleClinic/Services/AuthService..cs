using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using SimpleClinic.Dto;
using SimpleClinic.Model;
using SimpleClinic.Services.IServices;
using System.IdentityModel.Tokens.Jwt;
using System.Net.Sockets;
using System.Security.Claims;
using System.Text;

namespace SimpleClinic.Services
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IUnitOfWork _unitOfWork;
        private readonly RoleManager<IdentityRole> _roleManager;
        public IConfiguration _Configuration { get; }
        public AuthService(UserManager<ApplicationUser> userManager, IUnitOfWork unitOfWork ,
            IConfiguration configuration , RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _unitOfWork = unitOfWork;
            _Configuration = configuration;
            _roleManager = roleManager;
        }

       

        public async Task<string> GenerateTokent(ApplicationUser user)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name , user.UserName),
                new Claim(ClaimTypes.NameIdentifier , user.Id),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())    
            };
            var Roles = await _userManager.GetRolesAsync(user);
            foreach (var Role in Roles)
            {
                claims.Add(new Claim(ClaimTypes.Role, Role));
            }
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_Configuration["Jwt:SecretKey"]));
            var SC = new SigningCredentials(key ,SecurityAlgorithms.HmacSha256);
            var token = new JwtSecurityToken
            (
                 claims: claims,
                 issuer: _Configuration["Jwt:Issuer"],
                 audience: _Configuration["Jwt:Audience"],
                 expires: DateTime.Now.AddDays(1),
                 signingCredentials: SC
             );

            var _token = new
            {
                toket = new JwtSecurityTokenHandler().WriteToken(token),
                expiration = token.ValidTo
            };
            
            return new JwtSecurityTokenHandler().WriteToken(token);

        }

        public async Task<string> Login(DtoUserLogin dtoUserLogin)
        {
            var user = await _userManager.FindByNameAsync(dtoUserLogin.UserName);
            if (user != null && await _userManager.CheckPasswordAsync(user, dtoUserLogin.Password)) 
            {
                return await GenerateTokent(user);
            }
            return null;
        }

        public async Task<bool> Register(DtoUserRegister dtoUserRegister)
        {
            try
            {
                var User = new ApplicationUser
                {
                    UserName = dtoUserRegister.UserName,
                };

                IdentityResult result  = await _userManager.CreateAsync(User ,dtoUserRegister.Password);
                if (result.Succeeded)
                {

                    await _userManager.AddToRoleAsync(User, dtoUserRegister.Role.ToString());
                    return true;
                }
                Console.WriteLine($"User Creation Result :{result.Succeeded} ,errors :{string.Join(",", result.Errors.Select(e => e.Description))}");
                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error during user registration: {ex.Message}");
                return false;
            }
        }

      


    }
}

