using System.Net.Mime;
using BarberBoss.Application.UseCases.Reports.Excel;
using BarberBoss.Application.UseCases.Reports.Pdf;
using BarberBoss.Communication.Responses;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace BarberBoss.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReportController : ControllerBase
{
    private const string EXCEL_CONTENT_TYPE = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";

    /// <param name="month">Qualquer dia do mês desejado, por exemplo 2026-12-01.</param>
    [HttpGet("excel")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetExcel(
        [FromServices] IGenerateBillingsReportExcelUseCase useCase,
        [FromQuery, BindRequired] DateOnly month)
    {
        var file = await useCase.Execute(month);

        if (file.Length == 0)
        {
            return NoContent();
        }

        return File(file, EXCEL_CONTENT_TYPE, $"faturamento-{month:yyyy-MM}.xlsx");
    }

    /// <param name="month">Qualquer dia do mês desejado, por exemplo 2026-12-01.</param>
    [HttpGet("pdf")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetPdf(
        [FromServices] IGenerateBillingsReportPdfUseCase useCase,
        [FromQuery, BindRequired] DateOnly month)
    {
        var file = await useCase.Execute(month);

        if (file.Length == 0)
        {
            return NoContent();
        }

        return File(file, MediaTypeNames.Application.Pdf, $"faturamento-{month:yyyy-MM}.pdf");
    }
}
