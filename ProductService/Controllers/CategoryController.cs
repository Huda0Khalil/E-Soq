using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProductService.CQRS.Commands.CategoryCommands;
using ProductService.CQRS.Query.CategoryQuery;
using ProductService.Data.DTO;
using ProductService.Data.Model;

namespace ProductService.Controllers
{
    //[Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly IMediator _mediator;

        public CategoryController(IMediator mediator) 
        {
            _mediator = mediator;
        }


        [HttpGet]
        public async Task<IActionResult> GetAllCategries()
        {
            var query = new GetAllCategoryQuery();
            var categories = await _mediator.Send(query);
            if (categories == null || categories.Count == 0)
            {
                return NotFound("No categories found.");
            }
            return Ok(categories);
        }
        [HttpGet("{Id}")]
        public async Task<IActionResult> GetCategoryById([FromRoute] GetCategoryByIdQuery query)
        {
            var category = await _mediator.Send(query);

            if (category == null)
                return NotFound($"Category was not found."); 

            return Ok(category); 
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> AddCategory([FromForm] CreateCategoryDto category)
        {
            var command = new CreateCategoryCommand { categoryDto = category };
            var categoryAdded = await _mediator.Send(command);
            return Ok(categoryAdded);
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCategory([FromRoute] int id, [FromForm] CreateCategoryDto category)
        {
            var command = new UpdateCategoryCommand { Id = id, Category = category };
            var updatedCategory = await _mediator.Send(command);
            return Ok(updatedCategory);
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCategory([FromRoute] int id)
        {
            var command = new DeleteCategoryCommand { Id = id };
            var categoryDeleted = await _mediator.Send(command);
            return Ok(categoryDeleted);
        }
    }
}
