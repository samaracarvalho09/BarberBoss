using System.Globalization;
using BarberBoss.Domain.Entities;
using BarberBoss.Domain.Enums;
using BarberBoss.Domain.Repositories.Billings;
using MigraDoc.DocumentObjectModel;
using MigraDoc.DocumentObjectModel.Tables;
using MigraDoc.Rendering;
using PdfSharp.Fonts;

namespace BarberBoss.Application.UseCases.Reports.Pdf;

public class GenerateBillingsReportPdfUseCase : IGenerateBillingsReportPdfUseCase
{
    private static readonly CultureInfo PtBr = new("pt-BR");

    private readonly IBillingReadOnlyRepository _repository;

    // Roda uma única vez: o PDFsharp precisa saber de onde tirar as fontes
    // antes de gerar o primeiro PDF. Ele usa a Lato que está dentro do projeto.
    static GenerateBillingsReportPdfUseCase()
    {
        GlobalFontSettings.FontResolver = new ReportFontResolver();
    }

    public GenerateBillingsReportPdfUseCase(IBillingReadOnlyRepository repository)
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

        var monthTitle = MonthTitle(month);

        var document = CreateDocument(monthTitle);
        var section = CreateSection(document);

        InsertTitle(section, monthTitle, billings);
        InsertTable(section, billings);

        return RenderDocument(document);
    }

    // "dezembro de 2026" vira "Dezembro de 2026"
    private static string MonthTitle(DateOnly month)
    {
        var text = month.ToString("MMMM 'de' yyyy", PtBr);
        return char.ToUpper(text[0], PtBr) + text[1..];
    }

    private static Document CreateDocument(string monthTitle)
    {
        var document = new Document();
        document.Info.Title = $"Faturamento - {monthTitle}";
        document.Info.Author = BillingReportTexts.AUTHOR;

        var style = document.Styles["Normal"]!;
        style.Font.Name = ReportFontResolver.FONT_FAMILY;
        style.Font.Size = 9;

        return document;
    }

    private static Section CreateSection(Document document)
    {
        var section = document.AddSection();
        section.PageSetup = document.DefaultPageSetup.Clone();

        // A4 deitada: largura e altura informadas direto, porque só mudar
        // Orientation para Landscape não deitou a página no teste
        section.PageSetup.PageWidth = Unit.FromCentimeter(29.7);
        section.PageSetup.PageHeight = Unit.FromCentimeter(21);
        section.PageSetup.TopMargin = Unit.FromCentimeter(1.5);
        section.PageSetup.BottomMargin = Unit.FromCentimeter(1.5);
        section.PageSetup.LeftMargin = Unit.FromCentimeter(1.5);
        section.PageSetup.RightMargin = Unit.FromCentimeter(1.5);

        return section;
    }

    private static void InsertTitle(Section section, string monthTitle, List<Billing> billings)
    {
        var title = section.AddParagraph($"Relatório de faturamento - {monthTitle}");
        title.Format.Font.Size = 16;
        title.Format.Font.Bold = true;
        title.Format.SpaceAfter = Unit.FromCentimeter(0.2);

        var count = section.AddParagraph($"{billings.Count} atendimento(s) no mês");
        count.Format.Font.Size = 11;

        var total = section.AddParagraph($"{BillingReportTexts.PERIOD_TOTAL}: {FormatCurrency(PeriodTotal(billings))}");
        total.Format.Font.Size = 11;
        total.Format.Font.Bold = true;
        total.Format.SpaceAfter = Unit.FromCentimeter(0.6);
    }

    private static void InsertTable(Section section, List<Billing> billings)
    {
        var table = section.AddTable();
        table.Borders.Width = 0.5;
        table.Borders.Color = Colors.Gray;
        table.TopPadding = Unit.FromPoint(2);
        table.BottomPadding = Unit.FromPoint(2);

        // Larguras em cm: somam 26,7 cm, a largura útil de uma A4 deitada com essas margens
        double[] widths = [2.4, 4.3, 4.3, 5.6, 3.9, 3.2, 3.0];
        foreach (var width in widths)
        {
            table.AddColumn(Unit.FromCentimeter(width));
        }
        table.Columns[6].Format.Alignment = ParagraphAlignment.Right;

        var header = table.AddRow();
        header.HeadingFormat = true; // repete o cabeçalho em cada página
        header.Format.Font.Bold = true;
        header.Shading.Color = Color.FromRgb(0xD9, 0xD9, 0xD9);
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
            AddCell(header, column, titles[column]);
        }

        foreach (var billing in billings)
        {
            var row = table.AddRow();
            AddCell(row, 0, billing.Date.ToString("dd/MM/yyyy", PtBr));
            AddCell(row, 1, billing.BarberName);
            AddCell(row, 2, billing.ClientName ?? string.Empty);
            AddCell(row, 3, billing.ServiceName);
            AddCell(row, 4, billing.PaymentMethod.ToText());
            AddCell(row, 5, billing.Status.ToText());
            AddCell(row, 6, FormatCurrency(billing.Amount));
        }

        var total = table.AddRow();
        total.Format.Font.Bold = true;
        total.Cells[0].MergeRight = 5;
        total.Cells[0].Format.Alignment = ParagraphAlignment.Right;
        AddCell(total, 0, BillingReportTexts.PERIOD_TOTAL);
        AddCell(total, 6, FormatCurrency(PeriodTotal(billings)));
    }

    private static void AddCell(Row row, int column, string text)
    {
        var cell = row.Cells[column];
        cell.VerticalAlignment = VerticalAlignment.Center;
        cell.AddParagraph(text);
    }

    // Regra: faturamentos cancelados não entram no total do período
    private static decimal PeriodTotal(List<Billing> billings) =>
        billings.Where(billing => billing.Status != PaymentStatus.Cancelled).Sum(billing => billing.Amount);

    private static string FormatCurrency(decimal value) => value.ToString("C", PtBr);

    private static byte[] RenderDocument(Document document)
    {
        var renderer = new PdfDocumentRenderer
        {
            Document = document
        };
        renderer.RenderDocument();

        using var file = new MemoryStream();
        renderer.PdfDocument.Save(file);

        return file.ToArray();
    }
}
