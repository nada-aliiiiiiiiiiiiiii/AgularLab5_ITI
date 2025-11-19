using Autho_Email.Models;

namespace Autho_Email.Services
{
    public  interface IEmailService
    {
        void SendEmail(Message message);
    }
}
