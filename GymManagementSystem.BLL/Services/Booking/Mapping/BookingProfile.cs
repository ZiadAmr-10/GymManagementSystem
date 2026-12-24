using AutoMapper;
using GymManagementSystem.BLL.Services.Booking.ViewModels;
using GymManagementSystem.BLL.Services.Sessions.ViewModels;
using GymManagementSystem.DAL.Models;

namespace GymManagementSystem.BLL.Services.Booking.Mapping
{
    public class BookingProfile : Profile
    {
        public BookingProfile()
        {
            CreateMap<Session, SessionViewModel>()
                     .ForMember(dest => dest.TrainerName, opt => opt.MapFrom(src => src.Trainer.Name))
                     .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category.CategoryName));

            CreateMap<MemberSession, MemberForSessionViewModel>()
                      .ForMember(dest => dest.MemberName, opt => opt.MapFrom(src => src.Member.Name))
                      .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.Member.Email))
                      .ForMember(dest => dest.Phone, opt => opt.MapFrom(src => src.Member.Phone))
                      .ForMember(dest => dest.Photo, opt => opt.MapFrom(src => src.Member.Photo))
                      .ForMember(dest => dest.BookingDate, opt => opt.MapFrom(src => src.CreatedAt));

            CreateMap<CreateBookingViewModel, MemberSession>()
                        .ForMember(dest => dest.SessionId, opt => opt.MapFrom(src => src.SessionId))
                        .ForMember(dest => dest.MemberId, opt => opt.MapFrom(src => src.MemberId));
        }
    }
}
