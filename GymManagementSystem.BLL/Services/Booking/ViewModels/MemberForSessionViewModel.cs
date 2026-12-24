namespace GymManagementSystem.BLL.Services.Booking.ViewModels
{
    public class MemberForSessionViewModel
    {
        public int MemberId { get; set; }
        public string MemberName { get; set; } = default!;
        public string Email { get; set; } = default!;
        public string Phone { get; set; } = default!;
        public DateTime BookingDate { get; set; }
        public bool IsAttended { get; set; }
        public string? Photo { get; set; }
    }
}
