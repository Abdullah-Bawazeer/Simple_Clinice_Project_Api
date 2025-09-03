using Microsoft.OpenApi.Models;

namespace SimpleClinic.Extnations
{
    public static class CustomSwaggerSettings
    {
        public static void AddSwaggerGenJwtAuth(this IServiceCollection services)
        {
            services.AddSwaggerGen(options =>
            {
                // تعريف معلومات الـ Swagger
                options.SwaggerDoc("v1", new OpenApiInfo
                {
                    Version = "v1",
                    Title = "Test API",
                    Description = "Any text",
                    Contact = new OpenApiContact
                    {
                        Name = "Abdullah Bawazeer",
                        Email = "Abb@gmail.com",
                        Url = new Uri("https://myDomain.com")
                    }
                });

                // تعريف الـ Bearer Authentication
                options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    Name = "Authorization",
                    Type = SecuritySchemeType.Http,          // ← الصحيح لـ JWT
                    Scheme = "Bearer",                        // ← يجب أن تكون "Bearer"
                    BearerFormat = "JWT",
                    In = ParameterLocation.Header,
                    Description = "Enter the JWT token in the format: Bearer {your token}"
                });

                // إضافة متطلب الأمان
                options.AddSecurityRequirement(new OpenApiSecurityRequirement
            {
                {
                    new OpenApiSecurityScheme
                    {
                        Reference = new OpenApiReference
                        {
                            Type = ReferenceType.SecurityScheme,
                            Id = "Bearer"
                        },
                        Scheme = "Bearer",
                        Name = "Authorization",
                        In = ParameterLocation.Header
                    },
                    new List<string>()
                }
            });
            });
        }
    
   }
}
