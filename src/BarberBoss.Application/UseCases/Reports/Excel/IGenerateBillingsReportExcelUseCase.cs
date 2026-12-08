namespace BarberBoss.Application.UseCases.Reports.Excel;

public interface IGenerateBillingsReportExcelUseCase
{
    Task<byte[]> Execute(DateOnly month);
}
