using AutoMapper;
using GymManagementSystem.BLL.Services.MemberShips.ViewModels;
using GymManagementSystem.DAL.Models;

namespace GymManagementSystem.BLL.Services.MemberShips.Mapping
{
    public class MemberShipProfile : Profile
    {
        public MemberShipProfile()
        {
            CreateMap<MemberShip, MemberShipViewModel>()
                    .ForMember(dest => dest.StartDate, opt => opt.MapFrom(src => src.CreatedAt))
                    .ForMember(dest => dest.MemberName, opt => opt.MapFrom(src => src.Member.Name))
                    .ForMember(dest => dest.PlanName, opt => opt.MapFrom(src => src.Plan.Name))
                    .ForMember(dest => dest.MemberEmail,opt => opt.MapFrom(src => src.Member.Email))
                    .ForMember(dest => dest.MemberPhone,opt => opt.MapFrom(src => src.Member.Phone));

            CreateMap<Member, MemberSelectViewModel>();
            CreateMap<Plan, PlanSelectViewModel>();
            CreateMap<CreateMemberShipViewModel, MemberShip>()
                    .ForMember(dest => dest.CreatedAt,opt => opt.MapFrom(src => src.StartDate ?? DateTime.Now))
                    .ForMember(dest => dest.EndDate, opt => opt.Ignore());
        }
    }
}
