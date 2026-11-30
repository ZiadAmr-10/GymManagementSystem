using GymManagementSystem.BLL.Services.MemberShips.ViewModels;
using GymManagmentSystem.BLL.Common;

namespace GymManagementSystem.BLL.Services.MemberShips.Interfaces
{
    public interface IMemberShipService
    {
        Task<Result<IEnumerable<MemberShipViewModel>>> GetAllMembershipAsync(CancellationToken cancellationToken = default);
    }
}
