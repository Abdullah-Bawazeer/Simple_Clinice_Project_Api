using AutoMapper;
using SimpleClinic.Dto;
using SimpleClinic.Model;
using SimpleClinic.Services.IServices;

namespace SimpleClinic.Services
{
    public class PrescriptionService : IPrescriptionService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public PrescriptionService(IUnitOfWork unitOfWork , IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<DtoPresciption> AddNew(DtoPresciption Dtopresciption)
        {
            try
            {
                var Presciption = _mapper.Map<Prescription>(Dtopresciption);
                var result = await _unitOfWork.Prescriptions.AddOneAsync(Presciption);
                if (result != null)
                {
                    await _unitOfWork.CommitChangesAsync();
                    return _mapper.Map<DtoPresciption>(result);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
                return null;
            }
            return null;
        }

        public async Task<IEnumerable<DtoPresciption>> GetPrescriptions()
        {
            try
            {
                var AllPresciption =await _unitOfWork.Prescriptions.FindAllAsync();
                if (AllPresciption != null)
                {
                   List<DtoPresciption> dtoPresciption =_mapper.Map<List<DtoPresciption>>(AllPresciption);
                    return dtoPresciption;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
                return null ;
            }
            return null;
        }

        public async Task<DtoPresciption> Update(int PresciptionId, DtoPresciption Newprescription)
        {
            try
            {
                var presciption = await _unitOfWork.Prescriptions.FindByIDAsync(PresciptionId);
                if (presciption != null)
                {
                    presciption.MedicalRecordID = Newprescription.MedicalRecordID;
                    presciption.MedicationName = Newprescription.MedicationName;
                    presciption.Dosage = Newprescription.Dosage;
                    presciption.Frequency = Newprescription.Frequency;
                    presciption.StartDate = Newprescription.StartDate;
                    presciption.EndDate = Newprescription.EndDate;
                    presciption.SpecialInstructions = Newprescription.SpecialInstructions;
                    await _unitOfWork.Prescriptions.UpdateOneAsync(presciption);
                    await _unitOfWork.CommitChangesAsync();
                    return _mapper.Map<DtoPresciption>(presciption);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return null;
            }
            return null ;
        }

        public async Task<bool> Delete(int PresciptionId)
        {
            try
            {
                var presciption = await _unitOfWork.Prescriptions.FindByIDAsync(PresciptionId);
                if (presciption != null)
                {
                    await _unitOfWork.Prescriptions.DeleteOneAsync(presciption);
                    await _unitOfWork.CommitChangesAsync();
                    return true ;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return false;
            }
            return false;
        }

        public async Task<DtoPresciption> GetPrescriptionsById(int PresciptionId)
        {
            try
            {
                var Presciption = await _unitOfWork.Prescriptions.SelectOneAsync(x=>x.PrescriptionID == PresciptionId, "MedicalRecord");
                if (Presciption != null)
                {
                    return _mapper.Map<DtoPresciption>(Presciption);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
                return null;
            }
            return null;
        }

        public async Task<DtoPresciption> GetPrescriptionsByMedcialRecordId(int MedicalRecordId)
        {
            try
            {
                var Presciption = await _unitOfWork.Prescriptions.SelectOneAsync(x => x.MedicalRecordID == MedicalRecordId, "MedicalRecord");
                if (Presciption != null)
                {
                    return _mapper.Map<DtoPresciption>(Presciption);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
                return null;
            }
            return null;
        }
    }
}
