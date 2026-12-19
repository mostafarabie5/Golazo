using Golazo.Backend.Application.Interfaces.UseCases.Admin;
using Golazo.Backend.Domain.Interfaces;

namespace Golazo.Backend.Application.UseCases.Admin
{
    public class DeleteUserUseCase : IDeleteUserUseCase
    {
        private readonly IUserRepository _userRepository;

        public DeleteUserUseCase(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task ExecuteAsync(Guid userId)
        {
            await _userRepository.DeleteAsync(predicate: u => u.Id == userId);
        }
    }
}
