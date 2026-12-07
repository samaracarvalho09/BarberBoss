using BarberBoss.Domain.Entities;
using BarberBoss.Domain.Enums;
using BarberBoss.Domain.Repositories;
using BarberBoss.Domain.Repositories.Billings;
using Microsoft.EntityFrameworkCore;

namespace BarberBoss.Infrastructure.DataAccess.Repositories;

internal class BillingRepository
 : IBillingReadOnlyRepository, IBillingWriteOnlyRepository
// IBillingUpdateOnlyRepository
{
    private readonly BarberBossDbContext _dbContext;
    
    public BillingRepository(BarberBossDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task Add(Billing billing)
    {
        await _dbContext.Billing.AddAsync(billing);
    }

    public async Task<bool> Delete(long id)
    {
        var result = await _dbContext.Billing.FirstOrDefaultAsync(billing => billing.Id == id);
        if (result is null)
        {
            return false;
        }

        _dbContext.Billing.Remove(result); 

        return true;
    }

    // A correção direta do seu erro está aqui: agora retorna List<Billing>
    public async Task<List<Billing>> GetAll()
    {
        return await _dbContext.Billing.AsNoTracking().ToListAsync();
    }

    public async Task<PagedResult<Billing>> Filter(BillingFilter filter)
    {
        var query = ApplyFilters(_dbContext.Billing.AsNoTracking(), filter);

        // Total antes de paginar, para o cliente saber quantas páginas existem
        var totalItems = await query.CountAsync();

        // Paginação
        var items = await ApplyOrdering(query, filter)
            .Skip((filter.Page - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToListAsync();

        return new PagedResult<Billing>
        {
            Items = items,
            TotalItems = totalItems
        };
    }

    // Filtros: cada um só entra na consulta se foi informado
    private static IQueryable<Billing> ApplyFilters(IQueryable<Billing> query, BillingFilter filter)
    {
        return query
            .WhereIf(filter.StartDate.HasValue, billing => billing.Date >= filter.StartDate!.Value)
            .WhereIf(filter.EndDate.HasValue, billing => billing.Date <= filter.EndDate!.Value)
            .WhereIf(!string.IsNullOrWhiteSpace(filter.BarberName), billing => billing.BarberName.Contains(filter.BarberName!))
            .WhereIf(!string.IsNullOrWhiteSpace(filter.ClientName), billing => billing.ClientName != null && billing.ClientName.Contains(filter.ClientName!))
            .WhereIf(!string.IsNullOrWhiteSpace(filter.ServiceName), billing => billing.ServiceName.Contains(filter.ServiceName!))
            .WhereIf(filter.PaymentMethod.HasValue, billing => billing.PaymentMethod == filter.PaymentMethod!.Value)
            .WhereIf(filter.Status.HasValue, billing => billing.Status == filter.Status!.Value)
            .WhereIf(filter.MinAmount.HasValue, billing => billing.Amount >= filter.MinAmount!.Value)
            .WhereIf(filter.MaxAmount.HasValue, billing => billing.Amount <= filter.MaxAmount!.Value);
    }

    // Ordenação (o Id desempata, para a paginação não repetir nem pular registros)
    private static IQueryable<Billing> ApplyOrdering(IQueryable<Billing> query, BillingFilter filter)
    {
        var descending = filter.Direction == SortDirection.Desc;

        var ordered = filter.OrderBy switch
        {
            BillingOrderBy.Amount => query.OrderByDirection(b => b.Amount, descending),
            BillingOrderBy.BarberName => query.OrderByDirection(b => b.BarberName, descending),
            BillingOrderBy.ServiceName => query.OrderByDirection(b => b.ServiceName, descending),
            BillingOrderBy.CreatedAt => query.OrderByDirection(b => b.CreatedAt, descending),
            _ => query.OrderByDirection(b => b.Date, descending),
        };

        return descending
            ? ordered.ThenByDescending(b => b.Id)
            : ordered.ThenBy(b => b.Id);
    }

    // Corrigido para retornar Billing?
    async Task<Billing?> IBillingReadOnlyRepository.GetById(long id)
    {
        return await _dbContext.Billing.AsNoTracking().FirstOrDefaultAsync(billing => billing.Id == id);
    }

    /* Comentado temporariamente até você implementar as outras interfaces
    async Task<Billing?> IBillingUpdateOnlyRepository.GetById(long id)
    {
        return await _dbContext.Billing.FirstOrDefaultAsync(billing => billing.Id == id);
    }

    public void Update(Billing billing)
    {
        _dbContext.Billing.Update(billing);
    }
    */

public async Task<List<Billing>> FilterByMonth(DateOnly date)
{
    // Criando o primeiro dia do mês como DateOnly
    var startDate = new DateOnly(year: date.Year, month: date.Month, day: 1);
    
    // Descobrindo o último dia do mês e criando a data final como DateOnly
    var daysInMonth = DateTime.DaysInMonth(year: date.Year, month: date.Month);
    var endDate = new DateOnly(year: date.Year, month: date.Month, day: daysInMonth);

    return await _dbContext
        .Billing 
        .AsNoTracking()
        .Where(billing => billing.Date >= startDate && billing.Date <= endDate)
        .OrderBy(billing => billing.Date)
        .ThenBy(billing => billing.BarberName) // Se a entidade usar "ServiceName", altere aqui
        .ToListAsync();
}
}