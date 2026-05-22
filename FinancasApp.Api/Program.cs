using FinancasApp.Api.Components;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddOpenApi();

//Configurar o SWAGGER

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddScoped<RabbitMQPublisher>();


var app = builder.Build();



if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}


//swagger
app.UseSwagger();
app.UseSwaggerUI();

app.UseAuthorization();

app.MapControllers();

app.Run();
