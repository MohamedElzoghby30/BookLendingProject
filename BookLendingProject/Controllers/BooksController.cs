using BookLending.Application.Features.Books.Commands.CreateBook;
using BookLending.Application.Features.Books.Commands.DeleteBook;
using BookLending.Application.Features.Books.Commands.UpdateBook;
using BookLending.Application.Features.Books.Queries.GetBookById;
using BookLending.Application.Features.Books.Queries.GetBooks;
using BookLending.Core.DTOs;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BookLendingAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BooksController : ControllerBase
    {
        private readonly IMediator _mediator;

        public BooksController(IMediator mediator)
        {
            _mediator = mediator;
        }

      
     
        [HttpGet]
        public async Task<IActionResult> GetAll()
           => Ok(await _mediator.Send(new GetBooksQuery()));

        [HttpGet("Get-book-by-Id/{id}")]
        public async Task<IActionResult> Get(int id)
            => Ok(await _mediator.Send(new GetBookByIdQuery(id)));

        [HttpPost("add-book")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(CreateBookRequest model)
            => Ok(await _mediator.Send(new CreateBookCommand(model)));

        [HttpPut("Update-book")]
        public async Task<IActionResult> Update(UpdateBookRequest model)
            => Ok(await _mediator.Send(new UpdateBookCommand(model)));

        [HttpDelete("Delete-book/{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
            => Ok(await _mediator.Send(new DeleteBookCommand(id)));
    }
}
