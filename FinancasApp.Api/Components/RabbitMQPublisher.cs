using RabbitMQ.Client;
using System.Text;

namespace FinancasApp.Api.Components
{
    public class RabbitMQPublisher(IConfiguration config)
    {
        public async Task SendAsync(string message)
        {
            //Criar a conexão com o RabbitMQ
            var facoty = new ConnectionFactory
            {
                HostName = config.GetSection("RabbitMQ:Host").Value!,
                Port = int.Parse(config.GetSection("RabbitMQ:Port").Value!),
                UserName = config.GetSection("RabbitMQ:User").Value!,
                Password = config.GetSection("RabbitMQ:Pass").Value!
            };

            //realizando a conexao com o servidor 
            await using var connection = await facoty.CreateConnectionAsync();
            await using var channel = await connection.CreateChannelAsync();

            //criando a fila
            await channel.QueueDeclareAsync(
                queue:config.GetSection("RabbitMQ:Queue").Value!,
                durable:true,
                exclusive:false,
                autoDelete:false,
                arguments:null
            );

            var body = Encoding.UTF8.GetBytes(message);

            await channel.BasicPublishAsync(
                exchange:"",
                routingKey: config.GetSection("RabbitMQ:Queue").Value!,
                body:body
                );

        }
    }
}
