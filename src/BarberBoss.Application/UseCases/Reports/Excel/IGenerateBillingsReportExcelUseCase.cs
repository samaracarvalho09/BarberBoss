namespace BarberBoss.Application.UseCases.Reports.Excel;

/// <summary>
/// Gera o relatório do mês em Excel (.xlsx).
/// Devolve um array vazio quando o mês não tem faturamentos.
/// </summary>
public interface IGenerateBillingsReportExcelUseCase
{
    Task<byte[]> Execute(DateOnly month);
}
