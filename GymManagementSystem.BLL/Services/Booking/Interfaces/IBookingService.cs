using GymManagementSystem.BLL.Services.Booking.ViewModels;
using GymManagementSystem.BLL.Services.MemberShips.ViewModels;
using GymManagementSystem.BLL.Services.Sessions.ViewModels;
using GymManagmentSystem.BLL.Common;

namespace GymManagementSystem.BLL.Services.Booking.Interfaces
{
    public interface IBookingService
    {
        Task<Result<IEnumerable<SessionViewModel>>> GetAllSessionsAsync(CancellationToken cancellationToken = default);
        Task<Result<IEnumerable<MemberForSessionViewModel>>> GetSessionMembersAsync(int sessionId,CancellationToken cancellationToken = default);
        Task<Result<IEnumerable<MemberSelectViewModel>>> GetMembersForBookingDropdownAsync(int sessionId,CancellationToken cancellationToken = default);
        Task<Result> CreateBookingAsync(CreateBookingViewModel model, CancellationToken cancellationToken = default);
        Task<Result> CancelBookingAsync(int sessionId, int memberId, CancellationToken ct = default);
        Task<Result> MarkAttendanceAsync(int memberId, int sessionId, CancellationToken ct = default);
    }
}
