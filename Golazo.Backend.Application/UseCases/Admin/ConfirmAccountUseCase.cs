using Golazo.Backend.Application.Exceptions;
using Golazo.Backend.Application.Interfaces;
using Golazo.Backend.Application.Interfaces.UseCases.Admin;
using Golazo.Backend.Application.Utils;
using Golazo.Backend.Domain.Interfaces;

namespace Golazo.Backend.Application.UseCases.Admin
{
    public class ConfirmAccountUseCase : IConfirmAccountUseCase
    {
        private readonly IUserRepository _userRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IEmailService _emailService;
        private readonly IFrontendSettings _frontendSettings;

        public ConfirmAccountUseCase(IUserRepository userRepository, IUnitOfWork unitOfWork, IEmailService emailService, IFrontendSettings frontendSettings)
        {
            _userRepository = userRepository;
            _unitOfWork = unitOfWork;
            _emailService = emailService;
            _frontendSettings = frontendSettings;
        }

        public async Task ExecuteAsync(Guid userId)
        {
            var user = await _userRepository.FindByIdAsync(userId);
            if (user == null)
            {
                throw new NotFoundException("User");
            }

            user.EmailConfirmed = true;

            var roles = await _userRepository.GetUserRole(user);

            string emailBody = EmailTemplates.GetAdminApprovalEmail(user.FirstName, roles.First(), _frontendSettings.LoginPageLink, DateTimeOffset.UtcNow.Year);
            await _emailService.SendAdminApprovalEmail(user.Email!, emailBody);

            _userRepository.Update(user);
            await _unitOfWork.SaveChangesAsync();
        }
    }
}
