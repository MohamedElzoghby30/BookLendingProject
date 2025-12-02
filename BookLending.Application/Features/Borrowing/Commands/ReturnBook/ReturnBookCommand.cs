using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookLending.Application.Features.Borrowing.Commands.ReturnBook
{
    public class ReturnBookCommand : IRequest<string>
    {
        public Guid UserId { get; set; }
        public int BookId { get; set; }
    }
}
