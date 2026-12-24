using AutoMapper;
using GymManagementSystem.BLL.Services.Booking.Interfaces;
using GymManagementSystem.BLL.Services.Booking.ViewModels;
using GymManagementSystem.BLL.Services.MemberShips.ViewModels;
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
        public async Task<Result<IEnumerable<MemberSelectViewModel>>> GetMembersForBookingDropdownAsync(int sessionId, CancellationToken cancellationToken = default)
        {
            try
            {
                if (sessionId <= 0)
                    return Result<IEnumerable<MemberSelectViewModel>>.Fail("Invalid Session ID");

                var session = await _unitOfWork.sessionRepository.GetSessionWithTrainerAndCategoryAsync(sessionId);
                if (session == null)
                    return Result<IEnumerable<MemberSelectViewModel>>.NotFound("Session Not Found");
                
                var bookings = await _unitOfWork.bookingRepository.GetMemberSessionsBySessionIdAsync(sessionId,cancellationToken);
                var bookedMemberIds = bookings.Select(x => x.MemberId).ToList();

                var activeMemberships = await _unitOfWork.memberShipRepository.GetAllMemberShipsWithMembersAndPlansAsync(m => m.EndDate > DateTime.Now && m.CreatedAt <= DateTime.Now,cancellationToken);

                var availableMembers = activeMemberships.Where(m => !bookedMemberIds.Contains(m.MemberId)).Select(m => m.Member);

                var result = _mapper.Map<IEnumerable<MemberSelectViewModel>>(availableMembers);

                return Result<IEnumerable<MemberSelectViewModel>>.OK(result);
            }
            catch
            {
                return Result<IEnumerable<MemberSelectViewModel>>.Fail("Internal server error");
            }
        }

        public async Task<Result> CreateBookingAsync(CreateBookingViewModel model, CancellationToken ct = default)
        {
            try
            {
                if (model == null)
                    return Result.Fail("Fail to add MemberSession");

                if (model.SessionId <= 0)
                    return Result.Fail("Invalid Session ID");
                if (model.MemberId <= 0)
                    return Result.Fail("Invalid Member ID");

                var session = await _unitOfWork.sessionRepository.GetByIdAsync(model.SessionId);
                if (session == null)
                    return Result.NotFound("Session Not Found");

                var member= await _unitOfWork.memberRepository.GetByIdAsync(model.MemberId);
                if (member == null)
                    return Result.NotFound("Member Not Found");

                if (session.EndDate < DateTime.Now)
                    return Result.Fail("Session Ended");

                if (session.StartDate <= DateTime.Now)
                    return Result.Fail("Session Already Started");

                var IsActtiveMebership = await _unitOfWork.memberShipRepository.AnyAsync(m => m.MemberId == model.MemberId && m.EndDate > DateTime.Now && m.CreatedAt <= DateTime.Now, ct);
                if (!IsActtiveMebership)
                    return Result.Fail("MemberShip Expired");

                var isBooked = await _unitOfWork.bookingRepository.AnyAsync(b => b.SessionId == model.SessionId && b.MemberId == model.MemberId);
                if (isBooked)
                    return Result.Fail("Member Already Booked");

                var memberBookings = await _unitOfWork.bookingRepository.GetMemberBookingsWithSessionsAsync(model.MemberId, ct);
                var hasConflict = memberBookings.Any(b => b.Session.StartDate < session.EndDate && b.Session.EndDate > session.StartDate);
                if (hasConflict)
                    return Result.Fail("Member Has Another Session At The Same Time");

                var bookedSessions = await _unitOfWork.sessionRepository.GetCountOfBookedSlotsAsync(model.SessionId);
                if (bookedSessions >= session.Capacity)
                    return Result.Fail("Session Capacity is Full");

                var memberSession = _mapper.Map<MemberSession>(model);
                await _unitOfWork.bookingRepository.AddAsync(memberSession);
                var result =  await _unitOfWork.SaveChangesAsync() > 0;

                if (result)
                    return Result.OK();

                return Result.Fail("Failed to add booking");

            }
            catch
            {
                return Result.Fail("Internal Server error");
            }
        }
       public async Task<Result> CancelBookingAsync(int sessionId, int memberId, CancellationToken ct = default)
        {
            try
            {
                if (sessionId <= 0)
                    return Result.Fail("Invalid Session ID");

                if (memberId <= 0)
                    return Result.Fail("Invalid Member ID");

                var session = await _unitOfWork.sessionRepository.GetByIdAsync(sessionId);

                if (session == null)
                    return Result.NotFound("Session Not Found");

                if (session.EndDate <= DateTime.Now)
                    return Result.Fail("Session Already Ended");

                if (session.StartDate <= DateTime.Now)
                    return Result.Fail("Session Already Started");

                var booking = await _unitOfWork.bookingRepository.GetBookingAsync(sessionId, memberId);
               

                if (booking == null)
                    return Result.NotFound("Booking Not Found");

                await  _unitOfWork.bookingRepository.DeleteAsync(booking);

                var result = await _unitOfWork.SaveChangesAsync() > 0;

                if (result)
                    return Result.OK();

                return Result.Fail("Failed to cancel booking");
            }
            catch
            {
                return Result.Fail("Internal Server error");
            }
        }
        public async Task<Result> MarkAttendanceAsync(int memberId, int sessionId, CancellationToken ct = default)
        {
            try
            {
                if (memberId <= 0)
                    return Result.Fail("Invalid Member ID");

                if (sessionId <= 0)
                    return Result.Fail("Invalid Session ID");

                var session = await _unitOfWork.sessionRepository.GetByIdAsync(sessionId);

                if (session == null)
                    return Result.NotFound("Session Not Found");

                if (session.EndDate > DateTime.Now)
                    return Result.Fail("Attendance Can Only Be Marked For Completed Sessions");

                var booking = await _unitOfWork.bookingRepository.GetBookingAsync(sessionId, memberId);

                if (booking == null)
                    return Result.NotFound("Booking Not Found");

                if (booking.IsAttended)
                    return Result.Fail("Attendance Already Marked");

                booking.IsAttended = true;

                await _unitOfWork.bookingRepository.UpdateAsync(booking);

                var result = await _unitOfWork.SaveChangesAsync() > 0;

                if (result)
                    return Result.OK();

                return Result.Fail("Failed To Mark Attendance");
            }
            catch
            {
                return Result.Fail("Internal Server Error");
            }
        }
    }
}
