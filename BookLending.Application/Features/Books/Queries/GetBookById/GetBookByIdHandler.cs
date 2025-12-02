using AutoMapper;
using BookLending.Core.DTOs;
using BookLending.Core.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookLending.Application.Features.Books.Queries.GetBookById
{
    public class GetBookByIdHandler : IRequestHandler<GetBookByIdQuery, BookDto>
    {
        private readonly IBookRepository _repo;
        private readonly IMapper _mapper;

        public GetBookByIdHandler(IBookRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        public async Task<BookDto> Handle(GetBookByIdQuery request, CancellationToken cancellationToken)
        {
            var book = await _repo.GetBooks()
                .FirstOrDefaultAsync(b => b.Id == request.Id);

            if (book == null)
                return null;

            return _mapper.Map<BookDto>(book);
        }
    }
}
