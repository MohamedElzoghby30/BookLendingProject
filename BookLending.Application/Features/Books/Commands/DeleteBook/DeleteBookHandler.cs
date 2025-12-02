using BookLending.Core.common;
using BookLending.Core.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookLending.Application.Features.Books.Commands.DeleteBook
{
    public class DeleteBookHandler : IRequestHandler<DeleteBookCommand, ResultDto>
    {
        private readonly IBookRepository _repo;

        public DeleteBookHandler(IBookRepository repo)
        {
            _repo = repo;
        }

        public async Task<ResultDto> Handle(DeleteBookCommand request, CancellationToken cancellationToken)
        {
            return await _repo.DeleteBookAsync(request.Id);
        }
    }
}
