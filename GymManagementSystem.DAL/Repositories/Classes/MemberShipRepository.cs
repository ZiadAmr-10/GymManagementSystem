using GymManagementSystem.DAL.Data.Context;
using GymManagementSystem.DAL.Models;
using GymManagementSystem.DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymManagementSystem.DAL.Repositories.Classes
{
    public class MemberShipRepository : Repository<MemberShip>, IMemberShipRepository
    {
        public MemberShipRepository(GymDbContext dbContext) : base(dbContext)
        {
        }

        public Task<List<MemberShip>> GetAllMemberShipsWithMembersAndPlansAsync(Expression<Func<MemberShip, bool>>? expression, CancellationToken cancellationToken = default)
        {
            IQueryable<MemberShip> query = _dbContext.MemberShips
                                           .AsNoTracking()
                                           .Include(m => m.Plan)
                                           .Include(m => m.Member);

            if (expression != null)
            {
                query = query.Where(expression);
            }

            return query.ToListAsync(cancellationToken);
        }


        public async Task<MemberShip?> GetActiveMemberShipByMemberIdAsync(int memberId, CancellationToken cancellationToken = default)
        {
            return await _dbContext.MemberShips.FirstOrDefaultAsync(m => m.MemberId == memberId && m.EndDate > DateTime.Now && m.CreatedAt <= DateTime.Now,
            cancellationToken);
        }

    }
}
