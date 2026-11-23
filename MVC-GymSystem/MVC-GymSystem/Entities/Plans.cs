namespace MVC_GymSystem.Entities
{
    public class Plans:BaseEntity
    {
        public string Name { get; set; } = null!;
        public string Description { get; set; } = null!;
        public int DurationDays { get; set; }
        public Decimal Price { get; set; }
        public Boolean IsActive { get; set; }

        public ICollection<Membership> PlanSubscription { get; set; } = null!; 
    }
}
