using GymManagementSystem.BLL.Services.Analytics.Interfaces;
using GymManagementSystem.BLL.Services.Analytics.ViwModels;
using GymManagementSystem.DAL.Models;
using GymManagementSystem.DAL.Repositories.Interfaces;
using GymManagmentSystem.BLL.Common;

namespace GymManagementSystem.BLL.Services.Analytics.Classes
{
    public class AnalyticService : IAnalyticService
    {
        private IUnitOfWork _unitOfWork;

        public AnalyticService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Result<AnalyticsViewModel>> GetDataAsync()
        {
            try
            {
                var data = new AnalyticsViewModel()
                {
                    TotalMembers = await _unitOfWork.GetRepository<Member>().CountAsync(),
                    ActiveMembers = await _unitOfWork.GetRepository<MemberShip>().CountAsync(x => x.EndDate > DateTime.Now && x.CreatedAt <= DateTime.Now),
                    TotalTrainers = await _unitOfWork.GetRepository<Trainer>().CountAsync(),
                    UpcomingSessions = await _unitOfWork.GetRepository<Session>().CountAsync(x => x.StartDate > DateTime.Now),
                    OngoingSessions = await _unitOfWork.GetRepository<Session>().CountAsync(x => x.StartDate <= DateTime.Now && x.EndDate >= DateTime.Now),
                    CompletedSessions = await _unitOfWork.GetRepository<Session>().CountAsync(x => x.EndDate < DateTime.Now),
                };
                return Result<AnalyticsViewModel>.OK(data);
            }
            catch
            {
                return Result<AnalyticsViewModel>.Fail("Failed to load analytics");
            }
        }
    }
}
