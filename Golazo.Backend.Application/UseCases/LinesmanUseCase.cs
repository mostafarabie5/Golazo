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
    public class LinesmanUseCase : ILinesmanUseCase
    {
        private readonly ILinesmanRepository _linesmanRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<LinesmanUseCase> _logger;
        private readonly IMapper _mapper;

        public LinesmanUseCase(ILinesmanRepository linesmanRepository, IUnitOfWork unitOfWork, ILogger<LinesmanUseCase> logger, IMapper mapper)
        {
            _linesmanRepository = linesmanRepository;
            _unitOfWork = unitOfWork;
            _logger = logger;
            _mapper = mapper;
        }

        public async Task<LinesmanInfoDto> CreateLinesman(CreateLinesmanDto createlinesmanDto)
        {
            Linesman linesman = _mapper.Map<Linesman>(createlinesmanDto);
            await _linesmanRepository.AddAsync(linesman);
            await _unitOfWork.SaveChangesAsync();
            return _mapper.Map<LinesmanInfoDto>(linesman);
        }
        public async Task<PaginatedResultDto<LinesmanInfoDto>> GetLinesman(GetLinesmanFilterDto filter)
        {
            Expression<Func<Linesman, bool>> predicate = r => (string.IsNullOrEmpty(filter.Name) || r.Name.Contains(filter.Name)) &&
            (filter.IsInternational == null || filter.IsInternational == r.IsInternational);

            var linesmen = await _linesmanRepository.GetAllAsync(
                predicate: predicate,
                page: filter.Page,
                count: filter.PageSize,
                orderBy: SortExpressions.OrderLinesman(filter.OrderBy),
                descending: filter.Descending
                );

            int totalCount = await _linesmanRepository.GetCount(predicate);

            return new PaginatedResultDto<LinesmanInfoDto>()
            {
                Items = _mapper.Map<List<LinesmanInfoDto>>(linesmen),
                PageIndex = filter.Page,
                PageSize = filter.PageSize,
                TotalCount = totalCount,
            };
        }
        public async Task<LinesmanInfoDto> GetLinesman(Guid linesmanId)
        {
            var linesman = await _linesmanRepository.FindOneAsync(predicate: r => r.Id == linesmanId);
            if (linesman == null)
            {
                throw new NotFoundException("Linesman");
            }

            return _mapper.Map<LinesmanInfoDto>(linesman);
        }
        public async Task DeleteLinesman(Guid linesmanId)
        {
            var linesman = await _linesmanRepository.FindOneAsync(predicate: r => r.Id == linesmanId, tracking: true);
            if (linesman == null)
            {
                throw new NotFoundException("Referee");
            }
            _linesmanRepository.DeleteAsync(linesman);
            await _unitOfWork.SaveChangesAsync();
        }
    }
}
