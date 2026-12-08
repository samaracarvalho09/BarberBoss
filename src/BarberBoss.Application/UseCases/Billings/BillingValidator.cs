using BarberBoss.Communication.Requests;
using BarberBoss.Exception;
using FluentValidation;

namespace BarberBoss.Application.UseCases.Billings;

// Regras de um faturamento válido. Usado no cadastro (POST) e na atualização (PUT).
public class BillingValidator : AbstractValidator<RequestBillingJson>
{
    public BillingValidator()
    {
        // NotEmpty barra data não informada (01/01/0001) e textos vazios ou só com espaços
        RuleFor(billing => billing.Date).NotEmpty().WithMessage(ResourceErrorMessages.DATE_REQUIRED);
        RuleFor(billing => billing.BarberName).NotEmpty().WithMessage(ResourceErrorMessages.BARBER_NAME_REQUIRED);
        RuleFor(billing => billing.ServiceName).NotEmpty().WithMessage(ResourceErrorMessages.SERVICE_NAME_REQUIRED);

        RuleFor(billing => billing.Amount).GreaterThanOrEqualTo(0).WithMessage(ResourceErrorMessages.AMOUNT_MUST_BE_ZERO_OR_GREATER);

        // Barra números que não existem no enum, como "paymentMethod": 99
        RuleFor(billing => billing.PaymentMethod).IsInEnum().WithMessage(ResourceErrorMessages.PAYMENT_METHOD_INVALID);
        RuleFor(billing => billing.Status).IsInEnum().WithMessage(ResourceErrorMessages.STATUS_INVALID);
    }
}
