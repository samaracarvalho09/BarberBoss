using System.Reflection;
using PdfSharp.Fonts;

namespace BarberBoss.Application.UseCases.Reports.Pdf;

// Entrega ao PDFsharp a fonte Lato que está dentro da dll (pasta Fonts),
// em vez de procurar fontes instaladas no sistema. Assim o PDF funciona
// igual no Windows, no Mac e no Linux.
public class ReportFontResolver : IFontResolver
{
    public const string FONT_FAMILY = "Lato";

    private const string REGULAR = "Lato-Regular";
    private const string BOLD = "Lato-Bold";

    // Qualquer fonte pedida vira Lato. Isso inclui a "Courier New" que o
    // MigraDoc carrega por conta própria para mostrar mensagens de erro.
    // Itálico não tem arquivo próprio: o PDFsharp inclina a letra (simulação).
    public FontResolverInfo? ResolveTypeface(string familyName, bool isBold, bool isItalic)
    {
        return new FontResolverInfo(isBold ? BOLD : REGULAR, mustSimulateBold: false, mustSimulateItalic: isItalic);
    }

    public byte[]? GetFont(string faceName)
    {
        var assembly = Assembly.GetExecutingAssembly();
        using var stream = assembly.GetManifestResourceStream($"BarberBoss.Application.Fonts.{faceName}.ttf");

        if (stream is null)
        {
            return null;
        }

        using var memory = new MemoryStream();
        stream.CopyTo(memory);

        return memory.ToArray();
    }
}
