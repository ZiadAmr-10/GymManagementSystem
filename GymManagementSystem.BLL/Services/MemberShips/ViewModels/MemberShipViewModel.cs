
namespace GymManagementSystem.BLL.Services.MemberShips.ViewModels
{
    public class MemberShipViewModel
    {
        public int MemberId { get; set; }
        public int PlanId { get; set; }
        public string PlanName { get; set; } = default!;
        public string MemberName { get; set; } = default!;
        public string MemberEmail { get; set; } = default!;
        public string MemberPhone { get; set; } = default!;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string Status => EndDate > DateTime.Now && StartDate <= DateTime.Now ? "Active" :"Expired";
        public int RemainingDays => Status == "Active" ? (EndDate.Date - DateTime.Today).Days : 0;
    }
}
