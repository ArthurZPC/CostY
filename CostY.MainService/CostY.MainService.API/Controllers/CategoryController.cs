using CostY.MainService.Domain.Features.Categories.Commands;
using CostY.MainService.Domain.Features.Categories.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace CostY.MainService.API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class CategoryController : ControllerBase
    {
        private readonly IMediator _mediator;

        public CategoryController(IMediator mediator) 
        { 
            _mediator = mediator;
        }

        [HttpGet("{id:int}", Name = "GetCategoryById")]
        public async Task<IActionResult> GetCategoryById(int id)
        {
            var result = await _mediator.Send(new GetCategoryByIdQuery(id));
            return result is null ? NotFound() : Ok(result);
        }

        [HttpGet("GetCategoriesByName")]
        public async Task<IActionResult> GetCategoriesByName([FromQuery] string name)
        {
            var result = await _mediator.Send(new GetCategoriesByNameQuery(name));
            return Ok(result);
        }

        [HttpGet("GetAllCategories")]
        public async Task<IActionResult> GetAllCategories()
        {
            var result = await _mediator.Send(new GetAllCategoriesQuery());
            return Ok(result);
        }

        [HttpPost("Create")]
        public async Task<IActionResult> CreateCategory([FromBody] CreateCategoryCommand command)
        {
            var id = await _mediator.Send(command);
            return CreatedAtAction(nameof(CreateCategory), new { id }, new { id });
        }

        [HttpPatch("Update")]
        public async Task<IActionResult> UpdateCategory([FromBody] UpdateCategoryCommand command)
        {
            await _mediator.Send(command);
            return NoContent();
        }

        [HttpDelete("Delete/{id:int}")]
        public async Task<IActionResult> DeleteCategory(int id)
        {
            var categoryId = await _mediator.Send(new DeleteCategoryCommand(id));
            return categoryId is null ? NotFound() : NoContent();
        }
    }
}
