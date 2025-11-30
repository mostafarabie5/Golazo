using Golazo.Backend.Application.Interfaces;
using Golazo.Backend.Domain.Interfaces;

namespace Golazo.Backend.Application.UseCases
{
    public class AuthUseCase : IAuthUseCase
    {
        private readonly IUnitOfWork _unitOfWork;

        public AuthUseCase(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
    }
}
