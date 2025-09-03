using AutoMapper;
using Microsoft.AspNetCore.Http.HttpResults;
using SimpleClinic.Dto;
using SimpleClinic.Model;
using SimpleClinic.Services.IServices;

namespace SimpleClinic.Services
{
    public class PatientService :IPatientService
    {
        private readonly IUnitOfWork _unitOfWork;
       private readonly IMapper _mapper;
        public PatientService(IUnitOfWork unitOfWork , IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<int> AddPatient(DtoPatient dtoPatient)
        {
            // افتح transaction
            using var transaction = await _unitOfWork._dbContext.Database.BeginTransactionAsync(); // تأكد أن Context موجود في الـ UnitOfWork

            try
            {
                // تحويل الـ DTO إلى Person
                Person person = _mapper.Map<Person>(dtoPatient);

                // أضف الشخص بدون حفظ
                person = await _unitOfWork.Persons.AddOneAsync(person);
                if (person == null)
                    throw new Exception("فشل إضافة الشخص");

                // أنشئ المريض وأضفه بدون حفظ
                var patient = new Patient { Person = person};
                var result = await _unitOfWork.Patients.AddOneAsync(patient);
                if (result == null)
                    throw new Exception("فشل إضافة المريض");

                // حفظ الكل مرة واحدة
                await _unitOfWork.CommitChangesAsync();

                // تأكيد الـ transaction
                await transaction.CommitAsync();

                return result.PatientID;
            }
            catch (Exception)
            {
                // في حال أي خطأ → تراجع عن كل التغييرات
                await transaction.RollbackAsync();
                return 0;
            }
        }


        public async Task<bool> DeletePatient(int PatientId)
        {
            // افتح transaction
            using var transaction = await _unitOfWork._dbContext.Database.BeginTransactionAsync(); // تأكد أن Context موجود في الـ UnitOfWork

            try
            {
                var patient = await _unitOfWork.Patients.SelectOneAsync(x=>x.PatientID == PatientId, "Appointments");
                if (patient == null)
                    return false;

                var person = await _unitOfWork.Persons.SelectOneAsync(x => x.PersonID == patient.PersonID);
                if (person == null)
                    return false;
                if(patient.Appointments!=null)
                {
                    await _unitOfWork.Appointments.DeleteRangeAsync(patient.Appointments);
                }
                await _unitOfWork.Patients.DeleteOneAsync(patient);
                await _unitOfWork.Persons.DeleteOneAsync(person);
                await _unitOfWork.CommitChangesAsync();
                await transaction.CommitAsync();
                return true;
            }
            catch (Exception)
            {
                // في حال أي خطأ → تراجع عن كل التغييرات
                await transaction.RollbackAsync();
                return false;
            }
           
        }

        public async Task<DtoPatient> FindPatient(int PatientId)
        {
            var patient = await _unitOfWork.Patients.SelectOneAsync(x => x.PatientID == PatientId, "Person");
            if (patient == null)
                return null;
           
            var DtoPatient =_mapper.Map<DtoPatient>(patient);
            return DtoPatient;
        }

        public async Task<List<DtoPatient>> GetAllPatients()
        {
            var patients = await _unitOfWork.Patients.FindAllAsync("Person");
            if (!patients.Any())
                return null;
         
            List<DtoPatient> dtoPatients = _mapper.Map<List<DtoPatient>>(patients);
            return dtoPatients;
        }

        public async Task<DtoPatient> UpdatePatient(int id,DtoPatient dtoPatient)
        {
            // افتح transaction
            using var transaction = await _unitOfWork._dbContext.Database.BeginTransactionAsync(); // تأكد أن Context موجود في الـ UnitOfWork

            try
            {
                var patient = await _unitOfWork.Patients.FindByIDAsync(id);
                if (patient == null)
                    return null;

                var person = await _unitOfWork.Persons.FindByIDAsync(patient.PersonID);
                if (person == null)
                    return null;
                person.PersonID = patient.PersonID;
                person.Name = dtoPatient.Name;
                person.DateOfBirth = dtoPatient.DateOfBirth;
                person.Gender = dtoPatient.Gender;
                person.PhoneNumber = dtoPatient.PhoneNumber;
                person.Email = dtoPatient.Email;
                person.Address = dtoPatient.Address;
                await _unitOfWork.Persons.UpdateOneAsync(person);
                await _unitOfWork.CommitChangesAsync();
                transaction.Commit();
                return dtoPatient;
            }
            catch (Exception)
            {
                // في حال أي خطأ → تراجع عن كل التغييرات
                await transaction.RollbackAsync();
                return null;
            }

           
        }
    }
}




//using AutoMapper;
//using Microsoft.AspNetCore.Http.HttpResults;
//using SimpleClinic.Dto;
//using SimpleClinic.Model;
//using SimpleClinic.Services.IServices;

//namespace SimpleClinic.Services
//{
//    public class PatientService : IPatientService
//    {
//        private readonly IUnitOfWork _unitOfWork;
//        private readonly IMapper _mapper;
//        public PatientService(IUnitOfWork unitOfWork, IMapper mapper)
//        {
//            _unitOfWork = unitOfWork;
//            _mapper = mapper;
//        }

//        public async Task<int> AddPatient(DtoPatient dtoPatient)
//        {

//            Person person = _mapper.Map<Person>(dtoPatient);
//            person = await _unitOfWork.Persons.AddOneAsync(person);
//            if (person == null)
//                return 0;

//            var patient = new Patient { PersonID = person.PersonID };
//            var result = await _unitOfWork.Patients.AddOneAsync(patient);

//            if (result == null)
//                return 0;
//            return result.PatientID;
//        }

//        public async Task<bool> DeletePatient(int PatientId)
//        {
//            var patient = await _unitOfWork.Patients.FindByIDAsync(PatientId);
//            if (patient == null)
//                return false;

//            var person = await _unitOfWork.Persons.SelectOneAsync(x => x.PersonID == patient.PersonID);
//            if (person == null)
//                return false;

//            await _unitOfWork.Patients.DeleteOneAsync(patient);
//            await _unitOfWork.Persons.DeleteOneAsync(person);
//            return true;
//        }

//        public async Task<DtoPatient> FindPatient(int PatientId)
//        {
//            var patient = await _unitOfWork.Patients.SelectOneAsync(x => x.PatientID == PatientId, "Person");
//            if (patient == null)
//                return null;
//            var DtoPatient = new DtoPatient
//            {
//                PatientID = patient.PatientID,
//                Name = patient.Person.Name,
//                DateOfBirth = patient.Person.DateOfBirth,
//                Gender = patient.Person.Gender,
//                PhoneNumber = patient.Person.PhoneNumber,
//                Email = patient.Person.Email,
//                Address = patient.Person.Address,
//            };
//            var DtoPatient = _mapper.Map<DtoPatient>(patient);
//            return DtoPatient;
//        }

//        public async Task<List<DtoPatient>> GetAllPatients()
//        {
//            var patients = await _unitOfWork.Patients.FindAllAsync("Person");
//            if (!patients.Any())
//                return null;
//            var DtoPatients = patients.Select(
//                  patient => new DtoPatient
//                  {
//                      PatientID = patient.PatientID,
//                      Name = patient.Person.Name,
//                      DateOfBirth = patient.Person.DateOfBirth,
//                      Gender = patient.Person.Gender,
//                      PhoneNumber = patient.Person.PhoneNumber,
//                      Email = patient.Person.Email,
//                      Address = patient.Person.Address,
//                  }).ToList();
//            List<DtoPatient> dtoPatients = _mapper.Map<List<DtoPatient>>(patients);
//            return dtoPatients;
//        }

//        public async Task<DtoPatient> UpdatePatient(int id, DtoPatient dtoPatient)
//        {
//            var patient = await _unitOfWork.Patients.FindByIDAsync(id);
//            if (patient == null)
//                return null;

//            var person = await _unitOfWork.Persons.FindByIDAsync(patient.PersonID);
//            if (person == null)
//                return null;
//            person.PersonID = patient.PersonID;
//            person.Name = dtoPatient.Name;
//            person.DateOfBirth = dtoPatient.DateOfBirth;
//            person.Gender = dtoPatient.Gender;
//            person.PhoneNumber = dtoPatient.PhoneNumber;
//            person.Email = dtoPatient.Email;
//            person.Address = dtoPatient.Address;
//            await _unitOfWork.Persons.UpdateOneAsync(person);
//            return dtoPatient;
//        }
//    }
//}
