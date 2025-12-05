using Golazo.Backend.Domain.Entities;
using Golazo.Backend.Domain.Interfaces;

namespace Golazo.Backend.Infrastructure.Repositories
{
    public class LinesmanRepository : Repository<Linesman>, ILinesmanRepository
    {
        public LinesmanRepository(ApplicationDbContext context) : base(context)
        {

        }
    }
}
