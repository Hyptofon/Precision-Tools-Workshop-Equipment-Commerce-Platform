using FluentValidation;

namespace Torq.Application.Features.Catalog.ListProducts;

public sealed class ListProductsQueryValidator : AbstractValidator<ListProductsQuery>
{
    private static readonly string[] AllowedSorts = ["price_asc", "price_desc", "newest", "name_asc"];

    public ListProductsQueryValidator()
    {
        RuleFor(x => x.Page).GreaterThanOrEqualTo(1);
        RuleFor(x => x.PageSize).InclusiveBetween(1, 48);
        RuleFor(x => x.MinPrice).GreaterThanOrEqualTo(0).When(x => x.MinPrice.HasValue);
        RuleFor(x => x.MaxPrice).GreaterThanOrEqualTo(0).When(x => x.MaxPrice.HasValue);
        RuleFor(x => x)
            .Must(x => !x.MinPrice.HasValue || !x.MaxPrice.HasValue || x.MinPrice.Value <= x.MaxPrice.Value)
            .WithMessage("minPrice must be less than or equal to maxPrice.");
        RuleFor(x => x.Sort)
            .Must(s => string.IsNullOrWhiteSpace(s) || AllowedSorts.Contains(s.Trim().ToLowerInvariant()))
            .WithMessage("sort must be one of: price_asc, price_desc, newest, name_asc.");
    }
}
