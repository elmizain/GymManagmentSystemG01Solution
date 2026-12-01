namespace GymManagmentSystemG01.ViewModels.Plans
{
    public class PlanViewModel
    {
        public int id { get; set; }
        public String Name { get; set; } = default!;
        public String Description { get; set; } = default!;
        public int DurationDays { get; set; }
        public decimal price { get; set; }
        public bool IsActive { get; set; }
    }
}
