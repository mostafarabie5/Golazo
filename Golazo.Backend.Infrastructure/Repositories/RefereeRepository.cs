using Golazo.Backend.Domain.Entities;
using Golazo.Backend.Domain.Interfaces;

namespace Golazo.Backend.Infrastructure.Repositories
{
    public class RefereeRepository : Repository<Referee>, IRefereeRepository
    {
        public RefereeRepository(ApplicationDbContext context) : base(context)
        {

        }
    }
}
