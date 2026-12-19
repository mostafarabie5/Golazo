using AutoMapper;
using Golazo.Backend.Application.Dtos;
using Golazo.Backend.Application.Dtos.Stadium;
using Golazo.Backend.Application.Interfaces.UseCases.Stadiums;
using Golazo.Backend.Application.Utils;
using Golazo.Backend.Domain.Entities;
using Golazo.Backend.Domain.Interfaces;
using System.Linq.Expressions;

namespace Golazo.Backend.Application.UseCases.Stadiums
{
    public class GetStadiumsUseCase : IGetStadiumsUseCase
    {
        private readonly IStadiumRepository _stadiumRepository;
        private readonly IMapper _mapper;

        public GetStadiumsUseCase(IStadiumRepository stadiumRepository, IMapper mapper)
        {
            _stadiumRepository = stadiumRepository;
            _mapper = mapper;
        }

        public async Task<PaginatedResultDto<StadiumInfoDto>> ExecuteAsync(GetStadiumFilterDto filter)
        {
            Expression<Func<Stadium, bool>> predicate = s => (string.IsNullOrEmpty(filter.Name) || s.Name.Contains(filter.Name));

            var stadiums = await _stadiumRepository.GetAllAsync(
                predicate: predicate,
                orderBy: SortExpressions.OrderStadium(filter.OrderBy),
                descending: filter.Descending);

            int totalCount = await _stadiumRepository.GetCount(predicate);

            return new PaginatedResultDto<StadiumInfoDto>
            {
                Items = _mapper.Map<List<StadiumInfoDto>>(stadiums),
                PageIndex = filter.Page,
                PageSize = filter.PageSize,
                TotalCount = totalCount,
            };
        }
    }
}
