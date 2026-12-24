using GymManagementSystem.BLL.Services.Members.ViewModels;
using GymManagementSystem.DAL.Models;
using GymManagmentSystem.BLL.Common;

namespace GymManagementSystem.BLL.Services.Members.Intefaces;

public interface IMemberService
{
    public Task<Result<IEnumerable<MemberViewModel>>> GetMembersAsync();
    public Task<Result> AddMemberAsync(CreateMemberViewModel model);
    public Task<Result<MemberDetailsViewModel?>> GetMemberAsync(int? Id);
    public Task<Result<HealthRecordViewModel?>> GetHealthRecordAsync(int? Id);
    public Task<Result<MemberToUpdateViewModel?>> GetMemberToUpdateAsync(int? Id);
    public Task<Result> UpdateMemberAsync(MemberToUpdateViewModel model);
    public Task<Result> DeleteMemberAsync(int? Id);
}
