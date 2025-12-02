using BookLending.Core.common;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookLending.Application.Features.Borrowing.Commands.BorrowBook
{
    public class BorrowBookCommand : IRequest<ResultDto>
    {
        public Guid UserId { get; set; }
        public int BookId { get; set; }
    }
}
