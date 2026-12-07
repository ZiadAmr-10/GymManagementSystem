using GymManagementSystem.DAL.Data.Context;
using GymManagementSystem.DAL.Models;
using GymManagementSystem.DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.DAL.Repositories.Classes
{
    public class BookingRepository : Repository<MemberSession>, IBookingRepository
    {
        public BookingRepository(GymDbContext dbContext) : base(dbContext)
        {
        }

        public async Task<IEnumerable<MemberSession>> GetMemberSessionsBySessionIdAsync(int sessionId, CancellationToken ct = default)
            => await _dbContext.MemberSessions.AsNoTracking()
              .Include(m => m.Member).Where(s => s.SessionId == sessionId).ToListAsync(ct);
        public async Task<IEnumerable<MemberSession>> GetMemberBookingsWithSessionsAsync( int memberId, CancellationToken ct = default)
        {
            return await _dbContext.MemberSessions
                                    .AsNoTracking()
                                    .Include(ms => ms.Session)
                                    .Where(ms => ms.MemberId == memberId)
                                    .ToListAsync(ct);
        }
        public async Task<MemberSession?> GetBookingAsync(int sessionId, int memberId)
        {
            return await _dbContext.MemberSessions.FirstOrDefaultAsync(b => b.SessionId == sessionId && b.MemberId == memberId);
        }
    }
}
