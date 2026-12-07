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
    }
}
