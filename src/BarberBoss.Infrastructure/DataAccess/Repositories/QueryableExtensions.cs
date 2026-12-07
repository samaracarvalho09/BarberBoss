using System.Linq.Expressions;

namespace BarberBoss.Infrastructure.DataAccess.Repositories;

internal static class QueryableExtensions
{
    // Aplica o filtro somente quando a condição for verdadeira
    public static IQueryable<T> WhereIf<T>(
        this IQueryable<T> query,
        bool condition,
        Expression<Func<T, bool>> predicate)
    {
        return condition ? query.Where(predicate) : query;
    }

    // Ordena de forma crescente ou decrescente conforme o parâmetro
    public static IOrderedQueryable<T> OrderByDirection<T, TKey>(
        this IQueryable<T> query,
        Expression<Func<T, TKey>> keySelector,
        bool descending)
    {
        return descending ? query.OrderByDescending(keySelector) : query.OrderBy(keySelector);
    }
}
