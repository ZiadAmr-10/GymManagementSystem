using GymManagementSystem.BLL.Services.MemberShips.ViewModels;
using GymManagmentSystem.BLL.Common;

namespace GymManagementSystem.BLL.Services.MemberShips.Interfaces
{
    public interface IMemberShipService
    {
        Task<Result<IEnumerable<MemberShipViewModel>>> GetAllMembershipAsync(CancellationToken cancellationToken = default);
        Task<Result<IEnumerable<MemberSelectViewModel>>> GetMembersForSelectAsync();

        Task<Result<IEnumerable<PlanSelectViewModel>>> GetPlansForSelectAsync();
        Task<Result> CreateMemberShipAsync(CreateMemberShipViewModel model,CancellationToken cancellationToken = default);
        Task<Result> CancelMemberShipAsync(int memberId,CancellationToken cancellationToken = default);
    }
}
