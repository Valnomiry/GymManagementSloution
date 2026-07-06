using AutoMapper;
using GymManagement.BLL.ViewModels.Members;
using GymManagement.BLL.ViewModels.Sessions;
using GymManagement.DAL.Models;

namespace GymManagement.BLL
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<CreateMemberViewModel, Member>()
                .ForMember(D => D.Adress, M => M.MapFrom(S => new Adress()
                {
                    BuildingNumber = S.BuildingNumber,
                    Street = S.Street,
                    City = S.City
                })).ForMember(D => D.HealthRecord , M => M.MapFrom(S => new HealthRecord()
                {
                    Height = S.HealthRecordViewModel.Height,
                    Weight = S.HealthRecordViewModel.Weight,
                    BloodType = S.HealthRecordViewModel.BloodType,
                    Note = S.HealthRecordViewModel.Note,

                }))
                ;



            CreateMap<Member, MemberViewModel>()
                .ForMember(m => m.DataOfBirth, o => o.MapFrom(s => s.DateOfBirth.ToShortDateString()))
                .ForMember(m => m.Address, o => o.MapFrom(s => $"{s.Adress.BuildingNumber}-{s.Adress.Street}-{s.Adress.City}"))
                //.ForMember(m => m.PlanName, o => o.MapFrom(s => s.Plans.))
                ;
            MappSession();

        }

        private void MappSession()
        {
            CreateMap<CreateSessionViewModel, Session>();
            CreateMap<Trainer, TrainerSelectViewModel>();
            CreateMap<Category, CategorySelectViewModel>();
            CreateMap<Session, SessionViewModel>()
                .ForMember(m => m.TrainerName, o => o.MapFrom(s => s.Trainer.Name))
                .ForMember(m => m.CategoryName, o => o.MapFrom(s => s.Category.CategoryName));
            CreateMap<Session, UpdateSessionViewModel>();
        }
    }
}
