using BookLending.Core.DTOs;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookLending.Application.Features.Categories.Commands.CreateCategory
{
    public class CreateCategoryCommand : IRequest<int>
    {
        public CreateCategoryRequest Model { get; }

        public CreateCategoryCommand(CreateCategoryRequest model)
        {
            Model = model;
        }
    }
}
