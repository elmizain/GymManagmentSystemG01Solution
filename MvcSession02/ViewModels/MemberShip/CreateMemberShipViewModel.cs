using System.ComponentModel.DataAnnotations;

namespace GymManagmentSystemG01.ViewModels.MemberShip
{
    public class CreateMemberShipViewModel
    {
        [Range(1, int.MaxValue, ErrorMessage = "Please choose a plan")]
        [Display(Name = "plan")]
        public int PlanId { get; set; }

        [Range(1, int.MinValue, ErrorMessage = "Please choose a member")]
        [Display(Name = "member")]
        public int MemberId { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "start Date")]
        public DateTime StartDate { get; set; }
    }
}
