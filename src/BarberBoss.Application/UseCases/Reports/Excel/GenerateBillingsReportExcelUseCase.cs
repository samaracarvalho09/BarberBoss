using BarberBoss.Domain.Enums;
using BarberBoss.Domain.Repositories.Billings;
using ClosedXML.Excel;

namespace BarberBoss.Application.UseCases.Reports.Excel;

public class GenerateBillingsReportExcelUseCase : IGenerateBillingsReportExcelUseCase
{
    private const string CURRENCY_FORMAT = "\"R$\" #,##0.00";
    private const string DATE_FORMAT = "dd/MM/yyyy";

    private readonly IBillingReadOnlyRepository _repository;

    public GenerateBillingsReportExcelUseCase(IBillingReadOnlyRepository repository)
    {
        _repository = repository;
    }

    public async Task<byte[]> Execute(DateOnly month)
    {
        var billings = await _repository.FilterByMonth(month);

        // Sem faturamentos no mês: o controller responde 204
        if (billings.Count == 0)
        {
            return [];
        }

        using var workbook = new XLWorkbook();
        workbook.Author = BillingReportTexts.AUTHOR;

        var worksheet = workbook.Worksheets.Add(month.ToString("MM-yyyy"));

        InsertHeader(worksheet);

        var row = 2;
        foreach (var billing in billings)
        {
            worksheet.Cell(row, 1).Value = billing.Date.ToDateTime(TimeOnly.MinValue);
            worksheet.Cell(row, 2).Value = billing.BarberName;
            worksheet.Cell(row, 3).Value = billing.ClientName ?? string.Empty;
            worksheet.Cell(row, 4).Value = billing.ServiceName;
            worksheet.Cell(row, 5).Value = billing.PaymentMethod.ToText();
            worksheet.Cell(row, 6).Value = billing.Status.ToText();
            worksheet.Cell(row, 7).Value = billing.Amount;

            row++;
        }

        var lastDataRow = row - 1;
        worksheet.Range(2, 1, lastDataRow, 1).Style.DateFormat.Format = DATE_FORMAT;
        worksheet.Range(2, 7, lastDataRow, 7).Style.NumberFormat.Format = CURRENCY_FORMAT;

        InsertTotal(worksheet, row, lastDataRow);

        worksheet.Columns().AdjustToContents();

        using var file = new MemoryStream();
        workbook.SaveAs(file);

        return file.ToArray();
    }

    private static void InsertHeader(IXLWorksheet worksheet)
    {
        string[] titles =
        [
            BillingReportTexts.DATE,
            BillingReportTexts.BARBER,
            BillingReportTexts.CLIENT,
            BillingReportTexts.SERVICE,
            BillingReportTexts.PAYMENT_METHOD,
            BillingReportTexts.STATUS,
            BillingReportTexts.AMOUNT,
        ];

        for (var column = 0; column < titles.Length; column++)
        {
            worksheet.Cell(1, column + 1).Value = titles[column];
        }

        var header = worksheet.Range(1, 1, 1, titles.Length);
        header.Style.Font.Bold = true;
        header.Style.Fill.BackgroundColor = XLColor.FromHtml("#D9D9D9");
        header.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
    }

    // Regra: faturamentos cancelados não entram no total do período.
    // É uma fórmula, então o total se atualiza se alguém mudar um status na planilha.
    private static void InsertTotal(IXLWorksheet worksheet, int row, int lastDataRow)
    {
        var cancelled = PaymentStatus.Cancelled.ToText();

        worksheet.Cell(row, 6).Value = BillingReportTexts.PERIOD_TOTAL;
        worksheet.Cell(row, 7).FormulaA1 = $"SUMIF(F2:F{lastDataRow},\"<>{cancelled}\",G2:G{lastDataRow})";
        worksheet.Cell(row, 7).Style.NumberFormat.Format = CURRENCY_FORMAT;
        worksheet.Range(row, 6, row, 7).Style.Font.Bold = true;
    }
}
