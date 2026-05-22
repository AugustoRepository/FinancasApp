using FinancasApp.Api.Components;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace FinancasApp.Api.Controllers
{
    [Route("api/v1/contas")]
    [ApiController]
    public class ContasController : ControllerBase
    {

        private readonly RabbitMQPublisher _rabbitMQPublisher;

        public ContasController(RabbitMQPublisher rabbitMQPublisher)
        {
            _rabbitMQPublisher = rabbitMQPublisher;
        }

        [HttpPost("criar")]
        public async Task<IActionResult> CriarAsync()
        {
            return Ok();
        }

        [HttpPut("alterar")]       
        public IActionResult Alterar()
        {
            return Ok();
        }

        [HttpDelete("excluir")]
        public IActionResult Excluir()
        {
            return Ok();
        }

        [HttpGet("obter")]
        public IActionResult Obter()
        {
            return Ok();
        }

        [HttpPost("gerar-relatorio")]
        public async Task<IActionResult> GerarRelatorio()
        {
            await _rabbitMQPublisher.SendAsync("Hello World gravado em: " + DateTime.Now);
            return Ok();
        }
    }
}
