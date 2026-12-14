using GymManagmentSystemG01.Services.Interfaces;
using GymManagmentSystemG01.ViewModels.MemberShip;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GymManagmentSystemG01.Controllers
{
    [Authorize]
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

        [HttpGet]
        public async Task<IActionResult> Create(int? memberId, CancellationToken ct)
        {
            await PopulateDropDownsAsync(ct);
            return View(new CreateMemberShipViewModel() { memberId = memberId ?? 0, StartDate = DateTime.Today});
        }

        private async Task PopulateDropDownsAsync(CancellationToken ct)
        {
            ViewBag.Plans = new SelectList(await _memberShipService.GetPlansForDropDownAsync(ct), "Id", "Name");
            ViewBag.Members = new SelectList(await _memberShipService.GetMembersForDropDownAsync(ct), "Id", "Name");

        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateMemberShipViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid)
            {
                await PopulateDropDownsAsync(ct);
                return View(model);
            }

            var result = await _memberShipService.CreateMembershipAsync(model, ct);

            if(result)
            {
                TempData["SuccessMessage"] = "Membership created successfully.";
                return RedirectToAction(nameof(Index));
            }
            else
            {  
                ModelState.AddModelError(string.Empty, "Can not Create this membership");
                await PopulateDropDownsAsync(ct);
                return View(model);
            }


        }

        public async Task<IActionResult> Cancel(int memberId , CancellationToken ct)
        {
            //Cancel??
            var result = await -_memberShipService.CancelMemberShipAsync(memberId, ct);

            if (result)
                TempData["SuccessMessage"] = "Membership canceled.";
            else
                TempData["ErrorMessage"] = "Can not cancel this membership.";

            return RedirectToAction(nameof(Index));
        }
    }
}
