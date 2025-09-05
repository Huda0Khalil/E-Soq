using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using ProductService.CQRS.Query.CategoryQuery;
using ProductService.Data.Model;
namespace ProductService.Validation
{
    public class ProductValidator:AbstractValidator<ProductModel>
    {
        private readonly IMediator _mediator;
        public ProductValidator(IMediator mediator)
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Product name is required.")
                .Length(2, 100).WithMessage("Product name must be between 2 and 100 characters.");
            RuleFor(x => x.Description)
                .NotEmpty().WithMessage("Product description is required.")
                .Length(8, 500).WithMessage("Product description must be between 8 and 500 characters.");
            RuleFor(x => x.Price)
                .GreaterThan(0).WithMessage("Product price must be greater than zero.");
            RuleFor(x => x.CategoryId)
                .NotEmpty().WithMessage("Category ID is required.")
               ;// .MustAsync(CategoryExists).WithMessage("category id does not found");
            //***check if category exists in the database**//

            //RuleFor(x => x.Stock).NotEmpty()
            //   .WithMessage("Stock is required.");
    }
        //private async Task<bool> CategoryExists(int categoryId, CancellationToken cancellationToken)
        //{
        //    var category = new GetCategoryByIdQuery { Id = categoryId };
        //    var categoryResult = await _mediator.Send(category, cancellationToken);
        //    if (categoryResult == null)
        //    {
        //        return false;
        //    }
        //    return true;
        //}

    }   
}
