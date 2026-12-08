using BarberBoss.Domain.Repositories;
using BarberBoss.Domain.Repositories.Billings;
using BarberBoss.Infrastructure.DataAccess;
using BarberBoss.Infrastructure.DataAccess.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace BarberBoss.Infrastructure;

/// <summary>
/// Registra no container de injeção de dependência tudo o que a camada
/// de Infrastructure oferece: o DbContext (MySQL) e os repositórios.
/// Chamado no Program.cs da API.
/// </summary>
public static class DependencyInjectionExtension
{
  public static void AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
  {
    AddDbContext(services, configuration);
    AddRepositories(services);
  }

  // Scoped: uma instância por requisição HTTP, compartilhando o mesmo DbContext.
  // A mesma classe BillingRepository atende às três interfaces de repositório.
  private static void AddRepositories(IServiceCollection services)
  {
    services.AddScoped<IUnitOfWork, UnitOfWork>();
    services.AddScoped<IBillingReadOnlyRepository, BillingRepository>();
    services.AddScoped<IBillingWriteOnlyRepository, BillingRepository>();
    services.AddScoped<IBillingUpdateOnlyRepository, BillingRepository>();
  }

  // Conexão com o MySQL usando a connection string "Connection" do appsettings.
  // AutoDetect consulta o servidor na inicialização para descobrir a versão do MySQL.
  private static void AddDbContext(IServiceCollection services, IConfiguration configuration)
  {
    var connectionString = configuration.GetConnectionString("Connection");

    var version = ServerVersion.AutoDetect(connectionString);
    var serverVersion = new MySqlServerVersion(version);

    services.AddDbContext<BarberBossDbContext>(config => config.UseMySql(connectionString, serverVersion));
  }
}
