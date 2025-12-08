using AutoMapper;
using Golazo.Backend.Application.Dtos;
using Golazo.Backend.Application.Exceptions;
using Golazo.Backend.Application.Interfaces;
using Golazo.Backend.Application.Utils;
using Golazo.Backend.Domain.Entities;
using Golazo.Backend.Domain.Enums;
using Golazo.Backend.Domain.Interfaces;
using Golazo.Backend.Domain.Settings;
using Microsoft.Extensions.Options;
using System.Linq.Expressions;

namespace Golazo.Backend.Application.UseCases
{
    public class AdminUseCase : IAdminUseCase
    {
        private readonly IMapper _mapper;
        private readonly IUserRepository _userRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IEmailService _emailService;
        private readonly FrontendSettings _frontendSettings;

        public AdminUseCase(IMapper mapper, IUserRepository userRepository, IUnitOfWork unitOfWork, IEmailService emailService, IOptions<FrontendSettings> frontendOptions)
        {
            _mapper = mapper;
            _userRepository = userRepository;
            _unitOfWork = unitOfWork;
            _emailService = emailService;
            _frontendSettings = frontendOptions.Value;
        }

        public async Task<PaginatedResultDto<UserInfoDto>> GetUnconfirmedAccount(UnconfirmedAccountFilterDto filter)
        {
            List<Guid> userIds = new List<Guid>();
            if (filter.Role != null)
            {
                List<AppUser> usersWithRole = await _userRepository.GetUserWithRole(filter.Role.ToString()!);
                userIds = usersWithRole.Select(user => user.Id).ToList();
            }


            Expression<Func<AppUser, bool>> predicate = u => (string.IsNullOrEmpty(filter.Email) || u.Email!.Contains(filter.Email)) &&
                (string.IsNullOrEmpty(filter.UserName) || (u.UserName != null && u.UserName!.Contains(filter.UserName))) &&
                (string.IsNullOrEmpty(filter.FirstName) || u.FirstName.Contains(filter.FirstName)) &&
                (string.IsNullOrEmpty(filter.LastName) || u.LastName.Contains(filter.LastName)) &&
                (filter.Gender == null || filter.Gender == u.Gender) &&
                (string.IsNullOrEmpty(filter.City) || (u.City.Contains(filter.City))) &&
                (filter.BirthDate == null || u.BirthDate.Equals(filter.BirthDate)) &&
                (string.IsNullOrEmpty(filter.Address) || (u.Address != null && u.Address.Contains(filter.Address))) &&
                (!userIds.Any() || userIds.Contains(u.Id)) &&
                (u.EmailConfirmed == false);

            var users = await _userRepository.GetAllAsync(
                predicate: predicate,
                tracking: false,
                page: filter.Page,
                count: filter.Count,
                orderBy: SortExpressions.OrderUnconfirmedAccount(filter.OrderBy),
                descending: filter.IsDescending);

            int totalCount = await _userRepository.GetCount(predicate);

            var result = new PaginatedResultDto<UserInfoDto>
            {
                Items = _mapper.Map<List<UserInfoDto>>(users),
                PageIndex = filter.Page,
                PageSize = filter.Count,
                TotalCount = totalCount,
            };

            return result;
        }
        public async Task ConfirmAccount(Guid userId)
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
        public async Task DeleteUser(Guid userId)
        {
            await _userRepository.DeleteAsync(predicate: u => u.Id == userId);
        }
        public async Task<PaginatedResultDto<UserInfoDto>> GetUsers(UserFilterDto filter)
        {
            List<Guid> userIds = new List<Guid>();
            if (filter.Role != null)
            {
                List<AppUser> usersWithRole = await _userRepository.GetUserWithRole(filter.Role.ToString()!);
                userIds = usersWithRole.Select(user => user.Id).ToList();
            }

            Expression<Func<AppUser, bool>> predicate = u => (string.IsNullOrEmpty(filter.Email) || u.Email!.Contains(filter.Email)) &&
                (string.IsNullOrEmpty(filter.UserName) || (u.UserName != null && u.UserName!.Contains(filter.UserName))) &&
                (string.IsNullOrEmpty(filter.FirstName) || u.FirstName.Contains(filter.FirstName)) &&
                (string.IsNullOrEmpty(filter.LastName) || u.LastName.Contains(filter.LastName)) &&
                (filter.Gender == null || filter.Gender == u.Gender) &&
                (string.IsNullOrEmpty(filter.City) || (u.City.Contains(filter.City))) &&
                (filter.BirthDate == null || u.BirthDate.Equals(filter.BirthDate)) &&
                (string.IsNullOrEmpty(filter.Address) || (u.Address != null && u.Address.Contains(filter.Address))) &&
                (!userIds.Any() || userIds.Contains(u.Id));

            var users = await _userRepository.GetAllAsync(
                predicate: predicate,
                tracking: false,
                page: filter.Page,
                count: filter.Count,
                orderBy: SortExpressions.OrderUnconfirmedAccount(filter.OrderBy),
                descending: filter.IsDescending);

            int totalCount = await _userRepository.GetCount(predicate);

            var userDtos = _mapper.Map<List<UserInfoDto>>(users);

            for (int i = 0; i < users.Count; i++)
            {
                var rolesStr = await _userRepository.GetUserRole(users[i]);

                userDtos[i].Roles = rolesStr
                    .Select(role => Enum.Parse<UserRoles>(role, true))
                    .ToList();
            }

            var result = new PaginatedResultDto<UserInfoDto>
            {
                Items = userDtos,
                PageIndex = filter.Page,
                PageSize = filter.Count,
                TotalCount = totalCount,
            };

            return result;
        }
        public async Task GetUserStats()
        {
            //int approvedUserCount = await _userRepository.GetCount(predicate: u => u.EmailConfirmed == true);
            //int managerCount = await _userRepository.GetCount(
            //    predicate:u=>u.UserRol)
        }
    }
}
