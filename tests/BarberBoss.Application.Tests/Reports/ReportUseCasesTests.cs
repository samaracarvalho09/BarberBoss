using System.Text;
using BarberBoss.Application.Tests.Builders;
using BarberBoss.Application.Tests.Fakes;
using BarberBoss.Application.UseCases.Reports;
using BarberBoss.Application.UseCases.Reports.Excel;
using BarberBoss.Application.UseCases.Reports.Pdf;
using BarberBoss.Domain.Enums;
using ClosedXML.Excel;

namespace BarberBoss.Application.Tests.Reports;

public class GenerateBillingsReportExcelUseCaseTests
{
    private static readonly DateOnly December = new(2026, 12, 1);

    private static FakeBillingRepository DecemberWithOneCancelled() => new(
        BillingBuilder.Create(id: 1, amount: 50m, status: PaymentStatus.Paid, date: new DateOnly(2026, 12, 2)),
        BillingBuilder.Create(id: 2, amount: 80m, status: PaymentStatus.Cancelled, date: new DateOnly(2026, 12, 3)),
        BillingBuilder.Create(id: 3, amount: 35m, status: PaymentStatus.Pending, date: new DateOnly(2026, 12, 4)),
        BillingBuilder.Create(id: 4, amount: 999m, status: PaymentStatus.Paid, date: new DateOnly(2026, 11, 30)));

    [Fact]
    public async Task Total_da_planilha_exclui_os_cancelados()
    {
        var file = await new GenerateBillingsReportExcelUseCase(DecemberWithOneCancelled()).Execute(December);

        using var workbook = new XLWorkbook(new MemoryStream(file));
        var sheet = workbook.Worksheet(1);
        var totalRow = sheet.LastRowUsed()!.RowNumber();

        // O total é uma fórmula SUMIF: o ClosedXML calcula o valor ao ler a célula
        Assert.Equal(BillingReportTexts.PERIOD_TOTAL, sheet.Cell(totalRow, 6).GetString());
        Assert.Equal(85d, sheet.Cell(totalRow, 7).GetDouble());
    }

    [Fact]
    public async Task Planilha_traz_so_os_faturamentos_do_mes()
    {
        var file = await new GenerateBillingsReportExcelUseCase(DecemberWithOneCancelled()).Execute(December);

        using var workbook = new XLWorkbook(new MemoryStream(file));
        var sheet = workbook.Worksheet(1);

        // Linha 1 = cabeçalho, linhas 2 a 4 = dezembro, linha 5 = total
        Assert.Equal(5, sheet.LastRowUsed()!.RowNumber());
        Assert.Equal("Cancelado", sheet.Cell(3, 6).GetString());
    }

    [Fact]
    public async Task Mes_sem_faturamentos_devolve_arquivo_vazio()
    {
        var file = await new GenerateBillingsReportExcelUseCase(new FakeBillingRepository()).Execute(December);

        Assert.Empty(file);
    }
}

public class GenerateBillingsReportPdfUseCaseTests
{
    private static readonly DateOnly December = new(2026, 12, 1);

    [Fact]
    public async Task Gera_um_pdf_quando_ha_faturamentos()
    {
        var repository = new FakeBillingRepository(BillingBuilder.Create(date: new DateOnly(2026, 12, 5)));

        var file = await new GenerateBillingsReportPdfUseCase(repository).Execute(December);

        // Todo arquivo PDF começa com "%PDF"
        Assert.Equal("%PDF", Encoding.ASCII.GetString(file, 0, 4));
    }

    [Fact]
    public async Task Mes_sem_faturamentos_devolve_arquivo_vazio()
    {
        var file = await new GenerateBillingsReportPdfUseCase(new FakeBillingRepository()).Execute(December);

        Assert.Empty(file);
    }
}
