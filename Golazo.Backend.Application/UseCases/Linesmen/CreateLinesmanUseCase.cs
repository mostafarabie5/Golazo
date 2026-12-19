using AutoMapper;
using Golazo.Backend.Application.Dtos;
using Golazo.Backend.Application.Interfaces.UseCases.Linesmen;
using Golazo.Backend.Domain.Entities;
using Golazo.Backend.Domain.Interfaces;

namespace Golazo.Backend.Application.UseCases.Linesmen
{
    public class CreateLinesmanUseCase : ICreateLinesmanUseCase
    {
        private readonly ILinesmanRepository _linesmanRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public CreateLinesmanUseCase(ILinesmanRepository linesmanRepository, IUnitOfWork unitOfWork, IMapper mapper)
        {
            _linesmanRepository = linesmanRepository;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<LinesmanInfoDto> ExecuteAsync(CreateLinesmanDto createLinesmanDto)
        {
            Linesman linesman = _mapper.Map<Linesman>(createLinesmanDto);
            await _linesmanRepository.AddAsync(linesman);
            await _unitOfWork.SaveChangesAsync();
            return _mapper.Map<LinesmanInfoDto>(linesman);
        }
    }
}
