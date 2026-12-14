using GymManagmentSystemG01.ViewModels;

namespace GymManagmentSystemG01.Services.Interfaces
{
    public interface IAnalyticsService
    {
        Task<AnalyticsViewModel> GetAnalyticsDataAsync(CancellationToken ct = default);
    }
}
