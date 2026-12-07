using GymManagementSystem.BLL.Services.Booking.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementSystem.PL.Controllers
{
    public class BookingController : Controller
    {
        private readonly IBookingService _bookingService;

        public BookingController(IBookingService bookingService)
        {
            _bookingService = bookingService;
        }

        public async Task<IActionResult> Index()
        {
            var result = await _bookingService.GetAllSessionsAsync();
            return View(result.Value);
        }
        public async Task<IActionResult> ViewMembers(int sessionId, string status)
        {
            var result = await _bookingService.GetSessionMembersAsync(sessionId);
            if (!result.Success)
            {
                TempData["ErrorMessage"] = result.Error;
                return RedirectToAction(nameof(Index));
            }

            ViewBag.SessionStatus = status;

            return View(result.Value);
        }
    }
}
