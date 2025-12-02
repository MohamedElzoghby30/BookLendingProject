using BookLending.Core.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookLending.Application.Features.Categories.Queries.GetAll
{
    public class GetAllCategoriesQuery : IRequest<List<BookCategory>> { }
}

