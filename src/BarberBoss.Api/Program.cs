using BarberBoss.Api.Filters;
using BarberBoss.Infrastructure;
using BarberBoss.Application;


var builder = WebApplication.CreateBuilder(args);

// O ExceptionFilter transforma as exceções do projeto em respostas 400, 404 ou 500
builder.Services.AddControllers(options => options.Filters.Add<ExceptionFilter>());

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Para ter acesso aos projetos de infrastructure e application
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddApplication();


var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();