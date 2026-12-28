using FluentValidation;

namespace Torq.Application.Features.Catalog.GetProductBySlug;

public sealed class GetProductBySlugQueryValidator : AbstractValidator<GetProductBySlugQuery>
{
    public GetProductBySlugQueryValidator()
    {
        RuleFor(x => x.Slug).NotEmpty().MaximumLength(180);
    }
}
