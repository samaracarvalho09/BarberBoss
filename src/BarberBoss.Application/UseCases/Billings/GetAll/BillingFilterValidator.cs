using BarberBoss.Communication.Requests;
using BarberBoss.Exception;
using FluentValidation;

namespace BarberBoss.Application.UseCases.Billings.GetAll;

// Regras do filtro da listagem. Sem elas, page=0 ou pageSize=0 quebram a paginação.
public class BillingFilterValidator : AbstractValidator<RequestBillingFilterJson>
{
    public const int MAX_PAGE_SIZE = 100;

    public BillingFilterValidator()
    {
        RuleFor(filter => filter.Page)
            .GreaterThanOrEqualTo(1)
            .WithMessage(ResourceErrorMessages.PAGE_MUST_BE_GREATER_THAN_ZERO);

        RuleFor(filter => filter.PageSize)
            .InclusiveBetween(1, MAX_PAGE_SIZE)
            .WithMessage(ResourceErrorMessages.PAGE_SIZE_OUT_OF_RANGE);

        // As duas regras abaixo só valem quando os dois lados do intervalo foram informados
        RuleFor(filter => filter.StartDate)
            .LessThanOrEqualTo(filter => filter.EndDate)
            .When(filter => filter.StartDate.HasValue && filter.EndDate.HasValue)
            .WithMessage(ResourceErrorMessages.START_DATE_AFTER_END_DATE);

        RuleFor(filter => filter.MinAmount)
            .LessThanOrEqualTo(filter => filter.MaxAmount)
            .When(filter => filter.MinAmount.HasValue && filter.MaxAmount.HasValue)
            .WithMessage(ResourceErrorMessages.MIN_AMOUNT_GREATER_THAN_MAX_AMOUNT);
    }
}
