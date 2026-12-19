using MVC_GymSystem.MailHelpers;

namespace MVC_GymSystem.Services.Interfaces
{
    public interface IMailServices
    {
        public Task SendEmail(Email email);
    }
}
