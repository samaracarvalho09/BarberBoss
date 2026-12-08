namespace BarberBoss.Domain.Repositories;

/// <summary>
/// Unidade de trabalho: confirma no banco, de uma só vez,
/// todas as alterações feitas pelos repositórios na requisição.
/// </summary>
public interface IUnitOfWork
{
  Task Commit();
}
