using FluentValidation;
using Products.Entities;

namespace Products.Models.Validators;

public class ProductsQueryValidator : AbstractValidator<ProductsQuery>
{
    private int[] allowedPageSizes = new[] { 5, 10, 15 };

    private string[] allowedSortByColumnNames =
        { nameof(Product.Name), nameof(Product.Description), nameof(Product.Price) };
    
    public ProductsQueryValidator()
    {
        RuleFor(p => p.PageNumber).GreaterThanOrEqualTo(1);
        RuleFor(p => p.PageSize).Custom((value, context) =>
        {
            if (!allowedPageSizes.Contains(value))
            {
                context.AddFailure("PageSize", $"PageSize must be in [{string.Join(", ", allowedPageSizes)}]");
            }
        });
        RuleFor(p => p.SortBy)
            .Must(value => string.IsNullOrEmpty(value) || allowedSortByColumnNames.Contains(value))
            .WithMessage($"SortBy is optional or must be in [{string.Join(", ", allowedSortByColumnNames)}]");
    }
}