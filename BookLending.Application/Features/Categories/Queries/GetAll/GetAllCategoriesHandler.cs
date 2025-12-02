using BookLending.Core.Entities;
using BookLending.Core.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookLending.Application.Features.Categories.Queries.GetAll
{
    public class GetAllCategoriesHandler : IRequestHandler<GetAllCategoriesQuery, List<BookCategory>>
    {
        private readonly ICategoryRepository _repo;

        public GetAllCategoriesHandler(ICategoryRepository repo)
        {
            _repo = repo;
        }

        public async Task<List<BookCategory>> Handle(GetAllCategoriesQuery request, CancellationToken cancellationToken)
        {
            return await _repo.GetAll().ToListAsync();
        }
    }
}
