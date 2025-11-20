using AutoMapper;
using GymManagementBLL.Services.Interfaces;
using GymManagementBLL.ViewModels.PlanViewModels;
using GymManagementDAL.Entities;
using GymManagementDAL.Repositories.Interfaces;
using Microsoft.IdentityModel.Tokens;


namespace GymManagementBLL.Services.Classes
{
    internal class PlanService : IPlanService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public PlanService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public IEnumerable<PlanViewModel> GetAllPlans()
        {
            var Plans = _unitOfWork.GetRepository<Plan>().GetAll();
            if (!Plans.Any()) return [];

            return _mapper.Map<IEnumerable<PlanViewModel>>(Plans);
            
        }

        public PlanViewModel? GetPlanById(int planId)
        {
            var plan = _unitOfWork.GetRepository<Plan>().GetById(planId);
            if (plan is null) return null;

            return _mapper.Map<PlanViewModel>(plan);
        }

        public UpdatePlanViewModel? GetPlanToUpdate(int planId)
        {
            var plan = _unitOfWork.GetRepository<Plan>().GetById(planId);
            if (plan is null || !plan.isActive || HasActiveMemberShips(planId)) return null;

            return _mapper.Map<UpdatePlanViewModel>(plan);
        }

        public bool UpdatePlan(int planId, UpdatePlanViewModel updatedPlan) /// how it can be updated without Id?
        {
            var planRepository = _unitOfWork.GetRepository<Plan>();
            var plan = planRepository.GetById(planId);
            if (plan is null || HasActiveMemberShips(planId)) return false;

            try
            {
                _mapper.Map(updatedPlan, plan);
                planRepository.Update(plan);
                return _unitOfWork.SaveChanges() > 0;
            }
            catch
            {
                return false;
            }
        }

        // Soft Delete
        public bool ToogleStatus(int planId)
        {
            var planRepository = _unitOfWork.GetRepository<Plan>();
            var plan = planRepository.GetById(planId);
            if (plan is null || HasActiveMemberShips(planId)) return false;

            plan.isActive = !plan.isActive;
            plan.UpdatedAt = DateTime.Now;
            try
            {
                planRepository.Update(plan);
                return _unitOfWork.SaveChanges() > 0;
            }
            catch
            {
                return false;
            }
        }

        

        #region Helper Methods

        private bool HasActiveMemberShips(int planId)
                => _unitOfWork.GetRepository<MemberShip>().GetAll(MS => MS.PlanId == planId && MS.Status == "Active").Any();  

        #endregion
    }
}
