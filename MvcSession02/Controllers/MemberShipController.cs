using GymManagmentSystemG01.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace GymManagmentSystemG01.Controllers
{
    public class MemberShipController : Controller
    {
        private readonly IMemberShipService _memberShipService;

        public MemberShipController(IMemberShipService memberShipService)
        {
            _memberShipService = memberShipService;
        }
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var memberships = await _memberShipService.GetAllMemberShipAsync(ct);
            return View(memberships);
        }
    }
}
