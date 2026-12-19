using Golazo.Backend.Domain.Entities;
using Golazo.Backend.Domain.Interfaces;

namespace Golazo.Backend.Infrastructure.Persistence.Repositories
{
    public class ReservationRepository : Repository<Reservation>, IReservationRepository
    {
        public ReservationRepository(ApplicationDbContext context) : base(context)
        {

        }
    }
}
