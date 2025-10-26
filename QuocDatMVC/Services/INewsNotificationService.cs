using QuocDat.BusinessLogic.DTOs;

namespace QuocDatMVC.Services
{
    public interface INewsNotificationService
    {
        Task NotifyNewsCreated(NewsArticleDto news, string creatorName);
        Task NotifyNewsUpdated(NewsArticleDto news, string updaterName);
        Task NotifyNewsDeleted(int newsId, string newsTitle, string deleterName);
        Task NotifyNewsStatusChanged(int newsId, string newsTitle, int newStatus, string changerName);
    }
}
