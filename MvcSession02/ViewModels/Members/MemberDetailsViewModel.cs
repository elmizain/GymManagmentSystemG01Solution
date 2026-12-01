namespace GymManagmentSystemG01.ViewModels.Members
{
    public class MemberDetailsViewModel:MemberViewModel
    {
        public String DateOfBirth { get; set; } = dafault!;
        public String Address { get; set; } = dafault!;
        public String? PlanName { get; set; }
        public String? MemberShipStatus { get; set; }
        public String? MemberShipStartData { get; set; }
        public String? MemberShipEndData { get; set; }




    }
}
