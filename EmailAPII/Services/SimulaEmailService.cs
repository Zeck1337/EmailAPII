using EmailAPII.Interfaces;
using EmailAPII.Models;

namespace EmailAPII.Services
{
    public class SimulaEmailService : IEmailService
    {
        public void Enviar(EmailDTO email)
        {
            Console.Write("Email do Daniel enviado com sucesso.");
        }
    }
}
