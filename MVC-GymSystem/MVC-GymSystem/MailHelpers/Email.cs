namespace MVC_GymSystem.MailHelpers
{
    public class Email
    {
        public string To { get; set; } = null!;
        public string From { get; set; } = null!;
        public string Body { get; set; } = null!;
        public string Subject { get; set; } = null!;
    }
}
