using BarberBoss.Domain.Enums;

namespace BarberBoss.Domain.Repositories.Billings;

/// <summary>
/// Critérios da listagem de faturamentos. Os filtros são opcionais:
/// só entram na consulta os que vierem preenchidos.
/// </summary>
public class BillingFilter
{
  public long Id { get; set; }

  // Período (datas inclusivas)
  public DateOnly? StartDate { get; set; }
  public DateOnly? EndDate { get; set; }

  // Busca parcial por texto ("contém")
  public string? BarberName { get; set; }
  public string? ClientName { get; set; }
  public string? ServiceName { get; set; }

  public PaymentMethod? PaymentMethod { get; set; }
  public PaymentStatus? Status { get; set; }

  // Faixa de valor (inclusiva)
  public decimal? MinAmount { get; set; }
  public decimal? MaxAmount { get; set; }

  // Paginação: Page começa em 1
  public int Page { get; set; } = 1;
  public int PageSize { get; set; } = 10;

  // Ordenação padrão: mais recentes primeiro
  public BillingOrderBy OrderBy { get; set; } = BillingOrderBy.Date;
  public SortDirection Direction { get; set; } = SortDirection.Desc;
}
