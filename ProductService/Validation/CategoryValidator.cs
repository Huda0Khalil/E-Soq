using FluentValidation;
using ProductService.Data.Model;

namespace ProductService.Validation
{
    public class CategoryValidator : AbstractValidator<CategoryModel>
    {
        public CategoryValidator()
        {
            RuleFor(x => x.Name).NotEmpty().WithMessage("Name is required");
            RuleFor(x => x.Description).NotEmpty().WithMessage("Description is required")
                .Length(8,500).WithMessage("Category description must be between 8 and 500 characters.");
        }
    }
    
}
