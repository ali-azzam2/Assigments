 using AutoMapper;
using GymManagementBLL.ViewModels.MemberViewModels;
using GymManagementBLL.ViewModels.PlanViewModels;
using GymManagementBLL.ViewModels.SessionViewModels;
using GymManagementBLL.ViewModels.TrainerViewModels;
using GymManagementDAL.Entities;
using GymManagementSystemBLL.ViewModels.SessionViewModels;

namespace GymManagementBLL
{
    public class MappingProfiles : Profile
    {
        public MappingProfiles() // CreateMap<Source,Destination>
        {
            MapSession();
            MapMember();
            MapPlan(); // Copied
            MapTrainer(); // Copied
        }

        private void MapSession()
        {
            CreateMap<Session, SessionViewModel>()
                .ForMember(SVM => SVM.CategoryName, options => options.MapFrom(S => S.Category.CategoryName))
                .ForMember(SVM => SVM.TrainerName, options => options.MapFrom(S => S.Trainer.Name))
                .ForMember(SVM => SVM.AvailableSlots, options => options.Ignore());

            CreateMap<CreateSessionViewModel, Session>();

            CreateMap<Session, UpdateSessionViewModel>().ReverseMap();

            CreateMap<Trainer, TrainerSelectViewModel>();
            CreateMap<Category, CategorySelectViewModel>()
                .ForMember(CS => CS.Name, opt => opt.MapFrom(src => src.CategoryName));
            
        }

        private void MapMember()
        {
            //CreateMap<CreateMemberViewModel, Member>()
            //    .ForMember(M => M.Address, opt => opt.MapFrom(C => new Address()   // Create New Object For Address
            //    { 
            //        BuildingNumber = C.BuildingNumber,
            //        City = C.City,
            //        Street = C.Street,
            //    })); 

            CreateMap<CreateMemberViewModel, Member>()
                .ForMember(M => M.Address, opt => opt.MapFrom(C => C)) // First
                .ForMember(M => M.HealthRecord, opt => opt.MapFrom(C => C.HealthRecordViewModel));   // Second            
                

            CreateMap<CreateMemberViewModel, Address>(). // For First
                ForMember(A => A.BuildingNumber, opt => opt.MapFrom(C => C.BuildingNumber)).
                ForMember(A => A.Street, opt => opt.MapFrom(C => C.Street)).
                ForMember(A => A.City, opt => opt.MapFrom(C => C.City));

            CreateMap<HealthRecordViewModel, HealthRecord>(). // For Second
                ReverseMap();

            CreateMap<Member, MemberViewModel>()
                .ForMember(MVM => MVM.Gender, opt => opt.MapFrom(M => M.Gender.ToString()))
                .ForMember(VM => VM.DateOFBirth, opt => opt.MapFrom(M => M.DateOfBirth.ToShortDateString()))
                .ForMember(VM => VM.Address, opt => opt.MapFrom(M => $"{M.Address.BuildingNumber} - {M.Address.Street} - {M.Address.City}"));


            CreateMap<Member, MemberToUpdateViewModel>().
                ForMember(VM => VM.BuildingNumber, opt => opt.MapFrom(M => M.Address.BuildingNumber)).
                ForMember(VM => VM.Street, opt => opt.MapFrom(M => M.Address.Street)).
                ForMember(VM => VM.City, opt => opt.MapFrom(M => M.Address.City));

            CreateMap<MemberToUpdateViewModel, Member>()
                .ForMember(U => U.Photo, opt => opt.Ignore())
                .ForMember(U => U.Name, opt => opt.Ignore())
                .AfterMap((U, M)  =>
                {
                    M.Address.Street = U.Street;
                    M.Address.City = U.City;
                    M.Address.BuildingNumber = U.BuildingNumber;
                    M.UpdatedAt = DateTime.Now;
                });
            

        }

        private void MapTrainer()
        {
            CreateMap<CreateTrainerViewModel, Trainer>()
                .ForMember(dest => dest.Address, opt => opt.MapFrom(src => new Address
                {
                    BuildingNumber = src.BuildingNumber,
                    Street = src.Street,
                    City = src.City
                }));

            CreateMap<Trainer, TrainerViewModel>()
                .ForMember(VM => VM.Address, opt => opt.MapFrom(T => $"{T.Address.BuildingNumber} - {T.Address.Street} - {T.Address.City}")); 

            CreateMap<Trainer, TrainerToUpdateViewModel>()
                .ForMember(dist => dist.Street, opt => opt.MapFrom(src => src.Address.Street))
                .ForMember(dist => dist.City, opt => opt.MapFrom(src => src.Address.City))
                .ForMember(dist => dist.BuildingNumber, opt => opt.MapFrom(src => src.Address.BuildingNumber));

            CreateMap<TrainerToUpdateViewModel, Trainer>()
            .ForMember(dest => dest.Name, opt => opt.Ignore())
            .AfterMap((src, dest) =>
            {
                dest.Address.BuildingNumber = src.BuildingNumber;
                dest.Address.City = src.City;
                dest.Address.Street = src.Street;
                dest.UpdatedAt = DateTime.Now;
            });
        }

        private void MapPlan()
        {
            CreateMap<Plan, PlanViewModel>();
            CreateMap<Plan, UpdatePlanViewModel>().ForMember(dest => dest.PlanName, opt => opt.MapFrom(src => src.Name));
            CreateMap<UpdatePlanViewModel, Plan>()
           .ForMember(dest => dest.Name, opt => opt.Ignore())
           .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(src => DateTime.Now));

        }
    }
}
