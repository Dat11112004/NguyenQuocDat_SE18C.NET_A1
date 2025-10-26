using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Security.Claims;
using QuocDat.BusinessLogic.DTOs;
using QuocDat.BusinessLogic.Interfaces;
using QuocDatMVC.Services;
using System.Linq;

namespace QuocDatMVC.Controllers
{
    [Authorize(Roles = "1,2")] // Staff and Lecturer
    public class NewsController : Controller
    {
        private readonly INewsService _newsService;
        private readonly ICategoryService _categoryService;
        private readonly ITagService _tagService;
        private readonly INewsNotificationService _notificationService;

        public NewsController(
            INewsService newsService,
            ICategoryService categoryService,
            ITagService tagService,
            INewsNotificationService notificationService)
        {
            _newsService = newsService;
            _categoryService = categoryService;
            _tagService = tagService;
            _notificationService = notificationService;
        }

        // Action mặc định cho Staff: Xem TẤT CẢ tin tức
        [Authorize(Roles = "1")]
        public IActionResult Index()
        {
            var news = _newsService.GetAllNews().ToList();
            return View(news);
        }

        // Action cho trang chính của Giảng viên và Staff
        [Authorize(Roles = "1,2")]
        public IActionResult NewsManagement()
        {
            var activeNews = _newsService.GetActiveNews();
            return View(activeNews);
        }

        // Action Details
        [Authorize(Roles = "1,2")]
        public IActionResult Details(int id)
        {
            var news = _newsService.GetNewsById(id);
            if (news == null || (User.IsInRole("2") && news.NewsStatus != 1))
            {
                return NotFound();
            }
            return View(news);
        }

        // Create - Staff only
        [Authorize(Roles = "1")]
        public IActionResult Create()
        {
            var model = new NewsArticleCreateDto();
            PopulateDropdowns(model);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "1")]
        public async Task<IActionResult> Create(NewsArticleCreateDto model)
        {
            if (ModelState.IsValid)
            {
                int creatorId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
                var creatorName = User.FindFirstValue(ClaimTypes.Name) ?? "Unknown";

                // Create news article (void method)
                _newsService.CreateNewsArticle(model, creatorId);

                // Get the created news for SignalR notification
                var createdNews = _newsService.GetAllNews()
                    .Where(n => n.NewsTitle == model.NewsTitle && n.CreatedByName == creatorName)
                    .OrderByDescending(n => n.CreatedDate)
                    .FirstOrDefault();

                if (createdNews != null)
                {
                    // Send SignalR notification
                    await _notificationService.NotifyNewsCreated(createdNews, creatorName);
                }

                TempData["SuccessMessage"] = "News article created successfully.";
                return RedirectToAction(nameof(Index));
            }

            PopulateDropdowns(model);
            return View(model);
        }

        // Edit - Staff only
        [Authorize(Roles = "1")]
        public IActionResult Edit(int id)
        {
            var news = _newsService.GetNewsById(id);
            if (news == null)
            {
                return NotFound();
            }

            var model = new NewsArticleUpdateDto
            {
                NewsArticleID = news.NewsArticleID,
                NewsTitle = news.NewsTitle,
                Headline = news.Headline,
                NewsContent = news.NewsContent,
                NewsSource = news.NewsSource,
                NewsStatus = news.NewsStatus,
                CategoryID = news.CategoryID,
                SelectedTagIDs = news.SelectedTagIDs
            };
            PopulateDropdowns(model);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "1")]
        public async Task<IActionResult> Edit(NewsArticleUpdateDto model)
        {
            if (ModelState.IsValid)
            {
                int updaterId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
                var updaterName = User.FindFirstValue(ClaimTypes.Name) ?? "Unknown";

                // Update news article (void method)
                _newsService.UpdateNewsArticle(model, updaterId);

                // Get the updated news for SignalR notification
                var updatedNews = _newsService.GetNewsById(model.NewsArticleID);

                if (updatedNews != null)
                {
                    // Send SignalR notification
                    await _notificationService.NotifyNewsUpdated(updatedNews, updaterName);
                }

                TempData["SuccessMessage"] = "News article updated successfully.";
                return RedirectToAction(nameof(Index));
            }

            PopulateDropdowns(model);
            return View(model);
        }

        // Delete - Staff only
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "1")]
        public async Task<IActionResult> Delete(int id)
        {
            var news = _newsService.GetNewsById(id);
            if (news != null)
            {
                var deleterName = User.FindFirstValue(ClaimTypes.Name) ?? "Unknown";
                var newsTitle = news.NewsTitle;

                // Delete news article (void method)
                _newsService.DeleteNewsArticle(id);

                // Send SignalR notification
                await _notificationService.NotifyNewsDeleted(id, newsTitle, deleterName);

                TempData["SuccessMessage"] = "News article deleted successfully.";
            }

            return RedirectToAction(nameof(Index));
        }

        // Toggle Status - Staff only (AJAX endpoint)
        [HttpPost]
        [Authorize(Roles = "1")]
        public async Task<IActionResult> ToggleStatus(int id)
        {
            try
            {
                var news = _newsService.GetNewsById(id);
                if (news == null)
                {
                    return Json(new { success = false, message = "News article not found." });
                }

                // Toggle status
                var newStatus = news.NewsStatus == 1 ? 0 : 1;
                var updateDto = new NewsArticleUpdateDto
                {
                    NewsArticleID = news.NewsArticleID,
                    NewsTitle = news.NewsTitle,
                    Headline = news.Headline,
                    NewsContent = news.NewsContent,
                    NewsSource = news.NewsSource,
                    NewsStatus = newStatus,
                    CategoryID = news.CategoryID,
                    SelectedTagIDs = news.SelectedTagIDs
                };

                int updaterId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
                var changerName = User.FindFirstValue(ClaimTypes.Name) ?? "Unknown";

                // Update news article (void method)
                _newsService.UpdateNewsArticle(updateDto, updaterId);

                // Send SignalR notification
                await _notificationService.NotifyNewsStatusChanged(id, news.NewsTitle, newStatus, changerName);

                return Json(new
                {
                    success = true,
                    newStatus = newStatus,
                    statusText = newStatus == 1 ? "Active" : "Inactive"
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        // Search
        public IActionResult Search(string searchTerm, int? categoryId, int? status)
        {
            var results = _newsService.SearchNews(searchTerm, categoryId, status);
            ViewBag.Categories = GetCategorySelectList();
            return View(results);
        }

        // My News - Staff only
        [Authorize(Roles = "1")]
        public IActionResult MyNews()
        {
            int accountId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            var news = _newsService.GetNewsByCreator(accountId).ToList();
            return View(news);
        }

        // Helper methods
        private void PopulateDropdowns(NewsArticleCreateDto model)
        {
            ViewBag.Categories = GetCategorySelectList();
            ViewBag.Tags = GetTagSelectList();
            ViewBag.StatusOptions = GetStatusSelectList();
        }

        private void PopulateDropdowns(NewsArticleUpdateDto model)
        {
            ViewBag.Categories = GetCategorySelectList();
            ViewBag.Tags = GetTagSelectList();
            ViewBag.StatusOptions = GetStatusSelectList();
        }

        private List<SelectListItem> GetCategorySelectList()
        {
            return _categoryService.GetActiveCategories()
                .Select(c => new SelectListItem
                {
                    Value = c.CategoryID.ToString(),
                    Text = c.CategoryName
                }).ToList();
        }

        private List<SelectListItem> GetTagSelectList()
        {
            return _tagService.GetAllTags()
                .Select(t => new SelectListItem
                {
                    Value = t.TagID.ToString(),
                    Text = t.TagName
                }).ToList();
        }

        private List<SelectListItem> GetStatusSelectList()
        {
            return new List<SelectListItem>
            {
                new SelectListItem { Value = "1", Text = "Active" },
                new SelectListItem { Value = "0", Text = "Inactive" }
            };
        }
    }
}
