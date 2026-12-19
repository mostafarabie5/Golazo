using AutoMapper;
using Golazo.Backend.Application.Dtos;
using Golazo.Backend.Application.Exceptions;
using Golazo.Backend.Application.Interfaces.UseCases.Linesmen;
using Golazo.Backend.Domain.Interfaces;

namespace Golazo.Backend.Application.UseCases.Linesmen
{
    public class GetLinesmanByIdUseCase : IGetLinesmanByIdUseCase
    {
        private readonly ILinesmanRepository _linesmanRepository;
        private readonly IMapper _mapper;

        public GetLinesmanByIdUseCase(ILinesmanRepository linesmanRepository, IMapper mapper)
        {
            _linesmanRepository = linesmanRepository;
            _mapper = mapper;
        }

        public async Task<LinesmanInfoDto> ExecuteAsync(Guid linesmanId)
        {
            var linesman = await _linesmanRepository.FindOneAsync(predicate: r => r.Id == linesmanId);
            if (linesman == null)
            {
                throw new NotFoundException("Linesman");
            }

            return _mapper.Map<LinesmanInfoDto>(linesman);
        }
    }
}
