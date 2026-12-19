using AutoMapper;
using Golazo.Backend.Application.Dtos;
using Golazo.Backend.Application.Exceptions;
using Golazo.Backend.Application.Interfaces.UseCases.Stadiums;
using Golazo.Backend.Domain.Entities;
using Golazo.Backend.Domain.Interfaces;

namespace Golazo.Backend.Application.UseCases.Stadiums
{
    public class GetStadiumByIdUseCase : IGetStadiumByIdUseCase
    {
        private readonly IStadiumRepository _stadiumRepository;
        private readonly IMapper _mapper;

        public GetStadiumByIdUseCase(IStadiumRepository stadiumRepository, IMapper mapper)
        {
            _stadiumRepository = stadiumRepository;
            _mapper = mapper;
        }

        public async Task<StadiumInfoDto> ExecuteAsync(Guid stadiumId)
        {
            Stadium stadium = await _stadiumRepository.FindOneAsync(s => s.Id == stadiumId) ?? throw new NotFoundException("Stadium");

            return _mapper.Map<StadiumInfoDto>(stadium);
        }
    }
}
