using BookLending.Core.DTOs;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookLending.Application.Features.Books.Commands.CreateBook
{
    public class CreateBookCommand : IRequest<int>
    {
        public CreateBookRequest Model { get; }

        public CreateBookCommand(CreateBookRequest model)
        {
            Model = model;
        }
    }
}
