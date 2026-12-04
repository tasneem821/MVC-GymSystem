namespace MVC_GymSystem.Entities
{
    public class Member:GymUser
    {
        //public string Photo { get; set; } = null!;
        public ICollection<Membership> MemberSubscription { get; set; } = null!;

    }
}
