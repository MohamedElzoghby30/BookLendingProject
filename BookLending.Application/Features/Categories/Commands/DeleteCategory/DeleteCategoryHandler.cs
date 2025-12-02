using BookLending.Core.common;
using BookLending.Core.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookLending.Application.Features.Categories.Commands.DeleteCategory
{
    public class DeleteCategoryHandler : IRequestHandler<DeleteCategoryCommand, ResultDto>
    {
        private readonly ICategoryRepository _repo;

        public DeleteCategoryHandler(ICategoryRepository repo)
        {
            _repo = repo;
        }

        public async Task<ResultDto> Handle(DeleteCategoryCommand request, CancellationToken cancellationToken)
        {
            return await _repo.DeleteCategoryAsync(request.Id);
        }
    }
}
