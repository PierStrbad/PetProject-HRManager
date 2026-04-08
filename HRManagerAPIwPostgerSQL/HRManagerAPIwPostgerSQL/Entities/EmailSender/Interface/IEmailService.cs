using HRManagerAPIwPostgerSQL.Entities.EmailSender.Model;

namespace HRManagerAPIwPostgerSQL.Entities.EmailSender.Interface
{
    public interface IEmailService
    {
        bool SendEmail(Message message);
    }
}
