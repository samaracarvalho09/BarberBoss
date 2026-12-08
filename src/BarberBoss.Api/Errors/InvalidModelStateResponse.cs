using BarberBoss.Communication.Responses;
using BarberBoss.Exception;
using Microsoft.AspNetCore.Mvc;

namespace BarberBoss.Api.Errors;

// Erros que acontecem ANTES do controller: o ASP.NET não conseguiu converter
// o que chegou no tipo esperado. Exemplos: "amount": "abc", a data 15/12/2026,
// /api/Billing/abc ou um corpo vazio. Por padrão, o ASP.NET responde 400 com
// mensagens técnicas em inglês; aqui elas viram mensagens em português.
public static class InvalidModelStateResponse
{
    // Nome do campo como chega na requisição -> nome amigável
    private static readonly Dictionary<string, string> FieldLabels = new(StringComparer.OrdinalIgnoreCase)
    {
        ["id"] = "id",
        ["date"] = "data",
        ["barberName"] = "nome do barbeiro",
        ["clientName"] = "nome do cliente",
        ["serviceName"] = "nome do serviço",
        ["amount"] = "valor",
        ["notes"] = "observações",
        ["month"] = "mês",
        ["startDate"] = "data inicial",
        ["endDate"] = "data final",
        ["minAmount"] = "valor mínimo",
        ["maxAmount"] = "valor máximo",
        ["page"] = "página",
        ["pageSize"] = "tamanho da página",
        ["orderBy"] = "ordenação",
        ["direction"] = "direção",
    };

    private static readonly HashSet<string> DateFields = new(StringComparer.OrdinalIgnoreCase)
    {
        "date", "month", "startDate", "endDate"
    };

    public static IActionResult Create(ActionContext context)
    {
        var messages = new List<string>();
        var bodyIsInvalid = false;

        foreach (var (key, entry) in context.ModelState)
        {
            if (entry.Errors.Count == 0)
            {
                continue;
            }

            var field = FieldName(key);

            // Chave vazia, "$" ou o nome do parâmetro do corpo: o problema é o corpo inteiro
            if (field is "" or "$" or "request")
            {
                bodyIsInvalid = true;
                continue;
            }

            messages.Add(MessageFor(field));
        }

        // Quando um campo do JSON falha, o ASP.NET também marca o corpo inteiro como
        // inválido. Nesse caso, a mensagem do campo já basta.
        if (messages.Count == 0 && bodyIsInvalid)
        {
            messages.Add(ResourceErrorMessages.INVALID_JSON_BODY);
        }

        return new BadRequestObjectResult(new ResponseErrorJson(messages.Distinct().ToList()));
    }

    // "$.amount" -> "amount"; "month" -> "month"
    private static string FieldName(string key)
    {
        var name = key.StartsWith("$.") ? key[2..] : key;
        var lastDot = name.LastIndexOf('.');

        return lastDot >= 0 ? name[(lastDot + 1)..] : name;
    }

    private static string MessageFor(string field)
    {
        if (field.Equals("paymentMethod", StringComparison.OrdinalIgnoreCase))
        {
            return ResourceErrorMessages.PAYMENT_METHOD_INVALID;
        }

        if (field.Equals("status", StringComparison.OrdinalIgnoreCase))
        {
            return ResourceErrorMessages.STATUS_INVALID;
        }

        var label = FieldLabels.GetValueOrDefault(field, field);

        return DateFields.Contains(field)
            ? string.Format(ResourceErrorMessages.INVALID_DATE_FORMAT, label)
            : string.Format(ResourceErrorMessages.INVALID_FIELD_VALUE, label);
    }
}
