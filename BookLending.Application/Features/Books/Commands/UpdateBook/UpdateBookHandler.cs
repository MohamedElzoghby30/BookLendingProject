using BookLending.Core.common;
using BookLending.Core.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookLending.Application.Features.Books.Commands.UpdateBook
{
    public class UpdateBookHandler : IRequestHandler<UpdateBookCommand, ResultDto>
    {
        private readonly IBookRepository _repo;

        public UpdateBookHandler(IBookRepository repo)
        {
            _repo = repo;
        }

        public async Task<ResultDto> Handle(UpdateBookCommand request, CancellationToken cancellationToken)
        {
            return await _repo.UpdateBookAsync(request.Model);
        }
    }
}
