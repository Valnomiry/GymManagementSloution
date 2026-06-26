using AutoMapper;
using GymManagement.BLL.ViewModels.Members;
using GymManagement.BLL.ViewModels.Sessions;
using GymManagement.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagement.BLL
{
    public class MappingProfile:Profile
    {
        public MappingProfile()
        {
            CreateMap<CreateMemberViewModel, Member>()
                .ForMember(D=>D.Adress,M=>M.MapFrom(S=>new Adress()
                {
                    BuildingNumber= S.BuildingNumber,
                    Street= S.Street,
                    City= S.City
                })).ForMember(D => D.Adress, M => M.MapFrom(S => new HealthRecord()
                {
                    Height= S.HealthRecordViewModel.Height,
                    Weight= S.HealthRecordViewModel.Weight,
                    BloodType= S.HealthRecordViewModel.BloodType,
                    Note = S.HealthRecordViewModel.Note,
                    
                }))
                ;



            CreateMap<Member, MemberViewModel>()
                .ForMember(m=>m.DataOfBirth,o=>o.MapFrom(s=>s.DateOfBirth.ToShortDateString()))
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
        }
    }
}
