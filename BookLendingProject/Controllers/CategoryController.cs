using BookLending.Application.Features.Categories.Commands;
using BookLending.Application.Features.Categories.Commands.CreateCategory;
using BookLending.Application.Features.Categories.Commands.DeleteCategory;
using BookLending.Application.Features.Categories.Commands.UpdateCategory;
using BookLending.Application.Features.Categories.Queries.GetAll;
using BookLending.Core.DTOs;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BookLendingAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly IMediator _mediator;

        public CategoryController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("add-category")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(CreateCategoryRequest model)
        {
            var id = await _mediator.Send(new CreateCategoryCommand(model));
            return Ok(new { CategoryId = id });
        }

        [HttpPut("update-category")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(UpdateCategoryCommand cmd)
            => Ok(await _mediator.Send(cmd));

        [HttpDelete("delete/{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
            => Ok(await _mediator.Send(new DeleteCategoryCommand { Id = id }));

        [HttpGet("all-category")]
        public async Task<IActionResult> GetAll()
            => Ok(await _mediator.Send(new GetAllCategoriesQuery()));
    }
}
