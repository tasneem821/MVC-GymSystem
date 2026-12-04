namespace MVC_GymSystem.ViewModels.Plans
{
    public class PlanViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string Description { get; set; } = null!;
        public int DurationDays { get; set; }
        public Decimal Price { get; set; }
        public Boolean IsActive { get; set; }
    }
}
