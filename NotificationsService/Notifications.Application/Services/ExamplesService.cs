using Template.Domain.Entities;
using Template.Domain.Persistance;
using Template.Domain.Services;

namespace Template.Application.Services
{
    public class ExamplesService : BaseService<Example>
    {
        public ExamplesService(IUnitOfWork<ApplicationDbContext> unitOfWork) : base(unitOfWork)
        {
        }

    }
}
