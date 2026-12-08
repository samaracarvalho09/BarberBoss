namespace BarberBoss.Application.UseCases.Reports.Pdf;

public interface IGenerateBillingsReportPdfUseCase
{
    Task<byte[]> Execute(DateOnly month);
}
