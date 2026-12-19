using AutoMapper;
using Golazo.Backend.Application.Dtos;
using Golazo.Backend.Application.Interfaces.UseCases.Referees;
using Golazo.Backend.Domain.Entities;
using Golazo.Backend.Domain.Interfaces;

namespace Golazo.Backend.Application.UseCases.Referees
{
    public class CreateRefereeUseCase : ICreateRefereeUseCase
    {
        private readonly IRefereeRepository _refereeRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public CreateRefereeUseCase(IRefereeRepository refereeRepository, IUnitOfWork unitOfWork, IMapper mapper)
        {
            _refereeRepository = refereeRepository;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<RefereeInfoDto> ExecuteAsync(CreateRefereeDto createRefereeDto)
        {
            Referee referee = _mapper.Map<Referee>(createRefereeDto);
            await _refereeRepository.AddAsync(referee);
            await _unitOfWork.SaveChangesAsync();
            return _mapper.Map<RefereeInfoDto>(referee);
        }
    }
}
