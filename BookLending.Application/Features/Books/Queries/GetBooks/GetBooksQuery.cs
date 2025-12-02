using BookLending.Core.DTOs;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookLending.Application.Features.Books.Queries.GetBooks
{
    public class GetBooksQuery : IRequest<List<BookDto>>
    {
    }
}
