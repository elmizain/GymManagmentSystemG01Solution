using GymManagmentSystemG01.MailHelpers;

namespace GymManagmentSystemG01.Services.Interfaces
{
    public interface IMailService
    {
        Task SendEmail(Email email);
    }
}
