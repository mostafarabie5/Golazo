using AutoMapper;
using Golazo.Backend.Application.Dtos;
using Golazo.Backend.Application.Exceptions;
using Golazo.Backend.Application.Interfaces;
using Golazo.Backend.Domain.Interfaces;
using Microsoft.Extensions.Logging;

namespace Golazo.Backend.Application.UseCases
{
    public class SeatUseCase : ISeatUseCase
    {
        private readonly ISeatRepository _seatRepository;
        private readonly IMatchRepository _matchRepository;
        private readonly IReservationRepository _reservationRepository;
        private readonly IUnitOfWork _unitOfWork;
        private ILogger<SeatUseCase> _logger;
        private readonly IMapper _mapper;

        public SeatUseCase(ISeatRepository seatRepository, IMatchRepository matchRepository, IReservationRepository reservationRepository, IUnitOfWork unitOfWork, ILogger<SeatUseCase> logger, IMapper mapper)
        {
            _seatRepository = seatRepository;
            _matchRepository = matchRepository;
            _reservationRepository = reservationRepository;
            _unitOfWork = unitOfWork;
            _logger = logger;
            _mapper = mapper;
        }
    }
}
