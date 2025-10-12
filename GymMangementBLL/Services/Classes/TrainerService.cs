using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GymMangementBLL.Services.Interfaces;
using GymMangementBLL.Services.ViewModels.TrainerViewModels;
using GymMangementDAL.Entites;
using GymMangementDAL.Repositories.Classes;

namespace GymMangementBLL.Services.Classes
{
    public class TrainerService : ITrainerService
    {
        private readonly UnitOfWork _unitOfWork;

        public TrainerService(UnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public bool CreateTrainer(CreateTrainerViewModel model)
        {
            try
            {
                if (IsEmailExists(model.Email))
                    return false;
                if (IsPhoneExists(model.Phone))
                    return false;
                var trainer = new Trainer
                {
                    
                    Email = model.Email,
                    Phone = model.Phone,
                    Name = model.Name,
                    Gender = model.Gender,
                    DateOfBirth = model.DateOfBirth,
                    Specialties = model.specialties,
                    Address = new Address
                    {
                        BuildingNumber = model.BuildingNumber,
                        Street = model.Street,
                        City = model.City
                    },
                    CreatedAt=DateTime.Now,
                    
                };
                _unitOfWork.GetRepository<Trainer>().Add(trainer);
                _unitOfWork.saveChanges();
                return true;
                
            }
            catch { return false; }
        }

        public IEnumerable<TrainerViewModel> GetAllTrainers()
        {
            var Trainers =_unitOfWork.GetRepository<Trainer>().GetAll()??[];
            if (Trainers is null || !Trainers.Any())
                return [];

            var TrainerViewModel = Trainers.Select(x => new TrainerViewModel
            {
                ID = x.Id,
                Name = x.Name,
                Phone = x.Phone,
                Specialties = x.Specialties.ToString()


            });

            return TrainerViewModel;
        }

        public TrainerDeatailsViewModel? GetTrainerDetails(int trainerId)
        {
            var trainer=_unitOfWork.GetRepository<Trainer>().GetByID(trainerId);
            if (trainer == null)
                return null;
            var TrainerViewModel = new TrainerDeatailsViewModel
            {
                Id = trainer.Id,
                Name = trainer.Name,
                Phone = trainer.Phone,
                Specialties = trainer.Specialties.ToString(),
                DateOfBirth = trainer.DateOfBirth.ToShortDateString(),
                Email = trainer.Email,
                Gender = trainer.Gender.ToString(),
                Address = FormatAdress(trainer.Address)
            };
            return TrainerViewModel;
        }

        public bool RemoveTrainer(int trainerId)
        {
            var trainer = _unitOfWork.GetRepository<Trainer>().GetByID(trainerId);
            if (trainer == null)
                return false;
            
            var FutureSession = _unitOfWork.GetRepository<Session>().GetAll(x=>x.TrainerId==trainerId && x.StartDate > DateTime.UtcNow).FirstOrDefault();
            if (FutureSession != null)
                return false;

            
            _unitOfWork.GetRepository<Trainer>().Delete(trainer);
            return _unitOfWork.saveChanges() > 0;
             
        }

        public bool UpdateTrainerData(int trainerId, TrainerToUpdateViewModel model)
        {
            var trainer = _unitOfWork.GetRepository<Trainer>().GetByID(trainerId);
            if (trainer == null)
                return false;
            if (IsEmailExists(model.Email))
                return false;
            if (IsPhoneExists(model.Phone))
                return false;

            trainer.Email = model.Email;
            trainer.Phone = model.Phone;
            trainer.Address.City=model.City;
            trainer.Address.Street=model.Street;
            trainer.Address.BuildingNumber=model.BuildingNumber;
            trainer.UpdatedAt=DateTime.Now;
            trainer.Specialties = model.specialties;
            
            _unitOfWork.GetRepository<Trainer>().Update(trainer);
            _unitOfWork.saveChanges();
            return true;

        }
        #region HelperMethod
        private string FormatAdress(Address adress)
        {
            if (adress == null) return string.Empty;
            return $"{adress.BuildingNumber}, {adress.Street} , {adress.City}";

        }
        private bool IsEmailExists(string email)
        {

            var exisitMember = _unitOfWork.GetRepository<Member>().GetAll(x => x.Email == email);
            return exisitMember is not null && exisitMember.Any();
        }

        private bool IsPhoneExists(string phone)
        {
            var exisitMember = _unitOfWork.GetRepository<Member>().GetAll(x => x.Phone == phone);
            return exisitMember is not null && exisitMember.Any();
        }
        #endregion
    }
}
