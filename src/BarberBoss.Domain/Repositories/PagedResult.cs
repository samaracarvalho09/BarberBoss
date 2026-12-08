namespace BarberBoss.Domain.Repositories;

/// <summary>
/// Resultado de uma consulta paginada: os itens da página pedida
/// e o total de registros encontrados (usado para calcular o número de páginas).
/// </summary>
public class PagedResult<T>
{
  public List<T> Items { get; set; } = [];
  public int TotalItems { get; set; }
}
