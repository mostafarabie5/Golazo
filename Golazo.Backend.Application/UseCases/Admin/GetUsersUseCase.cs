using AutoMapper;
using Golazo.Backend.Application.Dtos;
using Golazo.Backend.Application.Interfaces.UseCases.Admin;
using Golazo.Backend.Application.Utils;
using Golazo.Backend.Domain.Entities;
using Golazo.Backend.Domain.Enums;
using Golazo.Backend.Domain.Interfaces;
using System.Linq.Expressions;

namespace Golazo.Backend.Application.UseCases.Admin
{
    public class GetUsersUseCase : IGetUsersUseCase
    {
        private readonly IMapper _mapper;
        private readonly IUserRepository _userRepository;

        public GetUsersUseCase(IMapper mapper, IUserRepository userRepository)
        {
            _mapper = mapper;
            _userRepository = userRepository;
        }

        public async Task<PaginatedResultDto<UserInfoDto>> ExecuteAsync(UserFilterDto filter)
        {
            List<Guid> userIds = new List<Guid>();
            if (filter.Role != null)
            {
                List<User> usersWithRole = await _userRepository.GetUserWithRole(filter.Role.ToString()!);
                userIds = usersWithRole.Select(user => user.Id).ToList();
            }

            Expression<Func<User, bool>> predicate = UserFilterPredicates.Build(
                filter.Email, filter.UserName, filter.FirstName, filter.LastName, filter.Gender,
                filter.City, filter.BirthDate, filter.Address, userIds, onlyUnconfirmed: false);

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

            return new PaginatedResultDto<UserInfoDto>
            {
                Items = userDtos,
                PageIndex = filter.Page,
                PageSize = filter.Count,
                TotalCount = totalCount,
            };
        }
    }
}
