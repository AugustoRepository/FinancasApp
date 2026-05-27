using Microsoft.OpenApi;
using OpenAI.Chat;

namespace FinancasApp.AiAgent.Services
{
    public class AiAgenteServices
    {
        //injecao de dependencias
        private readonly ChatClient _chatClient;
        //IConfiguration sabe por padrao que que pode buscar a connections string 
        private readonly IConfiguration _configuration;

        public AiAgenteServices(IConfiguration configuration)
        {
            _configuration = configuration;
            _chatClient = new ChatClient(
                model: _configuration.GetSection("OpenAi:Model").Value!,
                apiKey: _configuration.GetSection("OpenAi:ApiKey").Value!

                );
        }

        public async Task<string> AskAsync(string input)
        {
            var path = Path.Combine(AppContext.BaseDirectory,
                _configuration.GetSection("OpenAi:Prompt").Value!);

            var prompt = await File.ReadAllTextAsync(path);

            var resposta = await _chatClient.CompleteChatAsync(
                    new SystemChatMessage(prompt),
                    new UserChatMessage(input)
                );

            return resposta.Value.Content[0].Text;
        }
    }
}
