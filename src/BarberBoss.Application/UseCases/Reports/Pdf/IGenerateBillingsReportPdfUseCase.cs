namespace BarberBoss.Application.UseCases.Reports.Pdf;

/// <summary>
/// Gera o relatório do mês em PDF.
/// Devolve um array vazio quando o mês não tem faturamentos.
/// </summary>
public interface IGenerateBillingsReportPdfUseCase
{
    Task<byte[]> Execute(DateOnly month);
}
