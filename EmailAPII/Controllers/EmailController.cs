using EmailAPII.Interfaces;
using EmailAPII.Models;
using EmailAPII.Controllers;
using Microsoft.AspNetCore.Mvc;

namespace EmailAPII.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmailController : ControllerBase
    {
        //criar a injeção de Dependencia do EmailService
        private readonly IEmailService _emailService;

        //para cada classe injetada, precisa ter propriedade e um parametro
        public EmailController(IEmailService emailService)
        {
            _emailService = emailService;
        }


        [HttpPost]
        public ActionResult Post([FromBody] EmailDTO email)
        {
            if (email == null)
            {
                return BadRequest("Objeto E-mail é obrigatório!");
            }

            if (string.IsNullOrEmpty(email.NomeRemetente))
            {
                return BadRequest("Nome do Remetente é obrigatório");
            }
            if (string.IsNullOrEmpty(email.EmailRemetente))
            {
                return BadRequest("E-mail do Remetente é obrigatório");
            }
            if (string.IsNullOrEmpty(email.Assunto))
            {
                return BadRequest("Assunto é obrigatório");
            }
            if (string.IsNullOrEmpty(email.Mensagem))
            {
                return BadRequest("Mensagem é obrigatório");
            }

            //instanciar Email Service
            //EmailService emailService = new EmailService();
            //emailService.Enviar(email);
            /*
             Email Services injetado (Injeção de dependencia)
             */

            _emailService.Enviar(email);
            return Ok("E-mail enviado com sucesso!");
        }
    }
}
