using AutoMapper;
using GymManagementBLL.Services.AttachmentService;
using GymManagementBLL.Services.Interfaces;
using GymManagementBLL.ViewModels.MemberViewModels;
using GymManagementDAL.Entities;
using GymManagementDAL.Repositories.Interfaces;
using Microsoft.IdentityModel.Tokens;

namespace GymManagementBLL.Services.Classes
{
    public class MemberService : IMemberService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IAttachmentService _attachmentService;

        public MemberService(IUnitOfWork unitOfWork, IMapper mapper, IAttachmentService attachmentService)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _attachmentService = attachmentService;
        }

        public bool CreateMember(CreateMemberViewModel createdMember) // Check the Buisness rules
        {
            try
            {
                // Check if the email already exist            
                // Check if the phone already exist
                // if one of them already exist return false
                if (IsEmailExist(createdMember.Email, 0) || IsPhoneExist(createdMember.Phone, 0)) return false;

                var PhotoName = _attachmentService.Upload("members", createdMember.PhotoFile);
                if (string.IsNullOrEmpty(PhotoName)) return false;

                // else add and return true if added
                var member = _mapper.Map<Member>(createdMember);
                member.Photo = PhotoName;

                _unitOfWork.GetRepository<Member>().Add(member);
                var isCreated = _unitOfWork.SaveChanges() > 0;
                if (!isCreated)
                    _attachmentService.Delete(PhotoName, "members");
                
                return isCreated;
            }
            catch  /////////////////////////////////
            {
                return false;
            }
        }

        public bool DeleteMember(int memberId)
        {
            var memberRepository = _unitOfWork.GetRepository<Member>();
            var member = memberRepository.GetById(memberId);
            if (member is null) return false;

            var SessionsIds = _unitOfWork.GetRepository<MemberSession>().GetAll(MS => MS.MemberId == memberId).Select(MS => MS.SessionId);
            var hasActiveSessions = _unitOfWork.SessionRepository.GetAll(
                S => SessionsIds.Contains(S.Id) && S.StartDate > DateTime.Now
                ).Any();
            if (hasActiveSessions) return false;

            var memberShipRepository = _unitOfWork.GetRepository<MemberShip>();
            var MemberShips = memberShipRepository.GetAll(MS => MS.MemberId == memberId);
            try
            {
                foreach (var membership in MemberShips)
                {
                    memberShipRepository.Delete(membership);
                }
                memberRepository.Delete(member);
                var isDeleted = _unitOfWork.SaveChanges() > 0;
                if (isDeleted)
                    _attachmentService.Delete(member.Photo, "members");

                return isDeleted;
            }
            catch
            {
                return false;
            }
        }

        public IEnumerable<MemberViewModel> GetAllMembers()
        {
            var Members = _unitOfWork.GetRepository<Member>().GetAll();
            if (!Members.Any()) return [];

            var MembersViewModels = _mapper.Map<IEnumerable<MemberViewModel>>(Members);
            return MembersViewModels;
        }

        public HealthRecordViewModel? GetHealthRecordViewModel(int memberId)
        {
            var healthRecord = _unitOfWork.GetRepository<HealthRecord>().GetById(memberId);
            if (healthRecord is null) return null;

            return _mapper.Map<HealthRecordViewModel>(healthRecord);
        }

        public MemberViewModel? GetMemberDetails(int memberId)
        {
            var member = _unitOfWork.GetRepository<Member>().GetById(memberId);
            if (member is null) return null;

            var viewModel = _mapper.Map<MemberViewModel>(member);

            // Get Member's Active MemberShip
            var activeMemberShip = _unitOfWork.GetRepository<MemberShip>().GetAll(MS => MS.MemberId == memberId && MS.Status == "Active")
                                                        .FirstOrDefault();

            if (activeMemberShip is not null)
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

            return _mapper.Map<MemberToUpdateViewModel>(member);
        }

        public bool UpdateMemberDetails(int memberId, MemberToUpdateViewModel updatedMember)
        {
            try
            {
                // Check if the email already exist            
                // Check if the phone already exist
                // if one of them already exist return false
                if (IsEmailExist(updatedMember.Email, memberId) || IsPhoneExist(updatedMember.Phone, memberId)) return false;

                var member = _unitOfWork.GetRepository<Member>().GetById(memberId);
                if (member is null) return false;

                _mapper.Map(updatedMember, member);

                _unitOfWork.GetRepository<Member>().Update(member);
                return _unitOfWork.SaveChanges() > 0;
            }
            catch (Exception)
            {
                return false;
            }
        }

        #region Helper Methods
        private bool IsEmailExist(string email, int id) => _unitOfWork.GetRepository<Member>().GetAll(M => M.Email == email && M.Id != id).Any();
        private bool IsPhoneExist(string phone, int id) => _unitOfWork.GetRepository<Member>().GetAll(M => M.Phone == phone && M.Id != id).Any();

        #endregion
    }


}
