using MVC_GymSystem.Entities.Enums;

namespace MVC_GymSystem.Entities
{
    public class Trainer:GymUser
    {
        public DateTime HiredDate { get; set; }
        public Specialties Specialties { get; set; }
        public ICollection<Session> Session { get; set; } = null!;
    }
}
