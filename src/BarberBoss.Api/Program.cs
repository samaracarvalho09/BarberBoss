using BarberBoss.Api.Errors;
using BarberBoss.Infrastructure;
using BarberBoss.Application;

var builder = WebApplication.CreateBuilder(args);

// Tratamento de erros: todas as respostas de erro saem no formato { "errorMessages": [...] }
builder.Services.AddControllers().AddErrorHandling();

// Swagger: documentação e tela de testes dos endpoints
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Registra as dependências das outras camadas:
// Infrastructure (banco MySQL e repositórios) e Application (AutoMapper e use cases)
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddApplication();

var app = builder.Build();

// Primeiro middleware do pipeline, para capturar erros de todos os seguintes
app.UseErrorHandling();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();