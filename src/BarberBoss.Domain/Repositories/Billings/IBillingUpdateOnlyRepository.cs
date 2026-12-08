using BarberBoss.Domain.Entities;

namespace BarberBoss.Domain.Repositories.Billings;

/// <summary>Operações usadas na atualização (PUT) de um faturamento.</summary>
public interface IBillingUpdateOnlyRepository
{
    // Busca a entidade rastreada pelo EF, para que as alterações sejam salvas
    Task<Billing?> GetById(long id);

    // Marca a entidade como alterada; a gravação acontece no Commit do UnitOfWork
    void Update(Billing billing);
}
