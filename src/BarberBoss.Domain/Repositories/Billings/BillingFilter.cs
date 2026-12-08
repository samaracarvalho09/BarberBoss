using BarberBoss.Domain.Enums;

namespace BarberBoss.Domain.Repositories.Billings;

public class BillingFilter
{
   public long Id { get; set; }

  public DateOnly? StartDate { get; set; }
  public DateOnly? EndDate { get; set; }
  public string? BarberName { get; set; }
  public string? ClientName { get; set; }
  public string? ServiceName { get; set; }
  public PaymentMethod? PaymentMethod { get; set; }
  public PaymentStatus? Status { get; set; }
  public decimal? MinAmount { get; set; }
  public decimal? MaxAmount { get; set; }

  public int Page { get; set; } = 1;
  public int PageSize { get; set; } = 10;

  public BillingOrderBy OrderBy { get; set; } = BillingOrderBy.Date;
  public SortDirection Direction { get; set; } = SortDirection.Desc;
}
