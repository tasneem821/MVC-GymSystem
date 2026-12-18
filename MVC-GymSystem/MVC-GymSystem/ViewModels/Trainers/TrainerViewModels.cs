namespace MVC_GymSystem.ViewModels.Trainers
{
    public class TrainerViewModels
    {
        public int Id { get; set; }
        public string Name { get; set; } = default!;
        public string Email { get; set; } = default!;
        public string Phone { get; set; } = default!;
        public string Gender { get; set; } = default!;
        public string Specialties { get; set; } = default!;
        public string HiredDate { get; set; } = default!;
        public string Address { get; set; } = default!;
    }
}
