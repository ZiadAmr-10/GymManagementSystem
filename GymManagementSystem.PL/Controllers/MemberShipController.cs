using GymManagementSystem.BLL.Common;
using GymManagementSystem.BLL.Services.Members.Intefaces;
using GymManagementSystem.BLL.Services.MemberShips.Interfaces;
using GymManagementSystem.BLL.Services.MemberShips.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GymManagementSystem.PL.Controllers
{
    [Authorize]
    public class MemberShipController : Controller
    {
        private readonly IMemberShipService _memberShipService;

        public MemberShipController(IMemberShipService memberShipService)
        {
            _memberShipService = memberShipService;
        }

        public async Task<IActionResult> Index(CancellationToken cancellationToken)
        {
            var result =await _memberShipService.GetAllMembershipAsync(cancellationToken);

            return View(result.Success ? result.Value : null);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await PopulateDropDownAsync();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateMemberShipViewModel model,CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
            {
                await PopulateDropDownAsync();
                return View(model);
            }

            var result = await _memberShipService.CreateMemberShipAsync(model, cancellationToken);

            if (result.Success)
            {
                TempData["SuccessMessage"] = "Membership Created Successfully";
                return RedirectToAction(nameof(Index));
            }

            TempData["ErrorMessage"] = result.Error ?? "Something went wrong";

            await PopulateDropDownAsync();
            return View(model);
        }

        [HttpGet]
        public IActionResult Cancel(int memberId)
        {
            return View(memberId);
        }
        [HttpPost]
        public async Task<IActionResult> Cancel(int memberId, CancellationToken cancellationToken)
        {
            var result = await _memberShipService.CancelMemberShipAsync(memberId, cancellationToken);

            if (result.Success)
                TempData["SuccessMessage"] = "Membership Cancelled Successfully";
            else
                TempData["ErrorMessage"] = result.Error ?? "Something went wrong";

            return RedirectToAction(nameof(Index));
        }





        private async Task PopulateDropDownAsync()
        {
            var membersResult = await _memberShipService.GetMembersForSelectAsync();
            var plansResult = await _memberShipService.GetPlansForSelectAsync();

            ViewBag.Members = new SelectList(membersResult.Value ?? Enumerable.Empty<MemberSelectViewModel>(),"Id","Name");

            ViewBag.Plans = new SelectList(plansResult.Value ?? Enumerable.Empty<PlanSelectViewModel>(),"Id","Name");
        }
    }
}
