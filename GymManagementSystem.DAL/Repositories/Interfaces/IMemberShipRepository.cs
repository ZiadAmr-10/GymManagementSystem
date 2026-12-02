using GymManagementSystem.DAL.Models;
using System.Linq.Expressions;

namespace GymManagementSystem.DAL.Repositories.Interfaces
{
    public interface IMemberShipRepository : IRepository<MemberShip>
    {
        Task<List<MemberShip>> GetAllMemberShipsWithMembersAndPlansAsync(Expression<Func<MemberShip, bool>>? expression,
        CancellationToken cancellationToken = default);
        Task<MemberShip?> GetActiveMemberShipByMemberIdAsync(int memberId,CancellationToken cancellationToken = default);
    }
}
