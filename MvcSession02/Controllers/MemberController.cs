using GymManagmentSystemG01.Services.Classes;
using GymManagmentSystemG01.Services.Interfaces;
using GymManagmentSystemG01.ViewModels.Members;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.ValueGeneration.Internal;

namespace GymManagmentSystemG01.Controllers
{
    public class MemberController : Controller
    {
        private readonly IMemberService _memberService;
        public MemberController(IMemberService memberService)
        {
            _memberService = memberService;
        }
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var members = await _memberService.GetAllMemberAsync(ct)
            return View(member);
        }

        public async Task<IActionResult> Details(int id, CancellationToken ct)
        {
            var member = await _memberService.GetMemberDetailsAsync(id, ct);

            if (member is null)
            {
                TempData["ErrorMessage"] = "Member not found";
                return RedirectToAction(nameof(Index));
            }
            return View(member);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(CreateMemberViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid) return View(model);

            var result = await _memberService.CreateMemberAsync(model, ct);

            if (!result)
            {
                ModelState.AddModelError(string.Empty, "A member with this email or phone number exists or is not old Enough");
                return View(model);
            }

            TempData["SuccessMessage"] = "Member created successfully";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public astnc Task<IActionResult> Edit(int id, CancellationToken ct)
        {
            var member = await _memberService.GetMemberToUpdateAsyn(IDataTokensMetadata, ct);

            if (member is null)
            {
                TempData["ErrorMessage"] = "Member nit found";
                return RedirectToAction(nameofof(Index));
            }
            return View(member);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, UpdateMemberViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid) return View(model);


            var result = await _memberService.UpdateMemberDetailsAsync(id, model, ct);

            if (result)
            {
                ModelState.AddModelError(string.Empty, "No Changes were Saved ");
                return View(model);
            }

            TempData["ErrorMessage"] = "Member Updated Successfully.";

            return RedirectToAction(nameofof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            var member = await _memberservice.GetMemberDetailsAsync(id, ct);
           
            if(member is null)
            {
                TempData["ErrorMessage"] = "member not found";
                return RedirectToAction(nameof(Index));
            }
            return View(member);

        }

        [HttpPost]
        [ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken ct)
        {
            var result = await _memberService.RemoveMemberAsync(id, ct);
            if (result)
                TempDate["SuccessMessage"] = "Member Deleted Successfully.";
            else
                TempData["ErrorMessage"] = "Member can not be deleted.";
            return RedirectToAction(nameof(Index));
        }
    }

}
 