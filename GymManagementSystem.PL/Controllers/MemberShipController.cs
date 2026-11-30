using GymManagementSystem.BLL.Services.Members.Intefaces;
using GymManagementSystem.BLL.Services.MemberShips.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementSystem.PL.Controllers
{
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
    }
}
