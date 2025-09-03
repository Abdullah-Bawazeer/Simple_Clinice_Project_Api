using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Runtime.CompilerServices;
using System.Text;
using System.Xml.Serialization;

namespace SimpleClinic.Extnations
{
    public static class CustomJwtAuth
    {
        public static void AddCustomjwtAuth(this IServiceCollection services , ConfigurationManager configuration)
        {
            services.AddAuthentication(O =>
            {
                O.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                O.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
                O.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
            }).AddJwtBearer(options =>
            {
                options.RequireHttpsMetadata = false;
                options.SaveToken = true;
                options.TokenValidationParameters = new TokenValidationParameters()
                {
                    ValidateIssuer = true,
                    ValidIssuer = configuration["Jwt:Issuer"],
                    ValidateAudience = true,
                    ValidAudience = configuration["Jwt:Audience"],
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["Jwt:SecretKey"]))
                };
            });
        }
    }
}
