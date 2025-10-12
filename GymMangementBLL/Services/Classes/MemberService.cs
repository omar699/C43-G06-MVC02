using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GymMangementBLL.Services.Interfaces;
using GymMangementBLL.Services.ViewModels.MemberViewModels;
using GymMangementDAL.Entites;
using GymMangementDAL.Repositories.Interfaces;

namespace GymMangementBLL.Services.Classes
{
    public class MemberService : IMemberService
    {
        private readonly IUnitOfWork _unitOfWork;

        public MemberService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public bool CreateMember(CreateMemberViewModel model)
        {
            try
            {
                if (IsEmailExists(model.Email))
                    return false;
                if (IsPhoneExists(model.Phone))
                    return false;

                var member = new Member
                {
                    Name = model.Name,
                    Phone = model.Phone,
                    Email = model.Email,
                    DateOfBirth = model.DateOfBirth,
                    Gender = model.Gender,
                    CreatedAt= DateTime.Now,
                    Address = new Address
                    {
                        BuildingNumber = model.BuildingNumber,
                        Street = model.Street,
                        City = model.City,
                    },
                    HealthRecord =new HealthRecord
                    {
                        Height=model.HealthRecordViewModel.Height,
                        Width=model.HealthRecordViewModel.Weight,
                        BloodType=model.HealthRecordViewModel.BloodType,
                        Note=model.HealthRecordViewModel.Note,

                    }


                };
                _unitOfWork.GetRepository<Member>().Add(member);
                _unitOfWork.saveChanges();
                return true;

            }
            catch (Exception ex) { return false; }
        }

        public bool RemoveMember(int memberId)
        {
            var member= _unitOfWork.GetRepository<Member>().GetByID(memberId);
            if (member == null) return false;
            var activeBooking= _unitOfWork.GetRepository<Booking>().GetAll(x=>x.MemberId==memberId&&x.Session.StartDate>DateTime.UtcNow);

            if (activeBooking.Any() ) return false;
            var ActiveMemberShip = _unitOfWork.GetRepository<MemberShip>().GetAll(x => x.MemberId == memberId ).ToList();
            try
            {
                if (ActiveMemberShip.Any())
                {
                    foreach (var ship in ActiveMemberShip)
                    {
                        _unitOfWork.GetRepository<MemberShip>().Delete(ship);
                        _unitOfWork.saveChanges();
                    }
                    
                }
                _unitOfWork.GetRepository<Member>().Delete(member);
                _unitOfWork.saveChanges();
                return true;
            }
            catch (Exception) { throw; }
            
        }

        public IEnumerable<MemberViewModel> GetAllMembers()
        {
            var members = _unitOfWork.GetRepository<Member>().GetAll() ?? [];
            if (members is null || !members.Any())
                return [];
            var memberViewModels = members.Select(x => new MemberViewModel
            {
                Id = x.Id,
                Name = x.Name,
                Photo = x.Photo,
                Email = x.Email,
                Phone = x.Phone,
                DateOfBirth = x.DateOfBirth.ToShortDateString(),
                Gender = x.Gender.ToString()
                //Address = FormatAdress(x.Address),
                //PlanName = x.MembersPlan?.FirstOrDefault()?.Plan?.Name,
                //MembershipStartDate = x.MembersPlan?.FirstOrDefault()?.CreatedAt.ToShortDateString(),
                //MembershipEndDate = x.MembersPlan?.FirstOrDefault()?.EndDate.ToShortDateString()
            });

            return memberViewModels;
        }

        public HealthRecordViewModel GetMemberHealthRecord(int memberId)
        {
            var member= _unitOfWork.GetRepository<HealthRecord>().GetByID(memberId);
            if (member == null)
                return null;
            return  new HealthRecordViewModel
            {
                Height = member.Height,
                Weight = member.Width,
                BloodType = member.BloodType,
                Note = member.Note

            };
        }

        public MemberToUpdateViewModel? GetMemberToUpdate(int memberId)
        {
            var member= _unitOfWork.GetRepository<Member>().GetByID(memberId);
            if (member == null) return null;

            var memberTOUpdateViewModel = new MemberToUpdateViewModel
            {
                Photo = member.Photo,
                Email = member.Email,
                Phone = member.Phone,
                BuildingNumber = member.Address.BuildingNumber,
                Street = member.Address.Street,
                City = member.Address.City,
            };
            return memberTOUpdateViewModel;
        }

        public MemberViewModel? GetMemberViewDetails(int memberId)
        {
            var member= _unitOfWork.GetRepository<Member>().GetByID(memberId);
            if (member == null)
                return null;
            var memberViewModel = new MemberViewModel
            {
                Id = member.Id,
                Name = member.Name,
                Photo = member.Photo,
                Email = member.Email,
                Phone = member.Phone,
                DateOfBirth = member.DateOfBirth.ToShortDateString(),
                Gender = member.Gender.ToString(),
                Address = FormatAdress(member.Address)
            };
            var activeMembership = _unitOfWork.GetRepository<MemberShip>().GetAll(x => x.MemberId == memberId && x.Status == "Active")
                .FirstOrDefault();
            if (activeMembership is not null)
            {
                var activeplan= _unitOfWork.GetRepository<Plan>().GetByID(activeMembership.PlanId);
                memberViewModel.PlanName = activeplan?.Name;
                memberViewModel.MembershipStartDate = activeMembership.CreatedAt.ToShortDateString();
                memberViewModel.MembershipEndDate = activeMembership.EndDate.ToShortDateString();

            }
            return memberViewModel; 

        }

        public bool UpdateMemberDetails(int memberId, MemberToUpdateViewModel model)
        {
            var member = _unitOfWork.GetRepository<Member>().GetByID(memberId);
            if (member == null) return false;

            if (IsEmailExists(model.Email))
                return false;
            if (IsPhoneExists(model.Phone))
                return false;

            member.Email = model.Email;
            member.Phone = model.Phone;
            member.Address.BuildingNumber=model.BuildingNumber;
            member.Address.City=model.City;
            member.Address.Street=model.Street;
            member.UpdatedAt=DateTime.Now;
            _unitOfWork.GetRepository<Member>().Update(member);
            _unitOfWork.saveChanges();
            return true;

        }
        #region HelperMethods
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
