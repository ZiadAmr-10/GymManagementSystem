using AutoMapper;
using GymManagementSystem.BLL.Services.Booking.Interfaces;
using GymManagementSystem.BLL.Services.Booking.ViewModels;
using GymManagementSystem.BLL.Services.Sessions.ViewModels;
using GymManagementSystem.DAL.Models;
using GymManagementSystem.DAL.Repositories.Interfaces;
using GymManagmentSystem.BLL.Common;

namespace GymManagementSystem.BLL.Services.Booking.Classes
{
    public class BookingService : IBookingService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public BookingService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<Result<IEnumerable<SessionViewModel>>> GetAllSessionsAsync(CancellationToken cancellationToken = default)
        {

            var sessions = await _unitOfWork.sessionRepository.GetAllSessionsWithTrainerAndCategoryAsync();



            var mappedSession = _mapper.Map<IEnumerable<SessionViewModel>>(sessions);

            foreach (var session in mappedSession)
            {
                session.AvailableSlots = session.Capacity - await _unitOfWork.sessionRepository.GetCountOfBookedSlotsAsync(session.Id);
            }

            return Result<IEnumerable<SessionViewModel>>.OK(mappedSession);
        }

        public async Task<Result<IEnumerable<MemberForSessionViewModel>>> GetSessionMembersAsync(int sessionId, CancellationToken ct = default)
        {
            try
            {
                if (sessionId <= 0)
                    return Result<IEnumerable<MemberForSessionViewModel>>.NotFound("SessionNotFound");

                var session = await _unitOfWork.sessionRepository.GetSessionWithTrainerAndCategoryAsync(sessionId);
                if (session == null)
                    return Result<IEnumerable<MemberForSessionViewModel>>.NotFound("SessionNotFound");

                var bookings = await _unitOfWork.bookingRepository.GetMemberSessionsBySessionIdAsync(sessionId,ct);
            

                var members = _mapper.Map<IEnumerable<MemberForSessionViewModel>>(bookings);

                return Result<IEnumerable<MemberForSessionViewModel>>.OK(members);
            }
            catch
            {
                return Result<IEnumerable<MemberForSessionViewModel>>.Fail("Internal server error");
            }
        }
    }
}
