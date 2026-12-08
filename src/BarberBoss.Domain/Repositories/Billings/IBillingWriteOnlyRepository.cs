using BarberBoss.Domain.Entities;

namespace BarberBoss.Domain.Repositories.Billings;

/// <summary>Operações de escrita: incluir e excluir faturamentos.</summary>
public interface IBillingWriteOnlyRepository
{
    // Adiciona o faturamento; a gravação acontece no Commit do UnitOfWork
    Task Add(Billing billing);

    // Remove o faturamento; devolve false quando o id não existe
    Task<bool> Delete(long id);
}
