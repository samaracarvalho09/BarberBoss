using BarberBoss.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace BarberBoss.Infrastructure.DataAccess;

/// <summary>
/// Contexto do Entity Framework: a ponte entre as entidades do Domain e o MySQL.
/// É internal: fora da Infrastructure, o banco só é acessado pelos repositórios.
/// </summary>
internal class BarberBossDbContext : DbContext
{
  public BarberBossDbContext(DbContextOptions options) : base (options) {}

  // Tabela "Billing" (entidade de BarberBoss.Domain.Entities)
  public DbSet<Billing> Billing { get; set; }
}
