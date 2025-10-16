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

        public PlanService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public IEnumerable<PlanViewModel> GetAllPlans()
        {
            var Plans = _unitOfWork.GetRepository<Plan>().GetAll();
            if (Plans.IsNullOrEmpty()) return [];

            return Plans.Select(P => new PlanViewModel
            {
                Id = P.Id,
                Name = P.Name,
                Description = P.Description,
                DurationDays = P.DurationDays,
                isActive = P.isActive,
                Price = P.Price,
            });
        }

        public PlanViewModel? GetPlanById(int planId)
        {
            var plan = _unitOfWork.GetRepository<Plan>().GetById(planId);
            if (plan is null) return null;

            return new PlanViewModel
            {
                Id = plan.Id,
                Name = plan.Name,
                Description = plan.Description,
                DurationDays = plan.DurationDays,
                isActive = plan.isActive,
                Price = plan.Price,
            };
        }

        public UpdatePlanViewModel? GetPlanToUpdate(int planId)
        {
            var plan = _unitOfWork.GetRepository<Plan>().GetById(planId);
            if (plan is null || !plan.isActive || HasActiveMemberShips(planId)) return null;

            return new UpdatePlanViewModel
            {
                Description = plan.Description,
                DurationDays = plan.DurationDays,
                Price = plan.Price,
                PlanName = plan.Name
            };
        }

        public bool UpdatePlan(int planId, UpdatePlanViewModel updatedPlan) /// how it can be updated without Id?
        {
            var planRepository = _unitOfWork.GetRepository<Plan>();
            var plan = planRepository.GetById(planId);
            if (plan is null || HasActiveMemberShips(planId)) return false;

            try
            {
                (plan.Description, plan.DurationDays, plan.Price, plan.UpdatedAt) =
                (updatedPlan.Description, updatedPlan.DurationDays, updatedPlan.Price, DateTime.Now);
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
