using FinancasApp.AiAgent.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using QuestPDF.Fluent;
using QuestPDF.Helpers;

namespace FinancasApp.AiAgent.Controllers
{
    [Route("api/v1/agent")]
    [ApiController]
    public class AgenteController : ControllerBase
    {
        private readonly AiAgenteServices _aiAgenteServices;

        public AgenteController(AiAgenteServices aiAgenteServices)
        {
            _aiAgenteServices = aiAgenteServices;
        }

        [HttpPost("ask")]
        public async Task<IActionResult> PostAsync([FromBody] AskRequest request)
        {
            var response = await _aiAgenteServices.AskAsync(request.input);
            try
            {
                //Gerando um arquivo PDF para download
                var pdf = Document.Create(container =>
                {
                    container.Page(page =>
                    {
                        page.Size(PageSizes.A4); //Definindo o tamanho da página
                        page.Margin(40); //Definindo a margem

                        page.Header() //Definindo o cabeçalho do PDF
                            .Text("Relatório de resumo financeiro - Agente de IA.")
                            .FontSize(24)
                            .Bold();

                        page.Content() //Definindo o conteúdo do PDF
                            .PaddingTop(20)
                            .Text(response) //Adicionando o conteúdo do PDF
                            .FontSize(12);

                        page.Footer()
                            .AlignCenter()
                            .Text(text =>
                            {
                                text.Span("Página ");
                                text.CurrentPageNumber();
                                text.Span(" de ");
                                text.TotalPages();
                            });
                    });
                }).GeneratePdf(); //Gerando o PDF

                return File(
                       fileContents: pdf, //Conteúdo do arquivo PDF
                       contentType: "application/pdf", //Tipo de conteúdo do arquivo
                       fileDownloadName: $"relatorio_resumo_financeiro_{DateTime.Now:yyyyMMdd_HHmmss}.pdf" //Nome do arquivo
                   );
            }
            catch (Exception e)
            {
                return StatusCode(500, new {e.Message});                
            }

        }
    }

    public record AskRequest
    (
        string input
    );
}
