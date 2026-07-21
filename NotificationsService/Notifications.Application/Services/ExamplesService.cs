using Notifications.Domain.Entities;
using Notifications.Domain.Persistance;
using Notifications.Domain.Services;

namespace Notifications.Application.Services
{
    public class ExamplesService : BaseService<Notification>
    {
        public ExamplesService(IUnitOfWork<ApplicationDbContext> unitOfWork) : base(unitOfWork)
        {
        }

    }
}
