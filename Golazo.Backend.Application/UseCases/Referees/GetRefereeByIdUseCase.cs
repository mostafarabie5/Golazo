using AutoMapper;
using Golazo.Backend.Application.Dtos;
using Golazo.Backend.Application.Exceptions;
using Golazo.Backend.Application.Interfaces.UseCases.Referees;
using Golazo.Backend.Domain.Interfaces;

namespace Golazo.Backend.Application.UseCases.Referees
{
    public class GetRefereeByIdUseCase : IGetRefereeByIdUseCase
    {
        private readonly IRefereeRepository _refereeRepository;
        private readonly IMapper _mapper;

        public GetRefereeByIdUseCase(IRefereeRepository refereeRepository, IMapper mapper)
        {
            _refereeRepository = refereeRepository;
            _mapper = mapper;
        }

        public async Task<RefereeInfoDto> ExecuteAsync(Guid refereeId)
        {
            var referee = await _refereeRepository.FindOneAsync(predicate: r => r.Id == refereeId);
            if (referee == null)
            {
                throw new NotFoundException("Referee");
            }

            return _mapper.Map<RefereeInfoDto>(referee);
        }
    }
}
