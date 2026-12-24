using GymManagementSystem.BLL.Services.Booking.Interfaces;
using GymManagementSystem.BLL.Services.Booking.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GymManagementSystem.PL.Controllers
{
    [Authorize]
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

        [HttpGet]
        public async Task<IActionResult> CreateBooking(int sessionId)
        {
            var result = await _bookingService.GetMembersForBookingDropdownAsync(sessionId);

            if (!result.Success)
            {
                TempData["ErrorMessage"] = result.Error;
                return RedirectToAction(nameof(Index));
            }

            var model = new CreateBookingViewModel
            {
                SessionId = sessionId
            };

            ViewBag.Members = new SelectList(result.Value, "Id", "Name");

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> CreateBooking(CreateBookingViewModel model)
        {
            var result = await _bookingService.CreateBookingAsync(model);

            if (!result.Success)
            {
                TempData["ErrorMessage"] = result.Error;
                return RedirectToAction(nameof(CreateBooking), new { sessionId = model.SessionId });
            }

            TempData["SuccessMessage"] = "Booking Created Successfully";
            return RedirectToAction(nameof(ViewMembers), new
            {
                sessionId = model.SessionId,
                status = "Upcoming"
            });
        }

        [HttpGet]
        public IActionResult CancelBooking(int sessionId, int memberId)
        {
            ViewBag.SessionId = sessionId;
            ViewBag.MemberId = memberId;

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> ConfirmCancelBooking(int sessionId, int memberId)
        {
            var result = await _bookingService.CancelBookingAsync(sessionId, memberId);

            if (!result.Success)
            {
                TempData["ErrorMessage"] = result.Error;

                return RedirectToAction(nameof(ViewMembers), new
                {
                    sessionId,
                    status = "Upcoming"
                });
            }

            TempData["SuccessMessage"] = "Booking Cancelled Successfully";

            return RedirectToAction(nameof(ViewMembers), new
            {
                sessionId,
                status = "Upcoming"
            });
        }
        [HttpPost]
        public async Task<IActionResult> MarkAttendance(int sessionId, int memberId)
        {
            var result = await _bookingService.MarkAttendanceAsync(memberId, sessionId);

            if (!result.Success)
                TempData["ErrorMessage"] = result.Error;
            else
                TempData["SuccessMessage"] = "Attendance Marked Successfully";

            return RedirectToAction(nameof(ViewMembers), new
            {
                sessionId,
                status = "Completed"
            });
        }
    }
}
