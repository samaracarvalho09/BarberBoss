using BarberBoss.Api.Errors;
using BarberBoss.Infrastructure;
using BarberBoss.Application;


var builder = WebApplication.CreateBuilder(args);

// Tratamento de erros: todas as respostas de erro saem no formato { "errorMessages": [...] }
builder.Services.AddControllers().AddErrorHandling();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Para ter acesso aos projetos de infrastructure e application
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddApplication();


var app = builder.Build();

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