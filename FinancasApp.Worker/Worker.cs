using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Diagnostics;
using System.Text;

namespace FinancasApp.Worker
{
    public class Worker(ILogger<Worker> logger, IConfiguration configuration) : BackgroundService
    {
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            //Criar a conexão com o RabbitMQ
            var facoty = new ConnectionFactory
            {
                HostName = configuration.GetSection("RabbitMQ:Host").Value!,
                Port = int.Parse(configuration.GetSection("RabbitMQ:Port").Value!),
                UserName = configuration.GetSection("RabbitMQ:User").Value!,
                Password = configuration.GetSection("RabbitMQ:Pass").Value!
            };

            //realizando a conexao com o servidor 
            await using var connection = await facoty.CreateConnectionAsync();
            await using var channel = await connection.CreateChannelAsync();

            //criando a fila
            await channel.QueueDeclareAsync(
                queue: configuration.GetSection("RabbitMQ:Queue").Value!,
                durable: true,
                exclusive: false,
                autoDelete: false,
                arguments: null
            );

            var consumer = new AsyncEventingBasicConsumer(channel);

            consumer.ReceivedAsync += async (model, ea) =>
            {
                try
                {
                    //capturando a mensagem contida na fila

                    var message = Encoding.UTF8.GetString(ea.Body.ToArray());

                    Debug.WriteLine("\nMensagem lida com sucesso:" + message);
                }
                catch (Exception e)
                {
                    Debug.WriteLine("\nErro: " + e.Message);                    
                }
            };

            await channel.BasicConsumeAsync(
                    queue:configuration.GetSection("RabbitMQ:Queue").Value!,
                    autoAck: true,
                    consumer:consumer
            );

            await Task.Delay(Timeout.Infinite);
        }
    }
}
