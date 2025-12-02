using BookLending.Core.common;
using BookLending.Core.DTOs;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookLending.Application.Features.Books.Commands.UpdateBook
{
    public class UpdateBookCommand : IRequest<ResultDto>
    {
        public UpdateBookRequest Model { get; }

        public UpdateBookCommand(UpdateBookRequest model)
        {
            Model = model;
        }
    }
}
