using AutoMapper;
using Golazo.Backend.Application.Dtos;
using Golazo.Backend.Application.Interfaces;
using Golazo.Backend.Application.Interfaces.UseCases.Stadiums;
using Golazo.Backend.Domain.Entities;
using Golazo.Backend.Domain.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace Golazo.Backend.Application.UseCases.Stadiums
{
    public class CreateStadiumUseCase : ICreateStadiumUseCase
    {
        private readonly IStadiumRepository _stadiumRepository;
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IBackgroundTaskQueue _taskQueue;

        public CreateStadiumUseCase(IStadiumRepository stadiumRepository, IMapper mapper, IUnitOfWork unitOfWork, IBackgroundTaskQueue taskQueue)
        {
            _stadiumRepository = stadiumRepository;
            _mapper = mapper;
            _unitOfWork = unitOfWork;
            _taskQueue = taskQueue;
        }

        private static List<Seat> GenerateSeats(int numberOfRows, int seatsPerRow, Guid stadiumId)
        {
            List<Seat> seats = new List<Seat>();
            for (int i = 0; i < numberOfRows; i++)
            {
                for (int j = 0; j < seatsPerRow; j++)
                {
                    seats.Add(new Seat
                    {
                        StadiumId = stadiumId,
                        RowNumber = i,
                        SeatNumber = j
                    });
                }
            }

            return seats;
        }

        public async Task<StadiumInfoDto> ExecuteAsync(CreateStadiumDto createStadiumDto)
        {
            Stadium stadium = _mapper.Map<Stadium>(createStadiumDto);
            await _stadiumRepository.AddAsync(stadium);
            await _unitOfWork.SaveChangesAsync();

            Guid stadiumId = stadium.Id;

            _taskQueue.QueueBackgroundWorkItem(async (sp, token) =>
            {
                using var scope = sp.CreateScope();

                var seatRepository = scope.ServiceProvider.GetRequiredService<ISeatRepository>();
                var uow = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();

                List<Seat> seats = GenerateSeats(stadium.NumberOfRows, stadium.SeatsPerRow, stadiumId);

                await seatRepository.AddRangeAsync(seats);

                await uow.SaveChangesAsync();
            });

            return _mapper.Map<StadiumInfoDto>(stadium);
        }
    }
}
