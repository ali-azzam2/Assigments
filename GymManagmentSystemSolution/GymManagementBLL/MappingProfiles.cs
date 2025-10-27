using AutoMapper;
using GymManagementDAL.Entities;
using GymManagementSystemBLL.ViewModels.SessionViewModels;

namespace GymManagementBLL
{
    public class MappingProfiles : Profile
    {
        public MappingProfiles()
        {
            CreateMap<Session, SessionViewModel>()
                .ForMember(SVM => SVM.CategoryName, options => options.MapFrom(S => S.Category.CategoryName))
                .ForMember(SVM => SVM.TrainerName, options => options.MapFrom(S => S.Trainer.Name))
                .ForMember(SVM => SVM.AvailableSlots, options => options.Ignore());

            CreateMap<CreateSessionViewModel, Session>();

            CreateMap<Session, UpdateSessionViewModel>().ReverseMap();  
               
        }
    }
}
