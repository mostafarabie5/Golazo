using AutoMapper;
using Golazo.Backend.Application.Dtos;
using Golazo.Backend.Application.Exceptions;
using Golazo.Backend.Application.Interfaces.UseCases.Reservations;
using Golazo.Backend.Domain.Entities;
using Golazo.Backend.Domain.Interfaces;
using System.Linq.Expressions;

namespace Golazo.Backend.Application.UseCases.Reservations
{
    public class GetReservationsUseCase : IGetReservationsUseCase
    {
        private readonly IUserRepository _userRepository;
        private readonly IReservationRepository _reservationRepository;
        private readonly IMapper _mapper;

        public GetReservationsUseCase(IUserRepository userRepository, IReservationRepository reservationRepository, IMapper mapper)
        {
            _userRepository = userRepository;
            _reservationRepository = reservationRepository;
            _mapper = mapper;
        }

        public async Task<PaginatedResultDto<ReservationInfoDto>> ExecuteAsync(Guid userId, ReservationFilterDto filter)
        {
            Expression<Func<Reservation, bool>> predicate = r => r.UserId == userId;

            var reservations = await _reservationRepository.GetAllAsync(
                predicate: predicate,
                page: filter.Page,
                count: filter.Count,
                includes: ReservationIncludes.Full());

            int totalCount = await _reservationRepository.GetCount(predicate);

            var userDto = _mapper.Map<UserInfoDto>(await _userRepository.FindByIdAsync(userId) ?? throw new NotFoundException("User"));
            var items = _mapper.Map<List<ReservationInfoDto>>(reservations);
            items.ForEach(i => i.User = userDto);

            return new PaginatedResultDto<ReservationInfoDto>
            {
                Items = items,
                PageIndex = filter.Page,
                PageSize = filter.Count,
                TotalCount = totalCount
            };
        }
    }
}
