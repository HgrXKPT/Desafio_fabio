using Desafio.IoC;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddInfra(builder.Configuration);
builder.Services.AddApplication();
builder.Services.AddOpenApi();

var app = builder.Build();
app.Run();
