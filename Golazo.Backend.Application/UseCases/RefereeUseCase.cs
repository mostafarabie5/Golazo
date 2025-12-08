using AutoMapper;
using Golazo.Backend.Application.Dtos;
using Golazo.Backend.Application.Exceptions;
using Golazo.Backend.Application.Interfaces;
using Golazo.Backend.Application.Utils;
using Golazo.Backend.Domain.Entities;
using Golazo.Backend.Domain.Interfaces;
using Microsoft.Extensions.Logging;
using System.Linq.Expressions;

namespace Golazo.Backend.Application.UseCases
{
    public class RefereeUseCase : IRefereeUseCase
    {
        private readonly IRefereeRepository _refereeRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<LinesmanUseCase> _logger;

        public RefereeUseCase(IRefereeRepository refereeRepository, IUnitOfWork unitOfWork, IMapper mapper, ILogger<LinesmanUseCase> logger)
        {
            _refereeRepository = refereeRepository;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<RefereeInfoDto> CreateReferee(CreateRefereeDto createRefereeDto)
        {
            Referee referee = _mapper.Map<Referee>(createRefereeDto);
            await _refereeRepository.AddAsync(referee);
            await _unitOfWork.SaveChangesAsync();
            return _mapper.Map<RefereeInfoDto>(referee);
        }
        public async Task<PaginatedResultDto<RefereeInfoDto>> GetReferee(GetRefereeFilterDto filter)
        {
            Expression<Func<Referee, bool>> predicate = r => (string.IsNullOrEmpty(filter.Name) || r.Name.Contains(filter.Name)) &&
            (filter.IsInternational == null || filter.IsInternational == r.IsInternational);

            var referees = await _refereeRepository.GetAllAsync(
                predicate: predicate,
                page: filter.Page,
                count: filter.PageSize,
                orderBy: SortExpressions.OrderReferees(filter.OrderBy),
                descending: filter.Descending
                );

            int totalCount = await _refereeRepository.GetCount(predicate);

            return new PaginatedResultDto<RefereeInfoDto>()
            {
                Items = _mapper.Map<List<RefereeInfoDto>>(referees),
                PageIndex = filter.Page,
                PageSize = filter.PageSize,
                TotalCount = totalCount,
            };
        }
        public async Task<RefereeInfoDto> GetReferee(Guid refereeId)
        {
            var referee = await _refereeRepository.FindOneAsync(predicate: r => r.Id == refereeId);
            if (referee == null)
            {
                throw new NotFoundException("Referee");
            }

            return _mapper.Map<RefereeInfoDto>(referee);
        }
        public async Task DeleteReferee(Guid refereeId)
        {
            var referee = await _refereeRepository.FindOneAsync(predicate: r => r.Id == refereeId, tracking: true);
            if (referee == null)
            {
                throw new NotFoundException("Referee");
            }
            _refereeRepository.DeleteAsync(referee);
            await _unitOfWork.SaveChangesAsync();
        }
    }
}
