using EmailAPII.Models;
using EmailAPII.Services;

namespace EmailAPII.Interfaces
{
    public interface IEmailService
    {
   
        public void Enviar(EmailDTO email)
        {
            // Implementar a lógica de envio de e-mail aqui
            // Por exemplo, usando SmtpClient ou outra biblioteca de envio de e-mails
            throw new NotImplementedException("Método Enviar não implementado ainda.");
        }


    }
}
