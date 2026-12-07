using BarberBoss.Domain.Entities;

namespace BarberBoss.Domain.Repositories.Billings;
public interface IBillingReadOnlyRepository
{
    Task<List<Billing>> GetAll();
    Task<PagedResult<Billing>> Filter(BillingFilter filter);
    Task<Billing?> GetById(long id);
    Task<List<Billing>> FilterByMonth(DateOnly date);
}
