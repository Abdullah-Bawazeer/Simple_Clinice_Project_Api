
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using SimpleClinic.Data;
using SimpleClinic.Extnations;
using SimpleClinic.Mapping;
using SimpleClinic.Model;
using SimpleClinic.Services;
using SimpleClinic.Services.IServices;


namespace SimpleClinic
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddDbContext<AppDbContext>(Options =>
            {
                Options.UseSqlServer(builder.Configuration.GetConnectionString("MyConniection"));
            });
            builder.Services.AddLogging(cfg => {
                cfg.AddDebug();
            });

            builder.Services.AddControllers();
            builder.Services.AddAutoMapper(typeof(MappingProfile));
            builder.Services.AddMemoryCache(
                Options =>
                {
                   // Options.SizeLimit = 1024;// optional
            });

            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();
            builder.Services.AddTransient<IUnitOfWork,UnitOfWork>();
            builder.Services.AddScoped<IDoctorService, DoctorService>();
            builder.Services.AddScoped<IPatientService, PatientService>();
            builder.Services.AddScoped<IAppointmentService, AppointmentService>();
            builder.Services.AddScoped<IMedicalRecordService, MedicalRecordService>();
            builder.Services.AddScoped<IAuthService, AuthService>();
            builder.Services.AddHttpContextAccessor();
            builder.Services.AddScoped<ICurrentUserService, CurrentUserService>();
            builder.Services.AddScoped<IPrescriptionService, PrescriptionService>();
            builder.Services.AddScoped<ISendEmailService, SendEmailService>();
            builder.Services.AddScoped<IPdfGeneratorService, PdfGeneratorService>();

            builder.Services.AddIdentity<ApplicationUser, IdentityRole>(
                    // options => { // Password settings
                    // options.Password.RequireDigit = true;
                    //options.Password.RequireLowercase = true;
                    //options.Password.RequireNonAlphanumeric = false;
                    //options.Password.RequireUppercase = true;
                    //options.Password.RequiredLength = 8;

                    //// User settings
                    //options.User.RequireUniqueEmail = true;

                    //// Email confirmation required
                    //options.SignIn.RequireConfirmedEmail = false;
                    //options.SignIn.RequireConfirmedPhoneNumber = false; // Can be set to true if needed

                    // Account lockout settings
                    //options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
                    //options.Lockout.MaxFailedAccessAttempts = 5;
                    //options.Lockout.AllowedForNewUsers = true;

                    // Token settings
                    //options.Tokens.EmailConfirmationTokenProvider = TokenOptions.DefaultEmailProvider;
                    //options.Tokens.ChangeEmailTokenProvider = TokenOptions.DefaultEmailProvider;
                    //options.Tokens.PasswordResetTokenProvider = TokenOptions.DefaultEmailProvider;}
                    //
                    )
            .AddEntityFrameworkStores<AppDbContext>()
            .AddDefaultTokenProviders();


            builder.Services.AddCustomjwtAuth(builder.Configuration);

            // we used it to disply enum is multy choise
            builder.Services.AddSwaggerGen(options =>
            {
                options.UseInlineDefinitionsForEnums(); // ?? ??? ?? ?????
            });
            builder.Services.AddSwaggerGenJwtAuth();

            var app = builder.Build();
           
            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();
            app.UseAuthentication();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
