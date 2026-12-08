using BarberBoss.Domain.Entities;
using BarberBoss.Domain.Enums;
using BarberBoss.Domain.Repositories;
using BarberBoss.Domain.Repositories.Billings;
using Microsoft.EntityFrameworkCore;

namespace BarberBoss.Infrastructure.DataAccess.Repositories;

/// <summary>
/// Acesso à tabela Billing via Entity Framework.
/// Implementa as três interfaces de repositório (leitura, escrita e atualização);
/// cada use case recebe só a interface de que precisa.
/// As escritas não salvam sozinhas: a gravação acontece no Commit do UnitOfWork.
/// </summary>
internal class BillingRepository
 : IBillingReadOnlyRepository, IBillingWriteOnlyRepository, IBillingUpdateOnlyRepository
{
    private readonly BarberBossDbContext _dbContext;

    public BillingRepository(BarberBossDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    // Marca o faturamento para inclusão; o Id é gerado pelo banco no Commit
    public async Task Add(Billing billing)
    {
        await _dbContext.Billing.AddAsync(billing);
    }

    // Marca o faturamento para exclusão; devolve false quando o id não existe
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

    // Todos os faturamentos; AsNoTracking deixa a leitura mais leve
    public async Task<List<Billing>> GetAll()
    {
        return await _dbContext.Billing.AsNoTracking().ToListAsync();
    }

    // Listagem com filtros, ordenação e paginação
    public async Task<PagedResult<Billing>> Filter(BillingFilter filter)
    {
        var query = ApplyFilters(_dbContext.Billing.AsNoTracking(), filter);

        // Total antes de paginar, para o cliente saber quantas páginas existem
        var totalItems = await query.CountAsync();

        // Paginação: pula as páginas anteriores e pega só a página pedida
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

    // GET por id: só leitura, sem rastreamento; devolve null quando não existe
    async Task<Billing?> IBillingReadOnlyRepository.GetById(long id)
    {
        return await _dbContext.Billing.AsNoTracking().FirstOrDefaultAsync(billing => billing.Id == id);
    }

    // Sem AsNoTracking: o EF precisa rastrear a entidade para salvar as alterações
    async Task<Billing?> IBillingUpdateOnlyRepository.GetById(long id)
    {
        return await _dbContext.Billing.FirstOrDefaultAsync(billing => billing.Id == id);
    }

    // Marca a entidade como alterada; a gravação acontece no Commit
    public void Update(Billing billing)
    {
        _dbContext.Billing.Update(billing);
    }

    // Faturamentos do mês inteiro da data informada (qualquer dia do mês serve),
    // ordenados por data e barbeiro. Usado nos relatórios em Excel e PDF.
    public async Task<List<Billing>> FilterByMonth(DateOnly date)
    {
        // Primeiro e último dia do mês
        var startDate = new DateOnly(year: date.Year, month: date.Month, day: 1);

        var daysInMonth = DateTime.DaysInMonth(year: date.Year, month: date.Month);
        var endDate = new DateOnly(year: date.Year, month: date.Month, day: daysInMonth);

        return await _dbContext
            .Billing
            .AsNoTracking()
            .Where(billing => billing.Date >= startDate && billing.Date <= endDate)
            .OrderBy(billing => billing.Date)
            .ThenBy(billing => billing.BarberName)
            .ToListAsync();
    }
}
