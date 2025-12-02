using BookLending.Core.Entities;
using BookLending.Core.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookLending.Application.Features.Categories.Commands.CreateCategory
{
    public class CreateCategoryHandler : IRequestHandler<CreateCategoryCommand, int>
    {
        private readonly ICategoryRepository _repo;

        public CreateCategoryHandler(ICategoryRepository repo)
        {
            _repo = repo;
        }

        public async Task<int> Handle(CreateCategoryCommand request, CancellationToken cancellationToken)
        {
            var model = request.Model;

            
            if (await _repo.ExistsAsync(model.Name))
                throw new Exception("Category already exists");

            var category = new BookCategory
            {
                Name = model.Name
            };

            return await _repo.AddCategoryAsync(category);
        }
    }
}
