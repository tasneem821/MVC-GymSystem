namespace MVC_GymSystem.ViewModels.Trainers
{
    public class TrainerDetailsViewModel : TrainerViewModels
    {
        public string DateOfBirth { get; set; } = default!;
        public string Address { get; set; } = default!;
        public int UpcomingSessionsCount { get; set; }
    }
}
