using System.ComponentModel.DataAnnotations.Schema;

namespace MVC_GymSystem.Entities
{
    public class Membership:BaseEntity
    {
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public Member Member { get; set; } = null!;
        public int MemberId { get; set; }
        public Plans Plan { get; set; } = null!;
        public int PlanId { get; set; }
        [NotMapped]
        public string Status => StartDate > DateTime.Now ? "UpComing" :
            EndDate > DateTime.Now ? "Active" : "Expired";
    }
}
