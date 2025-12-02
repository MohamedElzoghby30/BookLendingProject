using BookLending.Core.DTOs;
using BookLending.Core.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookLending.Application.Features.Books.Queries.GetBooks
{
    public class GetBooksHandler : IRequestHandler<GetBooksQuery, List<BookDto>>
    {
        private readonly IBookRepository _repo;

        public GetBooksHandler(IBookRepository repo)
        {
            _repo = repo;
        }

        public async Task<List<BookDto>> Handle(GetBooksQuery request, CancellationToken cancellationToken)
        {
            return await _repo.GetBooks()
                .Select(book => new BookDto
                {
                    Id = book.Id,
                    Title = book.Title,
                    Author = book.Author,
                    CategoryName = book.Category.Name,
                    AvailableQuantity = book.AvailableQuantity
                })
                .ToListAsync();
        }
    }
}
