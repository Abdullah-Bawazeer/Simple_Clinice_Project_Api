using SimpleClinic.Data;
using SimpleClinic.Model;

public class UnitOfWork : IUnitOfWork
{
    public readonly AppDbContext _dbContext;

    public UnitOfWork(AppDbContext dbContext)
    {
        _dbContext = dbContext;
        Appointments = new Repository<Appointment>(_dbContext);
        Doctors = new Repository<Doctor>(_dbContext);
        MedicalRecords = new Repository<MedicalRecord>(_dbContext);
        Payments = new Repository<Payment>(_dbContext);
        Persons = new Repository<Person>(_dbContext);
        Patients = new Repository<Patient>(_dbContext);
        Prescriptions = new Repository<Prescription>(_dbContext);
    }

    public IRepository<Appointment> Appointments { get; private set; }
    public IRepository<Doctor> Doctors { get; private set; }
    public IRepository<MedicalRecord> MedicalRecords { get; private set; }
    public IRepository<Patient> Patients { get; private set; }
    public IRepository<Payment> Payments { get; private set; }
    public IRepository<Person> Persons { get; private set; }
    public IRepository<Prescription> Prescriptions { get; private set; }

    AppDbContext IUnitOfWork._dbContext => _dbContext;

    public async Task<int> CommitChangesAsync()
    {
        return await _dbContext.SaveChangesAsync();
    }

    public void Dispose()
    {
        _dbContext.Dispose();
    }
}
