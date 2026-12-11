using GymManagementSystem.BLL.Services.Analytics.ViwModels;
using GymManagmentSystem.BLL.Common;

namespace GymManagementSystem.BLL.Services.Analytics.Interfaces
{
    public interface IAnalyticService
    {
        public Task<Result<AnalyticsViewModel>> GetDataAsync();
    }
}
