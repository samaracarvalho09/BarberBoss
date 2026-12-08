using BarberBoss.Domain.Entities;
using BarberBoss.Domain.Repositories;
using BarberBoss.Domain.Repositories.Billings;

namespace BarberBoss.Application.Tests.Fakes;

// Repositório em memória: faz o papel do MySQL nos testes.
// Também conta as chamadas, para os testes conferirem o que o caso de uso fez.
public class FakeBillingRepository :
    IBillingReadOnlyRepository,
    IBillingWriteOnlyRepository,
    IBillingUpdateOnlyRepository,
    IUnitOfWork
{
    public List<Billing> Items { get; } = [];

    public int CommitCount { get; private set; }
    public int GetByIdCount { get; private set; }
    public int UpdateCount { get; private set; }
    public BillingFilter? LastFilter { get; private set; }

    public FakeBillingRepository(params Billing[] billings)
    {
        Items.AddRange(billings);
    }

    public Task<List<Billing>> GetAll() => Task.FromResult(Items.ToList());

    public Task<PagedResult<Billing>> Filter(BillingFilter filter)
    {
        LastFilter = filter;

        var page = Items
            .Skip((filter.Page - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToList();

        return Task.FromResult(new PagedResult<Billing> { Items = page, TotalItems = Items.Count });
    }

    // Serve tanto ao IBillingReadOnlyRepository quanto ao IBillingUpdateOnlyRepository
    public Task<Billing?> GetById(long id)
    {
        GetByIdCount++;
        return Task.FromResult(Items.FirstOrDefault(billing => billing.Id == id));
    }

    public Task<List<Billing>> FilterByMonth(DateOnly date) =>
        Task.FromResult(Items
            .Where(billing => billing.Date.Year == date.Year && billing.Date.Month == date.Month)
            .OrderBy(billing => billing.Date)
            .ToList());

    public Task Add(Billing billing)
    {
        billing.Id = Items.Count == 0 ? 1 : Items.Max(item => item.Id) + 1;
        Items.Add(billing);
        return Task.CompletedTask;
    }

    public Task<bool> Delete(long id) =>
        Task.FromResult(Items.RemoveAll(billing => billing.Id == id) > 0);

    public void Update(Billing billing) => UpdateCount++;

    public Task Commit()
    {
        CommitCount++;
        return Task.CompletedTask;
    }
}
