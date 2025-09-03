using AutoMapper;
using SimpleClinic.Dto;
using SimpleClinic.Model;
using SimpleClinic.Model.Enum;
using SimpleClinic.Services.IServices;
using System.Reflection.Metadata.Ecma335;
using static SimpleClinic.Model.Enum.clsEnum;
using SmtpClient = MailKit.Net.Smtp.SmtpClient;
using Microsoft.EntityFrameworkCore.Storage;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace SimpleClinic.Services
{
    public class AppointmentService : IAppointmentService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ISendEmailService _sendEmailService;
      

        public AppointmentService(IUnitOfWork unitOfWork, IMapper mapper, ISendEmailService sendEmailService)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            this._sendEmailService = sendEmailService;
        }

        public async Task<DtoAppointment> AddNewAppointment(DtoAppointment dtoAppointment)
        {
            using var transaction = await _unitOfWork._dbContext.Database.BeginTransactionAsync();

            try
            {
                var person = _mapper.Map<Person>(dtoAppointment);
                person = await _unitOfWork.Persons.AddOneAsync(person);
                if (person == null)
                    return null;

                var patient = new Patient { Person = person };
                patient = await _unitOfWork.Patients.AddOneAsync(patient);
                if (patient == null)
                    return null;

                var payment = new Payment
                {
                    PaymentDate = DateTime.Now,
                    PaymentMethod = dtoAppointment.PaymentMethod,
                    AmountPaid = dtoAppointment.AmountPaid,
                    AdditionalNotes = dtoAppointment.AdditionalNotes,
                };
                payment = await _unitOfWork.Payments.AddOneAsync(payment);
                if (payment == null)
                    return null;

                var appointment = new Appointment
                {
                    Patient = patient,
                    DoctorID = dtoAppointment.DoctorId,
                    AppointmentDateTime = dtoAppointment.Date,
                    AppointmentStatus = enAppointmentStatus.New,
                    Payment = payment,
                };
                appointment = await _unitOfWork.Appointments.AddOneAsync(appointment);
                if (appointment == null)
                    return null;

                await _unitOfWork.CommitChangesAsync();
                await transaction.CommitAsync();

                dtoAppointment.AppointmentId = appointment.AppointmentID;
                return dtoAppointment;
            }
            catch (Exception)
            {
                try
                {
                    if (transaction != null && transaction.GetDbTransaction().Connection != null)
                    {
                        await transaction.RollbackAsync();
                    }
                }
                catch
                {
                    // تجاهل الخطأ لأن التراجع لا يمكن تنفيذه
                }
                return null;
            }
        }

        public async Task<IEnumerable<AppointmentDisplayDto>> GetAllAppointment()
        {
            var TodayAppointments = await _unitOfWork.Appointments.FindAllAsync(

                  "Patient.Person",
                  "Doctor.Person",
                  "Payment"
             );
            if (TodayAppointments == null)
                return null;
          
            var DtoAppointemnts = _mapper.Map<List<AppointmentDisplayDto>>(TodayAppointments);
            if (DtoAppointemnts == null)
                return null;
            return DtoAppointemnts;
        }

        public async Task<IEnumerable<AppointmentDisplayDto>> GetAllAppointmentByDate(DateTime AppointmentDate)
        {
            var AllAppointment = await _unitOfWork.Appointments.SelectListAsync(x=>x.AppointmentDateTime == AppointmentDate.Date,
                 "Patient.Person",
                  "Doctor.Person",
                  "Payment");
            if (AllAppointment == null)
                return null;

            List<AppointmentDisplayDto> DtoAppointemnts = _mapper.Map<List<AppointmentDisplayDto>>(AllAppointment);
            if (DtoAppointemnts == null)
                return null;

            return DtoAppointemnts;

        }

        public async Task<IEnumerable<AppointmentDisplayDto>> GetAllAppointmentByStatus(enAppointmentStatus AppointmentStatsu)
        {
            var AllAppointment = await _unitOfWork.Appointments.SelectListAsync(x => x.AppointmentStatus == AppointmentStatsu,
                            "Patient.Person",
                             "Doctor.Person",
                             "Payment");
            if (AllAppointment == null)
                return null;

            List<AppointmentDisplayDto> DtoAppointemnts = _mapper.Map<List<AppointmentDisplayDto>>(AllAppointment);
            if (DtoAppointemnts == null)
                return null;

            return DtoAppointemnts;
        }

        public async Task<IEnumerable<AppointmentDisplayDto>> GetAllAppointmentByDoctorId(int DoctorId)
        {
            var ListAppointments = await _unitOfWork.Appointments.SelectListAsync(
                x => x.DoctorID == DoctorId,
                "Patient.Person",
                "Doctor.Person",
                "Payment"
            );
            if (ListAppointments == null)
                return null;
            var ListDtoAppointments = _mapper.Map<List<AppointmentDisplayDto>>(ListAppointments);
            return ListDtoAppointments;
        }

        public async Task<IEnumerable<AppointmentDisplayDto>> GetAllTodayAppointment()
        {
            var TodayAppointments = await _unitOfWork.Appointments.SelectListAsync(
                 x => x.AppointmentDateTime == DateTime.Now.Date,
                 "Patient.Person",
                 "Doctor.Person",
                 "Payment"
             );
            if (TodayAppointments == null)
                return null;
           
            var DtoAppointemnts = _mapper.Map<List<AppointmentDisplayDto>>(TodayAppointments);
            if (DtoAppointemnts == null)
                return null;
            return DtoAppointemnts;
        }

        public async Task<IEnumerable<AppointmentDisplayDto>> GetAllTodayAppointmentByDoctorId(int DoctorId)
        {
            var ListAppointments = await _unitOfWork.Appointments.SelectListAsync(
                x => x.DoctorID == DoctorId &&
                        x.AppointmentDateTime.Date == DateTime.Now.Date,
                "Patient.Person",
                "Doctor.Person",
                "Payment"
                );
            if (ListAppointments == null)
                return null;
            var ListDtoAppointments = _mapper.Map<List<AppointmentDisplayDto>>(ListAppointments);
            return ListDtoAppointments;
        }


        public async Task<AppointmentDisplayDto> GetAppointmentById(int AppointmentId)
        {
            var appointment = await _unitOfWork.Appointments.SelectOneAsync(x => x.AppointmentID == AppointmentId,

               "Patient.Person",
               "Doctor.Person",
               "Payment"
          );

            if (appointment == null)
                return null;
           
            var dtoAppointment = _mapper.Map<AppointmentDisplayDto>(appointment);
            if (dtoAppointment == null)
                return null;
            return dtoAppointment;
        }

        public async Task<IEnumerable<DtoTotalAppointmentForEechDoctor>> GetTotalAppointmentForEechDoctor()
        {
            var ListAppointments = await _unitOfWork.Appointments.FindAllAsync(  
                "Patient.Person",
                "Doctor.Person",
                "Payment"
                );
            var ListOfDtoDtoTotalAppointmentForEechDoctor = ListAppointments.GroupBy(Appointment => Appointment.DoctorID)
                .Select(group => new DtoTotalAppointmentForEechDoctor
                {
                    DoctorId = group.Key,
                    Specialization = group.First().Doctor.Specialization,
                    DoctorName = group.First().Doctor.Person.Name,
                    Complate = group.Count(x => x.AppointmentStatus == enAppointmentStatus.Completed),
                    Canceled = group.Count(x => x.AppointmentStatus == enAppointmentStatus.Canceled),
                    New = group.Count(x => x.AppointmentStatus == enAppointmentStatus.New),
                }).ToList();
            if (ListOfDtoDtoTotalAppointmentForEechDoctor == null)
                return null;
            return ListOfDtoDtoTotalAppointmentForEechDoctor;
        }


        public async Task<IEnumerable<DtoTotalAppointmentForEechDoctor>> GetTotalTodayAppointmentForEechDoctor()
        {
            var ListAppointments = await _unitOfWork.Appointments.SelectListAsync( x=>
                         x.AppointmentDateTime.Date == DateTime.Now.Date,
                 "Patient.Person",
                 "Doctor.Person",
                 "Payment"
                 );
            var ListOfDtoDtoTotalAppointmentForEechDoctor = ListAppointments.GroupBy(Appointment =>Appointment.DoctorID)
                .Select( group => new DtoTotalAppointmentForEechDoctor
                 {
                    DoctorId = group.Key,
                    Specialization = group.First().Doctor.Specialization,
                    DoctorName = group.First().Doctor.Person.Name,
                    Complate = group.Count(x=>x.AppointmentStatus == enAppointmentStatus.Completed),
                    Canceled = group.Count(x=>x.AppointmentStatus == enAppointmentStatus.Canceled),
                    New = group.Count(x=>x.AppointmentStatus == enAppointmentStatus.New),
                 }).ToList();
            if (ListOfDtoDtoTotalAppointmentForEechDoctor == null)
                return null;
            return ListOfDtoDtoTotalAppointmentForEechDoctor;
        }


        public async Task<AppointmentDisplayDto> UpdateAppointment(int appointmentId, AppointmentDisplayDto AppointmentDisplayDto)
        {
            using var transaction = await _unitOfWork._dbContext.Database.BeginTransactionAsync(); // تأكد أن Context موجود في الـ UnitOfWork

            try
            {
                var appointment = await _unitOfWork.Appointments.SelectOneAsync(
               x => x.AppointmentID == appointmentId,
               "Patient.Person",
               "Doctor.Person",
               "Payment"
                  );

                if (appointment == null)
                    return null;

                // تحديث البيانات
                appointment.AppointmentDateTime = AppointmentDisplayDto.Date;

                if (appointment.Patient?.Person != null)
                {
                    appointment.Patient.Person.PhoneNumber = AppointmentDisplayDto.PatientPhone;
                    appointment.Patient.Person.Name = AppointmentDisplayDto.PatientName;
                }

                if (appointment.Payment != null)
                {
                    appointment.Payment.AmountPaid = AppointmentDisplayDto.AmountPaid;
                }

                // تحديث الحالة إذا أُرسلت من الـ DTO
                appointment.AppointmentStatus = clsEnum.GetStatusByName(AppointmentDisplayDto.AppointmentStatus);

                await _unitOfWork.Appointments.UpdateOneAsync(appointment);
                await _unitOfWork.CommitChangesAsync();
                await transaction.CommitAsync();
                // رجّع بيانات محدثة بعد التعديل (mapped to DTO)
                var updatedDto = _mapper.Map<AppointmentDisplayDto>(appointment);
                return updatedDto;
            }
            catch (Exception)
            {
                // في حال أي خطأ → تراجع عن كل التغييرات
                await transaction.RollbackAsync();
                return null;
            }

           
        }

        public async Task<AppointmentDisplayDto> UpdateAppointmentStatus(int appointmentId , enAppointmentStatus status)
        {
            using var transaction = await _unitOfWork._dbContext.Database.BeginTransactionAsync(); // تأكد أن Context موجود في الـ UnitOfWork

            try
            {
                var appointment = await _unitOfWork.Appointments.SelectOneAsync(x => x.AppointmentID == appointmentId,
                     "Patient.Person",
                     "Doctor.Person",
                     "Payment"
                   );

                if (appointment == null)
                    return null;
                appointment.AppointmentStatus = status;
                await _unitOfWork.Appointments.UpdateOneAsync(appointment);
                await _unitOfWork.CommitChangesAsync();
                await transaction.CommitAsync();
                return _mapper.Map<AppointmentDisplayDto>(appointment);
            }
            catch (Exception)
            {
                // في حال أي خطأ → تراجع عن كل التغييرات
                await transaction.RollbackAsync();
                return null;
            }

          
        }

        public async Task<DtoStatsdaily> GetDailyStatistices()
        {
            var today = DateTime.Now.Date;

            var listAppointment = await _unitOfWork.Appointments
                .SelectListAsync(x => x.AppointmentDateTime.Date == today);

            if (listAppointment == null || !listAppointment.Any())
                return new DtoStatsdaily
                {
                    TotalAppointment = 0,
                    ComplatedAppointment = 0,
                    CanceledAppointmnet = 0
                };

            var stats = new DtoStatsdaily
            {
                TotalAppointment = listAppointment.Count(),
                ComplatedAppointment = listAppointment.Count(a => a.AppointmentStatus == enAppointmentStatus.Completed),
                CanceledAppointmnet = listAppointment.Count(a => a.AppointmentStatus == enAppointmentStatus.Canceled)
            };

            return stats;
        }

        public async Task<DtoAppointment> AddNewAppointmentForExistPerson(DtoAppointment dtoAppointment , int PersonID)
        {
            using var transaction = await _unitOfWork._dbContext.Database.BeginTransactionAsync();

            try
            {
               

                var payment = new Payment
                {
                    PaymentDate = DateTime.Now,
                    PaymentMethod = dtoAppointment.PaymentMethod,
                    AmountPaid = dtoAppointment.AmountPaid,
                    AdditionalNotes = dtoAppointment.AdditionalNotes,
                };
                payment = await _unitOfWork.Payments.AddOneAsync(payment);
                if (payment == null)
                    return null;
                var patient = await _unitOfWork.Patients.SelectOneAsync(x => x.PersonID == PersonID);
                var appointment = new Appointment
                {
                    PatientID = patient.PatientID,
                    DoctorID = dtoAppointment.DoctorId,
                    AppointmentDateTime = dtoAppointment.Date,
                    AppointmentStatus = enAppointmentStatus.New,
                    Payment = payment,
                };
                appointment = await _unitOfWork.Appointments.AddOneAsync(appointment);
                if (appointment == null)
                    return null;

                await _unitOfWork.CommitChangesAsync();
                await transaction.CommitAsync();

                dtoAppointment.AppointmentId = appointment.AppointmentID;
                return dtoAppointment;
            }
            catch (Exception)
            {
                try
                {
                    if (transaction != null && transaction.GetDbTransaction().Connection != null)
                    {
                        await transaction.RollbackAsync();
                    }
                }
                catch
                {
                    // تجاهل الخطأ لأن التراجع لا يمكن تنفيذه
                }
                return null;
            }
        }
    }
}






//using AutoMapper;
//using SimpleClinic.Dto;
//using SimpleClinic.Model;
//using SimpleClinic.Model.Enum;
//using SimpleClinic.Services.IServices;
//using System.Reflection.Metadata.Ecma335;
//using static SimpleClinic.Model.Enum.clsEnum;

//namespace SimpleClinic.Services
//{
//    public class AppointmentService : IAppointmentService
//    {
//        private readonly IUnitOfWork _unitOfWork;
//        private readonly IMapper _mapper;
//        public AppointmentService(IUnitOfWork unitOfWork, IMapper mapper)
//        {
//            _unitOfWork = unitOfWork;
//            _mapper = mapper;
//        }

//        public async Task<DtoAppointment> AddNewAppointment(DtoAppointment dtoAppointment)
//        {

//            var person = _mapper.Map<Person>(dtoAppointment);
//            person = await _unitOfWork.Persons.AddOneAsync(person);
//            if (person == null)
//                return null;
//            var patient = new Patient { PersonID = person.PersonID };
//            patient = await _unitOfWork.Patients.AddOneAsync(patient);
//            if (patient == null)
//                return null;

//            Payment payment = new Payment
//            {
//                PaymentDate = DateTime.Now,
//                PaymentMethod = dtoAppointment.PaymentMethod,
//                AmountPaid = dtoAppointment.AmountPaid,
//                AdditionalNotes = dtoAppointment.AdditionalNotes,
//            };
//            payment = await _unitOfWork.Payments.AddOneAsync(payment);
//            if (payment == null)
//                return null;
//            Appointment appointment = new Appointment
//            {
//                PatientID = patient.PatientID,
//                DoctorID = dtoAppointment.DoctorId,
//                AppointmentDateTime = dtoAppointment.Date,
//                AppointmentStatus = enAppointmentStatus.New,
//                PaymentID = payment.PaymentID,
//            };
//            appointment = await _unitOfWork.Appointments.AddOneAsync(appointment);
//            if (appointment == null)
//                return null;
//            dtoAppointment.AppointmentId = appointment.AppointmentID;
//            return dtoAppointment;
//        }

//        public async Task<IEnumerable<AppointmentDisplayDto>> GetAllAppointment()
//        {
//            var TodayAppointments = await _unitOfWork.Appointments.FindAllAsync(

//                  "Patient.Person",
//                  "Doctor.Person",
//                  "Payment"
//             );
//            if (TodayAppointments == null)
//                return null;
//            //var DtoAppointemnts = TodayAppointments.Select(
//            //     appointment => new DtoAppointment
//            //     {
//            //         AppointmentId = appointment.AppointmentID,
//            //         DoctorId = appointment.DoctorID,
//            //         Date = appointment.AppointmentDateTime,
//            //         PatientName = appointment.Patient.Person.Name,
//            //         PatientPhoneNumber = appointment.Patient.Person.PhoneNumber,
//            //         AppointmentStatus = appointment.AppointmentStatus,
//            //         DoctorName = appointment.Doctor.Person.Name,
//            //         AmountPaid = appointment.Payment.AmountPaid

//            //     });

//            var DtoAppointemnts = _mapper.Map<List<AppointmentDisplayDto>>(TodayAppointments);
//            if (DtoAppointemnts == null)
//                return null;
//            return DtoAppointemnts;
//        }

//        public async Task<IEnumerable<AppointmentDisplayDto>> GetAllAppointmentByDoctorId(int DoctorId)
//        {
//            var ListAppointments = await _unitOfWork.Appointments.SelectListAsync(
//                x => x.DoctorID == DoctorId,
//                "Patient.Person",
//                "Doctor.Person",
//                "Payment"
//            );
//            if (ListAppointments == null)
//                return null;
//            var ListDtoAppointments = _mapper.Map<List<AppointmentDisplayDto>>(ListAppointments);
//            return ListDtoAppointments;
//        }

//        public async Task<IEnumerable<AppointmentDisplayDto>> GetAllTodayAppointment()
//        {
//            var TodayAppointments = await _unitOfWork.Appointments.SelectListAsync(
//                 x => x.AppointmentDateTime == DateTime.Now.Date,
//                 "Patient.Person",
//                 "Doctor.Person",
//                 "Payment"
//             );
//            if (TodayAppointments == null)
//                return null;
//            //var DtoAppointemnts = TodayAppointments.Select(
//            //     appointment => new DtoAppointment
//            //     {
//            //         AppointmentId = appointment.AppointmentID,
//            //         DoctorId = appointment.DoctorID,
//            //         Date = appointment.AppointmentDateTime,
//            //         PatientName = appointment.Patient.Person.Name,
//            //         PatientPhoneNumber = appointment.Patient.Person.PhoneNumber,
//            //         AppointmentStatus = appointment.AppointmentStatus,
//            //         DoctorName = appointment.Doctor.Person.Name,
//            //         AmountPaid = appointment.Payment.AmountPaid

//            //      });
//            var DtoAppointemnts = _mapper.Map<List<AppointmentDisplayDto>>(TodayAppointments);
//            if (DtoAppointemnts == null)
//                return null;
//            return DtoAppointemnts;
//        }

//        public async Task<IEnumerable<AppointmentDisplayDto>> GetAllTodayAppointmentByDoctorId(int DoctorId)
//        {
//            var ListAppointments = await _unitOfWork.Appointments.SelectListAsync(
//                x => x.DoctorID == DoctorId &&
//                        x.AppointmentDateTime.Date == DateTime.Now.Date,
//                "Patient.Person",
//                "Doctor.Person",
//                "Payment"
//                );
//            if (ListAppointments == null)
//                return null;
//            var ListDtoAppointments = _mapper.Map<List<AppointmentDisplayDto>>(ListAppointments);
//            return ListDtoAppointments;
//        }


//        public async Task<AppointmentDisplayDto> GetAppointmentById(int AppointmentId)
//        {
//            var appointment = await _unitOfWork.Appointments.SelectOneAsync(x => x.AppointmentID == AppointmentId,

//               "Patient.Person",
//               "Doctor.Person",
//               "Payment"
//          );

//            if (appointment == null)
//                return null;
//            //DtoAppointment DtoAppointment = new DtoAppointment
//            //{
//            //    AppointmentId = appointment.AppointmentID,
//            //    DoctorId = appointment.DoctorID,
//            //    Date = appointment.AppointmentDateTime,
//            //    PatientName = appointment.Patient.Person.Name,
//            //    PatientPhoneNumber = appointment.Patient.Person.PhoneNumber,
//            //    AppointmentStatus = appointment.AppointmentStatus,
//            //    DoctorName = appointment.Doctor.Person.Name,
//            //    AmountPaid = appointment.Payment.AmountPaid

//            //};
//            var dtoAppointment = _mapper.Map<AppointmentDisplayDto>(appointment);
//            if (dtoAppointment == null)
//                return null;
//            return dtoAppointment;
//        }

//        public async Task<IEnumerable<DtoTotalAppointmentForEechDoctor>> GetTotalAppointmentForEechDoctor()
//        {
//            var listDoctors = await _unitOfWork.Doctors.FindAllAsync("Appointments", "Person");
//            var ListOfDtoDtoTotalAppointmentForEechDoctor = _mapper.Map<List<DtoTotalAppointmentForEechDoctor>>(listDoctors);
//            if (ListOfDtoDtoTotalAppointmentForEechDoctor != null)
//                return ListOfDtoDtoTotalAppointmentForEechDoctor;
//            return null;
//        }


//        public async Task<IEnumerable<DtoTotalAppointmentForEechDoctor>> GetTotalTodayAppointmentForEechDoctor()
//        {
//            var ListAppointments = await _unitOfWork.Appointments.SelectListAsync( x=>
//                         x.AppointmentDateTime.Date == DateTime.Now.Date,
//                 "Patient.Person",
//                 "Doctor.Person",
//                 "Payment"
//                 );
//            var ListOfDtoDtoTotalAppointmentForEechDoctor = ListAppointments.GroupBy(Appointment =>Appointment.DoctorID)
//                .Select( group => new DtoTotalAppointmentForEechDoctor
//                 {
//                    DoctorId = group.Key,
//                    Specialization = group.First().Doctor.Specialization,
//                    DoctorName = group.First().Doctor.Person.Name,
//                    Complate = group.Count(x=>x.AppointmentStatus == enAppointmentStatus.Completed),
//                    Canceled = group.Count(x=>x.AppointmentStatus == enAppointmentStatus.Canceled),
//                    New = group.Count(x=>x.AppointmentStatus == enAppointmentStatus.New),
//                 }).ToList();
//            if (ListOfDtoDtoTotalAppointmentForEechDoctor == null)
//                return null;
//            return ListOfDtoDtoTotalAppointmentForEechDoctor;
//        }


//        public async Task<AppointmentDisplayDto> UpdateAppointment(int appointmentId, AppointmentDisplayDto AppointmentDisplayDto)
//        {
//            var appointment = await _unitOfWork.Appointments.SelectOneAsync(
//                x => x.AppointmentID == appointmentId,
//                "Patient.Person",
//                "Doctor.Person",
//                "Payment"
//            );

//            if (appointment == null)
//                return null;

//            // تحديث البيانات
//            appointment.AppointmentDateTime = AppointmentDisplayDto.Date;

//            if (appointment.Patient?.Person != null)
//            {
//                appointment.Patient.Person.PhoneNumber = AppointmentDisplayDto.PatientPhone;
//                appointment.Patient.Person.Name = AppointmentDisplayDto.PatientName;
//            }

//            if (appointment.Payment != null)
//            {
//                appointment.Payment.AmountPaid = AppointmentDisplayDto.AmountPaid;
//            }

//            // تحديث الحالة إذا أُرسلت من الـ DTO
//            appointment.AppointmentStatus =clsEnum.GetStatusByName(AppointmentDisplayDto.AppointmentStatus);

//            await _unitOfWork.Appointments.UpdateOneAsync(appointment);

//            // رجّع بيانات محدثة بعد التعديل (mapped to DTO)
//            var updatedDto = _mapper.Map<AppointmentDisplayDto>(appointment);
//            return updatedDto;
//        }

//        public async Task<AppointmentDisplayDto> UpdateAppointmentStatus(int appointmentId , enAppointmentStatus status)
//        {
//            var appointment = await _unitOfWork.Appointments.SelectOneAsync(x => x.AppointmentID == appointmentId,

//              "Patient.Person",
//              "Doctor.Person",
//              "Payment"
//            );
//            if (appointment == null)
//                return null;
//            appointment.AppointmentStatus = status;
//            await _unitOfWork.Appointments.UpdateOneAsync(appointment);
//            return _mapper.Map<AppointmentDisplayDto>(appointment);
//        }

//    }
//}
