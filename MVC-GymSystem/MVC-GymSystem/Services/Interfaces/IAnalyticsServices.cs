using MVC_GymSystem.ViewModels.Analytics;

namespace MVC_GymSystem.Services.Interfaces
{
    public interface IAnalyticsServices
    {
        Task<AnalyticsViewModel> GetData(CancellationToken ct = default);
    }
}
