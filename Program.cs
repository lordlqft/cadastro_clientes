using ClienteApi.Data;
using ClienteApi.Repositories;
using ClienteApi.Services;

WebApplicationBuilder builder =
    WebApplication.CreateBuilder(args);

// Habilita o uso de Controllers.
builder.Services.AddControllers();

// Registra a classe de conexão para que o ASP.NET Core
// possa fornecê-la ao ConexaoController.
builder.Services.AddSingleton<ConexaoBanco>();

builder.Services.AddSingleton<ConexaoBanco>();
builder.Services.AddScoped<ClienteRepository>();
builder.Services.AddScoped<ClienteService>();

WebApplication app = builder.Build();

// Disponibiliza as rotas declaradas nos Controllers.
app.MapControllers();

Console.WriteLine("Listar clientes: http://localhost:5149/api/clientes");
Console.WriteLine("Host: http://localhost:5149");
// Inicia a aplicação.
app.Run();

