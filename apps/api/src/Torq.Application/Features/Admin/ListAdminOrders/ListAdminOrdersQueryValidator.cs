using FluentValidation;
using Torq.Domain.Enums;

namespace Torq.Application.Features.Admin.ListAdminOrders;

public sealed class ListAdminOrdersQueryValidator : AbstractValidator<ListAdminOrdersQuery>
{
    public ListAdminOrdersQueryValidator()
    {
        RuleFor(x => x.Page).GreaterThanOrEqualTo(1);
        RuleFor(x => x.PageSize).InclusiveBetween(1, 48);
        RuleFor(x => x.Status)
            .Must(s => string.IsNullOrWhiteSpace(s) || Enum.TryParse<OrderStatus>(s, ignoreCase: true, out _))
            .WithMessage("Status must be one of: paid, processing, shipped, delivered, cancelled.");
    }
}
