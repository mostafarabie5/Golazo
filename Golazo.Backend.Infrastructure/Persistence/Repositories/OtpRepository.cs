using Golazo.Backend.Domain.Entities;
using Golazo.Backend.Domain.Interfaces;

namespace Golazo.Backend.Infrastructure.Persistence.Repositories
{
    public class OtpRepository : Repository<Otp>, IOtpRepository
    {
        public OtpRepository(ApplicationDbContext context) : base(context)
        {

        }
    }
}
