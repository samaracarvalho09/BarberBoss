using BarberBoss.Domain.Repositories;

namespace BarberBoss.Infrastructure.DataAccess;

/// <summary>
/// Grava no banco as alterações pendentes do DbContext (Add, Update, Remove).
/// Os repositórios só preparam as mudanças; nada é salvo até o Commit.
/// </summary>
internal class UnitOfWork : IUnitOfWork
{
  private readonly BarberBossDbContext _dbContext;

  public UnitOfWork(BarberBossDbContext dbContext)
  {
    _dbContext = dbContext;
  }

  public async Task Commit() => await _dbContext.SaveChangesAsync();
}
