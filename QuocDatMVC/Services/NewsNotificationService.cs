using Microsoft.AspNetCore.SignalR;
using QuocDatMVC.Hubs;
using QuocDat.BusinessLogic.DTOs;

namespace QuocDatMVC.Services
{
    public class NewsNotificationService : INewsNotificationService
    {
        private readonly IHubContext<NewsHub> _hubContext;

        public NewsNotificationService(IHubContext<NewsHub> hubContext)
        {
            _hubContext = hubContext;
        }

        public async Task NotifyNewsCreated(NewsArticleDto news, string creatorName)
        {
            var notification = new
            {
                NewsId = news.NewsArticleID,
                Title = news.NewsTitle,
                Headline = news.Headline,
                Category = news.CategoryName,
                CreatedBy = creatorName,
                CreatedDate = news.CreatedDate,
                Status = news.NewsStatus,
                Message = $"New article '{news.NewsTitle}' created by {creatorName}"
            };

            // Send to Staff group (all news)
            await _hubContext.Clients.Group("NewsStaff").SendAsync("NewsCreated", notification);

            // Send to Lecturer group only if the news is active
            if (news.NewsStatus == 1)
            {
                await _hubContext.Clients.Group("NewsLecturer").SendAsync("NewsCreated", notification);
            }

            Console.WriteLine($"News created notification sent: {news.NewsTitle}");
        }

        public async Task NotifyNewsUpdated(NewsArticleDto news, string updaterName)
        {
            var notification = new
            {
                NewsId = news.NewsArticleID,
                Title = news.NewsTitle,
                Headline = news.Headline,
                Category = news.CategoryName,
                UpdatedBy = updaterName,
                Status = news.NewsStatus,
                Message = $"Article '{news.NewsTitle}' updated by {updaterName}"
            };

            // Send to Staff group
            await _hubContext.Clients.Group("NewsStaff").SendAsync("NewsUpdated", notification);

            // Send to Lecturer group only if the news is active
            if (news.NewsStatus == 1)
            {
                await _hubContext.Clients.Group("NewsLecturer").SendAsync("NewsUpdated", notification);
            }

            Console.WriteLine($"News updated notification sent: {news.NewsTitle}");
        }

        public async Task NotifyNewsDeleted(int newsId, string newsTitle, string deleterName)
        {
            var notification = new
            {
                NewsId = newsId,
                Title = newsTitle,
                DeletedBy = deleterName,
                Message = $"Article '{newsTitle}' deleted by {deleterName}"
            };

            // Send to both Staff and Lecturer groups
            await _hubContext.Clients.Group("NewsStaff").SendAsync("NewsDeleted", notification);
            await _hubContext.Clients.Group("NewsLecturer").SendAsync("NewsDeleted", notification);

            Console.WriteLine($"News deleted notification sent: {newsTitle}");
        }

        public async Task NotifyNewsStatusChanged(int newsId, string newsTitle, int newStatus, string changerName)
        {
            var notification = new
            {
                NewsId = newsId,
                Title = newsTitle,
                NewStatus = newStatus,
                StatusText = newStatus == 1 ? "Active" : "Inactive",
                ChangedBy = changerName,
                Message = $"Article '{newsTitle}' status changed to {(newStatus == 1 ? "Active" : "Inactive")} by {changerName}"
            };

            // Send to Staff group
            await _hubContext.Clients.Group("NewsStaff").SendAsync("NewsStatusChanged", notification);

            // Send to Lecturer group
            await _hubContext.Clients.Group("NewsLecturer").SendAsync("NewsStatusChanged", notification);

            Console.WriteLine($"News status changed notification sent: {newsTitle} -> {(newStatus == 1 ? "Active" : "Inactive")}");
        }
    }
}
