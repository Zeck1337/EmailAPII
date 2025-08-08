using EmailAPII.Models;
using System.Net;
using System.Net.Mail;
using EmailAPII.Interfaces;
using Microsoft.Extensions.Configuration;


namespace EmailAPII.Services
{
    public class EmailService : IEmailService
    {
        public class EmailServices : IEmailService
        {
            private readonly IConfiguration _configuration;

            public EmailServices(IConfiguration configuration)
            {
                _configuration = configuration;
            }


            public void Enviar(EmailDTO email)
            {
                //cria o email
                MailMessage message = new MailMessage();

                //remetente
                message.From = new MailAddress(email.EmailRemetente, email.NomeRemetente);
                //destinatário
                message.To.Add(new MailAddress("profronicosta@gmail.com", "profronicosta"));
                //assunto
                message.Subject = email.Assunto;
                //corpo do e-mail
                message.Body = email.Mensagem;

                //configurar o SMTPClient
                SmtpClient smtp = new SmtpClient();

                //dados do servidor (gmail)
                smtp.Host = _configuration["EmailSetting:SmtpHost"];
                smtp.Port = Convert.ToInt32(_configuration["EmailSetting:SmtpPort"]);
                smtp.EnableSsl = true;
                smtp.UseDefaultCredentials = false;
                smtp.Credentials = new NetworkCredential(
                    _configuration["EmailSetting:EmailUser"],
                    _configuration["EmailSetting:EmailPassword"]
                );

                //envia o e-mail
                try
                {
                    smtp.Send(message);
                }
                catch (Exception ex)
                {
                    throw new Exception("Erro ao enviar e-mail! " + ex.Message);
                }
            }
        }
    }
}

