using BookLending.Application.Features.Borrowing.Commands.BorrowBook;
using BookLending.Application.Features.Borrowing.Commands.ReturnBook;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace BookLendingAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BorrowingController : ControllerBase
    {
        private readonly IMediator _mediator;

        public BorrowingController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [Authorize]
        [HttpPost("borrow-book")]
        public async Task<IActionResult> BorrowBook(int bookId)
        {
            
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ??
                         User.FindFirstValue(ClaimTypes.Name);

            var cmd = new BorrowBookCommand
            {
                UserId = Guid.Parse(userId),
                BookId = bookId
            };

            var result = await _mediator.Send(cmd);
            return Ok(result);
        }
        [Authorize]
        [HttpPost("return-book")]
        public async Task<IActionResult> ReturnBook(int bookId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ??
                         User.FindFirstValue(ClaimTypes.Name);

            var cmd = new ReturnBookCommand
            {
                UserId = Guid.Parse(userId),
                BookId = bookId
            };

            var result = await _mediator.Send(cmd);
            return Ok(result);
        }
    }
}
