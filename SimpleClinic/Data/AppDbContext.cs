using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SimpleClinic.Model;
using System.Security.Claims;

namespace SimpleClinic.Data
{
    public class AppDbContext : IdentityDbContext<ApplicationUser>
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        public AppDbContext(DbContextOptions<AppDbContext> options , IHttpContextAccessor httpContextAccessor) : base(options)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public DbSet<Person> Persons { get; set; }
        public DbSet<Doctor> Doctors { get; set; }
        public DbSet<Patient> Patients { get; set; }
        public DbSet<Prescription> Prescriptions { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<MedicalRecord> MedicalRecords { get; set; }
        public DbSet<Appointment> Appointments { get; set; }

        public override int SaveChanges()
        {
            AddAuditInfo();
            return base.SaveChanges();
        }

        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = new CancellationToken())
        {
            AddAuditInfo();
            return base.SaveChangesAsync(cancellationToken);
        }

        private void AddAuditInfo()
        {
            var userName = _httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "Anonymous";
            var entries = ChangeTracker.Entries()
                .Where(e => e.Entity is AuditableEntity && (e.State == EntityState.Added || e.State == EntityState.Modified));

            foreach (var entry in entries)
            {
                var entity =(AuditableEntity) entry.Entity;
                if ((entry.State == EntityState.Added))
                {
                    entity.CreatedAt = DateTime.UtcNow;
                    entity.CreatedBy = userName;
                }
                else if(entry.State == EntityState.Modified)
                {
                    entity.UpdatedAt = DateTime.UtcNow;
                    entity.UpdatedBy = userName;
                }
            }

        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Person ↔ Patient (1:1)
            modelBuilder.Entity<Patient>()
                .HasOne(p => p.Person)
                .WithOne(pers => pers.Patient)
                .HasForeignKey<Patient>(p => p.PersonID)
                .OnDelete(DeleteBehavior.Cascade)
                .IsRequired();

            // Person ↔ Doctor (1:1)
            modelBuilder.Entity<Doctor>()
                .HasOne(d => d.Person)
                .WithOne(pers => pers.Doctor)
                .HasForeignKey<Doctor>(d => d.PersonID)
                .OnDelete(DeleteBehavior.Cascade)
                .IsRequired();

            // Appointment ↔ Patient (Many-to-One)
            modelBuilder.Entity<Appointment>()
                .HasOne(a => a.Patient)
                .WithMany(p => p.Appointments)
                .HasForeignKey(a => a.PatientID)
                .OnDelete(DeleteBehavior.Restrict);

            // Appointment ↔ Doctor (Many-to-One)
            modelBuilder.Entity<Appointment>()
                .HasOne(a => a.Doctor)
                .WithMany(d => d.Appointments)
                .HasForeignKey(a => a.DoctorID)
                .OnDelete(DeleteBehavior.Restrict);

            // Appointment ↔ MedicalRecord (1:1 optional)
            modelBuilder.Entity<Appointment>()
                .HasOne(a => a.MedicalRecord)
                .WithOne(m => m.Appointment)
                .HasForeignKey<Appointment>(a => a.MedicalRecordID)
                .OnDelete(DeleteBehavior.NoAction);

            // Appointment ↔ Payment (1:1 optional)
            modelBuilder.Entity<Appointment>()
                .HasOne(a => a.Payment)
                .WithMany()
                .HasForeignKey(a => a.PaymentID)
                .OnDelete(DeleteBehavior.NoAction);

            // Payment.AmountPaid precision
            modelBuilder.Entity<Payment>()
                .Property(p => p.AmountPaid)
                .HasColumnType("decimal(18,2)");

            // Seeding Roles
            const string adminRoleId = "a18be9c0-aa65-4af8-bd17-002f23242091";
            const string doctorRoleId = "a18be9c0-aa65-4af8-bd17-002f23242092";
            const string receptionistRoleId = "a18be9c0-aa65-4af8-bd17-002f23242093";

            modelBuilder.Entity<IdentityRole>().HasData(
                new IdentityRole
                {
                    Id = adminRoleId,
                    Name = "Admin",
                    NormalizedName = "ADMIN"
                },
                new IdentityRole
                {
                    Id = doctorRoleId,
                    Name = "Doctor",
                    NormalizedName = "DOCTOR"
                },
                new IdentityRole
                {
                    Id = receptionistRoleId,
                    Name = "Receptionist",
                    NormalizedName = "RECEPTIONIST"
                }
            );
        }
    
    }
}
