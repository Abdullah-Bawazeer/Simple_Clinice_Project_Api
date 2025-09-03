using AutoMapper;
using SimpleClinic.Dto;
using SimpleClinic.Model;
using SimpleClinic.Services.IServices;
using System.Collections.Generic;

namespace SimpleClinic.Services
{
    public class DoctorService : IDoctorService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        public DoctorService(IUnitOfWork unitOfWork , IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<DtoDoctor> AddDoctor(DtoDoctor dtoDoctor)
        {

            // افتح transaction
            using var transaction = await _unitOfWork._dbContext.Database.BeginTransactionAsync(); // تأكد أن Context موجود في الـ UnitOfWork

            try
            {
               
                var person = _mapper.Map<Person>(dtoDoctor);
                var doctor = new Doctor
                {
                    Specialization = dtoDoctor.Specialization,
                    Person = person // اربط الشخص مباشرة بالـ Doctor
                };

                // أضف الـ Doctor فقط (بما أنه يحتوي على الـ Person ككيان مرتبط)
                await _unitOfWork.Doctors.AddOneAsync(doctor);

                // في النهاية حفظ مرة واحدة
                await _unitOfWork.CommitChangesAsync();
                await transaction.CommitAsync();

                dtoDoctor.DoctorID = doctor.DoctorID;
                return dtoDoctor;

            }
            catch (Exception)
            {
                // في حال أي خطأ → تراجع عن كل التغييرات
                await transaction.RollbackAsync();
                return null;
            }

         
        }

        public async Task<bool> DeleteDoctor(int DoctorId)
        {

            using var transaction = await _unitOfWork._dbContext.Database.BeginTransactionAsync(); // تأكد أن Context موجود في الـ UnitOfWork

            try
            {
                var doctorInfo = await _unitOfWork.Doctors.FindByIDAsync(DoctorId);
                if (doctorInfo == null)
                    return false;

                var personInfo = await _unitOfWork.Persons.SelectOneAsync(x => x.PersonID == doctorInfo.PersonID);
                if (personInfo == null)
                    return false;

                await _unitOfWork.Doctors.DeleteOneAsync(doctorInfo);
                await _unitOfWork.Persons.DeleteOneAsync(personInfo);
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

        public async Task<DtoDoctor> FindDoctor(int DoctorId)
        {
            var doctor = await _unitOfWork.Doctors.SelectOneAsync(x => x.DoctorID == DoctorId, "Person");
           
            var dtoDoctor = _mapper.Map<DtoDoctor>(doctor);
            return dtoDoctor;
        }

        public async Task<DtoDoctor> FindDoctorByName(string DoctorName)
        {
            var doctor = await _unitOfWork.Doctors.SelectOneAsync(x => x.Person.Name == DoctorName, "Person");
            var dtoDoctor = _mapper.Map<DtoDoctor>(doctor);
            return dtoDoctor;
        }

        public async Task<List<DtoDoctor>> GetAllDoctors()
        {
            var doctors = await _unitOfWork.Doctors.FindAllAsync("Person");
            if (doctors == null )
                return null;
           
            List<DtoDoctor> dtoDoctors = _mapper.Map<List<DtoDoctor>>(doctors);
            return dtoDoctors;
        }
    
    }

}






//using AutoMapper;
//using SimpleClinic.Dto;
//using SimpleClinic.Model;
//using SimpleClinic.Services.IServices;
//using System.Collections.Generic;

//namespace SimpleClinic.Services
//{
//    public class DoctorService : IDoctorService
//    {
//        private readonly IUnitOfWork _unitOfWork;
//        private readonly IMapper _mapper;
//        public DoctorService(IUnitOfWork unitOfWork , IMapper mapper)
//        {
//            _unitOfWork = unitOfWork;
//            _mapper = mapper;
//        }

//        public async Task<DtoDoctor> AddDoctor(DtoDoctor dtoDoctor)
//        {
//            // إضافة بيانات الشخص
//            //var person = new Person
//            //{
//            //    Name = dtoDoctor.Name,
//            //    DateOfBirth = dtoDoctor.DateOfBirth,
//            //    Gender = dtoDoctor.Gender,
//            //    PhoneNumber = dtoDoctor.PhoneNumber,
//            //    Email = dtoDoctor.Email,
//            //    Address = dtoDoctor.Address
//            //};
//            var person = _mapper.Map<Person>(dtoDoctor);

//            person = await _unitOfWork.Persons.AddOneAsync(person);

//            // إضافة بيانات الدكتور وربطها بالشخص
//            var doctor = new Doctor
//            {
//                PersonID = person.PersonID,
//                Specialization = dtoDoctor.Specialization
//            };

//            doctor = await _unitOfWork.Doctors.AddOneAsync(doctor);
//            dtoDoctor.DoctorID = doctor.DoctorID;
//            return dtoDoctor;
//        }

//        public async Task<bool> DeleteDoctor(int DoctorId)
//        {
//            var doctorInfo = await _unitOfWork.Doctors.FindByIDAsync(DoctorId);
//            if (doctorInfo == null)
//                return false;

//            var personInfo = await _unitOfWork.Persons.SelectOneAsync(x => x.PersonID == doctorInfo.PersonID);
//            if (personInfo == null)
//                return false;

//            await _unitOfWork.Doctors.DeleteOneAsync(doctorInfo);
//            await _unitOfWork.Persons.DeleteOneAsync(personInfo);
//            return true;
//        }

//        public async Task<DtoDoctor> FindDoctor(int DoctorId)
//        {
//            var doctor = await _unitOfWork.Doctors.SelectOneAsync(x => x.DoctorID == DoctorId, "Person");
//            //var dtoDoctor = new DtoDoctor
//            //{
//            //    DoctorID = doctor.DoctorID,
//            //    Name = doctor.Person.Name,
//            //    DateOfBirth = doctor.Person.DateOfBirth,
//            //    Gender = doctor.Person.Gender,
//            //    PhoneNumber = doctor.Person.PhoneNumber,
//            //    Email = doctor.Person.Email,
//            //    Address = doctor.Person.Address,
//            //    Specialization = doctor.Specialization
//            //};
//            var dtoDoctor = _mapper.Map<DtoDoctor>(doctor);
//            return dtoDoctor;
//        }

//        public async Task<List<DtoDoctor>> GetAllDoctors()
//        {
//            var doctors = await _unitOfWork.Doctors.FindAllAsync("Person");
//            if (doctors == null )
//                return null;
//            //var dtoDoctors = doctors.Select(
//            //    doctor => new DtoDoctor
//            //    {
//            //        DoctorID = doctor.DoctorID,
//            //        Name = doctor.Person!.Name,
//            //        DateOfBirth = doctor.Person!.DateOfBirth,
//            //        Gender = doctor.Person!.Gender,
//            //        PhoneNumber = doctor.Person!.PhoneNumber,
//            //        Email = doctor.Person!.Email,
//            //        Address = doctor.Person!.Address,
//            //        Specialization = doctor.Specialization
//            //    }).ToList();
//            List<DtoDoctor> dtoDoctors = _mapper.Map<List<DtoDoctor>>(doctors);
//            return dtoDoctors;
//        }
    
//    }

//}
