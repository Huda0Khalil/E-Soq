using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Npgsql;
using ProductService.CQRS.Commands.ProductCommands;
using ProductService.CQRS.Query.ProductQuery;
using ProductService.Data.DTO;
using ProductService.Data.Entities;
using ProductService.Data.Model;
using ProductService.Services.Repository;
using Swashbuckle.AspNetCore.Annotations;
//using Swashbuckle.AspNetCore.Annotations;

namespace ProductService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    { 
        public IRepository<Product> _repository;
        private readonly IMediator _mediator;
        private readonly IValidator<ProductModel> _validator;

        public ProductsController(IRepository<Product> repository, IMediator mediator, IValidator<ProductModel> validator)
        {
            _repository = repository;
            _mediator = mediator;
            _validator = validator;

        }
        //CRUD operations for products
        //[Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<IActionResult> GetAllProducts()
        {
            var query = new GetAllProductQuery();
            var products = await _mediator.Send(query);
            if (products == null || products.Count == 0)
            {
                return NotFound("No products found.");
            }
            return Ok(products);
        }

        [HttpGet("{Id:Guid}")]
        public async Task<IActionResult> GetProductById([FromRoute] GetProductByIdQuery query)
        {
            var product = await _mediator.Send(query);
            if (product == null)
            {
                return NotFound($"Product was not found.");
            }
            return Ok(product);
        }
        [HttpPost("{IdsGroup}")]
        public async Task<IActionResult> GetGroupProductsByIds([FromBody] List<Guid> IdsGroup)
        {
            if (IdsGroup == null || IdsGroup.Count == 0)
            {
                return BadRequest("Product IDs cannot be null or empty.");
            }
            var query = new GetProductsByIdsQuery { Ids = IdsGroup };
            var products = await _mediator.Send(query);
            if (products == null || products.Count == 0)
            {
                return NotFound("No products found for the provided IDs.");
            }
            return Ok(products);
        }
        [Authorize(Roles = "Admin")]
        [HttpPost]
        //[SwaggerOperation(Summary = "Create a new product", Description = "Adds a new product with optional images")]
        [Consumes("multipart/form-data")]

        public async Task<IActionResult> AddProduct([FromForm] ProductModel product)
        {
            var validationResult = await _validator.ValidateAsync(product);

            if (!validationResult.IsValid)
            {
                return BadRequest(validationResult.Errors);
            }
            try
            {
                var command = new CreateProductCommand { Product = product };
                var productId = await _mediator.Send(command);
                return Ok(productId);
            }           
            catch (Exception ex)
            {
                return StatusCode(500, ex.InnerException.Message);
            }
            //var validationResult = await _validator.ValidateAsync(product);
            //try
            //{
            //    var validationResult = await _validator.ValidateAsync(product);
            //    if (!validationResult.IsValid)
            //    {
            //        return BadRequest(validationResult.Errors);
            //    }
            //    var command = new CreateProductCommand { Product = product };
            //    var productId = await _mediator.Send(command);
            //    return Ok(productId);
            //}
            //catch (Exception ex)
            //{
            //    return StatusCode(500, "An unexpected error occurred."); 
            //}
            //if (product == null)
            //{
            //    return BadRequest("Product cannot be null");
            //}
            //var addedProduct = _repository.AddAsync<Product>(product);
            //// Logic to add a product
            //return Ok(product);
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateProduct([FromRoute] Guid id, [FromForm] ProductDto productDto)
        {
            try
            {
                var command = new UpdateProductCommand { Id = id, ProductDto = productDto };
                var productUpdated = await _mediator.Send(command);
                productDto.Id = productUpdated.Id;
                return Ok(productDto);
            }
            catch (Exception ex) 
            {
                return StatusCode(500, ex.InnerException.Message);
            }

        }
        [HttpPut("stocks")]
        public async Task<IActionResult> UpdateProductStock( List<UpdateProductStockDto> updateProductStocks, [FromQueryAttribute] bool isRestore)
        {
            try
            {
                var command = new UpdateProductStockCommand { ProductsDto = updateProductStocks , IsRestore = isRestore};
                var productUpdated = await _mediator.Send(command);
                return Ok(productUpdated);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.InnerException.Message);
            }
        }

        //[Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProduct([FromRoute] Guid id)
        {
            var command = new DeleteProductCommand { Id = id };
            var productDeleted = await _mediator.Send(command);
            return Ok(productDeleted);
        }
    }
}
