namespace GymManagmentSystemG01.ViewModels.MemberShip
{
    public class MemberShipViewModel
    {
        public int MemberId { get; set; }
        public String MemberName { get; set; } = default!;
        public String PlanName { get; set; } = default!;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public String Status { get; set; } = default!;
        public int RemainingDays => Math.Max(0, (int)Math.Ceiling((EndDate - DateTime.Now).TotalDays));
    }
}
