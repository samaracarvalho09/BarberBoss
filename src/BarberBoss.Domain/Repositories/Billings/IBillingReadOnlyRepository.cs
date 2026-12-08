using BarberBoss.Domain.Entities;

namespace BarberBoss.Domain.Repositories.Billings;

/// <summary>Consultas de faturamento (somente leitura, sem rastreamento do EF).</summary>
public interface IBillingReadOnlyRepository
{
    // Todos os faturamentos, sem filtro
    Task<List<Billing>> GetAll();

    // Listagem com filtros, ordenação e paginação
    Task<PagedResult<Billing>> Filter(BillingFilter filter);

    // Um faturamento pelo id; null quando não existe
    Task<Billing?> GetById(long id);

    // Faturamentos do mês da data informada (usado nos relatórios)
    Task<List<Billing>> FilterByMonth(DateOnly date);
}
