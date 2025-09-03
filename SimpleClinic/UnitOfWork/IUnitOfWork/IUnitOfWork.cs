using SimpleClinic.Data;
using SimpleClinic.Model;

public interface IUnitOfWork : IDisposable
{
    AppDbContext _dbContext { get; }
    IRepository<Appointment> Appointments { get; }
    IRepository<Doctor> Doctors { get; }
    IRepository<MedicalRecord> MedicalRecords { get; }
    IRepository<Patient> Patients { get; }
    IRepository<Payment> Payments { get; }
    IRepository<Person> Persons { get; }
    IRepository<Prescription> Prescriptions { get; }

    Task<int> CommitChangesAsync();
}
