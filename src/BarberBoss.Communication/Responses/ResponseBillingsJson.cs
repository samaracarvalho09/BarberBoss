namespace BarberBoss.Communication.Responses;

/// <summary>Página da listagem de faturamentos (GET api/Billing).</summary>
public class ResponseBillingsJson
{
    // Itens da página atual, em formato resumido
    public List<ResponseShortBillingJson> Billings { get; set; } = [];
    public int Page { get; set; }
    public int PageSize { get; set; }

    // Total de registros que atendem aos filtros (todas as páginas)
    public int TotalItems { get; set; }
    public int TotalPages { get; set; }
}
