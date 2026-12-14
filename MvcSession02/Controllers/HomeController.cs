using Microsoft.AspNetCore.Mvc;
using GymManagmentSystemG01.Models;
using System.Diagnostics;
using GymManagmentSystemG01.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;

namespace GymManagmentSystemG01.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IAnalyticsService _analyticsService;

        public HomeController(ILogger<HomeController> logger, IAnalyticsService analyticsService)
        {
            _logger = logger;
            _analyticsService = analyticsService;
        }

        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var VM = await _analyticsService.GetAnalyticsDataAsync(ct);
            return View(VM);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
