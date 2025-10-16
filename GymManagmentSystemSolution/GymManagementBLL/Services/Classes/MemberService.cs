using GymManagementBLL.Services.Interfaces;
using GymManagementBLL.ViewModels.MemberViewModels;
using GymManagementDAL.Entities;
using GymManagementDAL.Repositories.Interfaces;
using Microsoft.IdentityModel.Tokens;

namespace GymManagementBLL.Services.Classes
{
    internal class MemberService : IMemberService
    {
        private readonly IUnitOfWork _unitOfWork;

        public MemberService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public bool CreateMember(CreateMemberViewModel createdMember) // Check the Buisness rules
        {
            try
            {
                // Check if the email already exist            
                // Check if the phone already exist
                // if one of them already exist return false
                if (IsEmailExist(createdMember.Email) || IsPhoneExist(createdMember.Phone)) return false;

                // else add and return true if added
                var member = new Member
                {
                    Email = createdMember.Email,
                    Phone = createdMember.Phone,
                    Name = createdMember.Name,
                    Gender = createdMember.Gender,
                    DateOfBirth = createdMember.DateOfBirth,
                    Address = new Address()
                    {
                        BuildingNumber = createdMember.BuildingNumber,
                        City = createdMember.City,
                        Street = createdMember.Street,
                    },
                    HealthRecord = new HealthRecord()
                    {
                        BloodType = createdMember.HealthRecordViewModel.BloodType,
                        Height = createdMember.HealthRecordViewModel.Height,
                        Weight = createdMember.HealthRecordViewModel.Weight,
                        Note = createdMember.HealthRecordViewModel.Note,
                    }
                };

                _unitOfWork.GetRepository<Member>().Add(member);
                return _unitOfWork.SaveChanges() > 0;
            }
            catch (Exception) /////////////////////////////////
            {
                return false;
            }
        }

        public bool DeleteMember(int memberId)
        {
            var memberRepository = _unitOfWork.GetRepository<Member>();
            var member = memberRepository.GetById(memberId);
            if(member is  null) return false;   

            var hasActiveSessions = _unitOfWork.GetRepository<MemberSession>().GetAll(MS => MS.MemberId == memberId && MS.Session.EndDate > DateTime.Now).Any();
            if(hasActiveSessions) return false;

            var memberShipRepository = _unitOfWork.GetRepository<MemberShip>();
            var MemberShips = memberShipRepository.GetAll(MS => MS.MemberId == memberId);
            try
            {
                foreach (var membership in MemberShips)
                {
                    memberShipRepository.Delete(membership);
                }
                memberRepository.Delete(member);
                return _unitOfWork.SaveChanges() > 0;
            }
            catch
            {
                return false;
            }
        }

        public IEnumerable<MemberViewModel> GetAllMembers()
        {
            var Members = _unitOfWork.GetRepository<Member>().GetAll();
            if (Members.IsNullOrEmpty()) return [];

            return Members.Select(M => new MemberViewModel
            {
                Id = M.Id,
                Name = M.Name,
                Email = M.Email,
                Phone = M.Phone,
                Photo = M.Photo,
                Gender = M.Gender.ToString()
            });
        }

        public HealthRecordViewModel? GetHealthRecordViewModel(int memberId)
        {
            var healthRecord = _unitOfWork.GetRepository<HealthRecord>().GetById(memberId);
            if(healthRecord is  null) return null;

            return new HealthRecordViewModel
            {
                BloodType = healthRecord.BloodType,
                Height = healthRecord.Height,
                Weight = healthRecord.Weight,
                Note = healthRecord.Note,
            };
        }

        public MemberViewModel? GetMemberDetails(int memberId)
        {
            var member = _unitOfWork.GetRepository<Member>().GetById(memberId);
            if (member is null) return null;

            var viewModel = new MemberViewModel
            {
                Name = member.Name,
                Email = member.Email,
                Phone = member.Phone,
                Photo = member.Photo,
                Gender = member.Gender.ToString(),
                DateOFBirth = member.DateOfBirth.ToShortDateString(),
                Address = $"{member.Address.BuildingNumber} - {member.Address.Street} - {member.Address.City}"
            };

            // Get Member's Active MemberShip
            var activeMemberShip = _unitOfWork.GetRepository<MemberShip>().GetAll(MS => MS.MemberId == memberId && MS.Status == "Active")
                                                        .FirstOrDefault();

            if(activeMemberShip is not null)
            {
                viewModel.MemberShipStardDate = activeMemberShip.CreatedAt.ToShortDateString();
                viewModel.MemberShipEndDate = activeMemberShip.EndDate.ToShortDateString();
                var Plan = _unitOfWork.GetRepository<Plan>().GetById(activeMemberShip.PlanId);
                viewModel.PlanName = Plan?.Name;
            }

            return viewModel;
        }

        public MemberToUpdateViewModel? GetMemberToUpdate(int memberId)
        {
            var member = _unitOfWork.GetRepository<Member>().GetById(memberId);
            if (member is null) return null;

            return new MemberToUpdateViewModel
            {
                Name = member.Name,
                Email = member.Email,
                Phone = member.Phone,
                BuildingNumber = member.Address.BuildingNumber,
                City = member.Address.City,
                Street = member.Address.Street,
                Photo = member.Photo
            };
        }

        public bool UpdateMemberDetails(int memberId, MemberToUpdateViewModel updatedMember)
        {
            try
            {
                // Check if the email already exist            
                // Check if the phone already exist
                // if one of them already exist return false
                if (IsEmailExist(updatedMember.Email) || IsPhoneExist(updatedMember.Phone)) return false;

                var member = _unitOfWork.GetRepository<Member>().GetById(memberId);
                if (member is null) return false;

                member.Email = updatedMember.Email;
                member.Phone = updatedMember.Phone;
                member.Address.BuildingNumber = updatedMember.BuildingNumber;
                member.Address.Street = updatedMember.Street;
                member.Address.City = updatedMember.City;
                member.UpdatedAt = DateTime.Now;

                _unitOfWork.GetRepository<Member>().Update(member);
                return _unitOfWork.SaveChanges() > 0;
            }
            catch (Exception)
            {
                return false;
            }
        }

        #region Helper Methods
        private bool IsEmailExist(string email) => _unitOfWork.GetRepository<Member>().GetAll(M => M.Email == email).Any();
        private bool IsPhoneExist(string phone) => _unitOfWork.GetRepository<Member>().GetAll(M => M.Phone == phone).Any();

        #endregion
    }


}
