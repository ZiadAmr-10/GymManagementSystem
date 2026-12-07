using GymManagementSystem.BLL.Services.Booking.ViewModels;
using GymManagementSystem.BLL.Services.Sessions.ViewModels;
using GymManagmentSystem.BLL.Common;

namespace GymManagementSystem.BLL.Services.Booking.Interfaces
{
    public interface IBookingService
    {
        Task<Result<IEnumerable<SessionViewModel>>> GetAllSessionsAsync(CancellationToken cancellationToken = default);
        Task<Result<IEnumerable<MemberForSessionViewModel>>> GetSessionMembersAsync(int sessionId,CancellationToken cancellationToken = default);

    }
}
