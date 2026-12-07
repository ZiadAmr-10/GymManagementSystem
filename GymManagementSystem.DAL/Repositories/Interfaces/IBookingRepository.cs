using GymManagementSystem.DAL.Models;

namespace GymManagementSystem.DAL.Repositories.Interfaces
{
    public interface IBookingRepository : IRepository<MemberSession>
    {
        public Task<IEnumerable<MemberSession>> GetMemberSessionsBySessionIdAsync(int sessionId, CancellationToken ct = default);
        Task<IEnumerable<MemberSession>> GetMemberBookingsWithSessionsAsync(int memberId , CancellationToken ct = default);
        Task<MemberSession?> GetBookingAsync(int sessionId, int memberId);

    }
}
