using AutoMapper;
using Golazo.Backend.Application.Dtos;
using Golazo.Backend.Application.Dtos.Stadium;
using Golazo.Backend.Application.Exceptions;
using Golazo.Backend.Application.Interfaces;
using Golazo.Backend.Application.Utils;
using Golazo.Backend.Domain.Entities;
using Golazo.Backend.Domain.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System.Linq.Expressions;

namespace Golazo.Backend.Application.UseCases
{
    public class StadiumUseCase : IStadiumUseCase
    {
        private readonly IStadiumRepository _stadiumRespository;
        private readonly IMapper _mapper;
        private readonly ILogger<StadiumUseCase> _logger;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IBackgroundTaskQueue _taskQueue;


        public StadiumUseCase(IStadiumRepository stadiumRespository, IMapper mapper, ILogger<StadiumUseCase> logger, IUnitOfWork unitOfWork, IBackgroundTaskQueue taskQueue)
        {
            _stadiumRespository = stadiumRespository;
            _mapper = mapper;
            _logger = logger;
            _unitOfWork = unitOfWork;
            _taskQueue = taskQueue;
        }

        private List<Seat> GenerateSeats(int numberOfRows, int seatsPerRow, Guid stadiumId)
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
        public async Task<StadiumInfoDto> CreateStadiumAsync(CreateStadiumDto createStadiumDto)
        {
            Stadium stadium = _mapper.Map<Stadium>(createStadiumDto);
            await _stadiumRespository.AddAsync(stadium);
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
        public async Task<PaginatedResultDto<StadiumInfoDto>> GetStadiums(GetStadiumFilterDto filter)
        {
            Expression<Func<Stadium, bool>> predicate = s => (string.IsNullOrEmpty(filter.Name) || s.Name.Contains(filter.Name));

            var stadiums = await _stadiumRespository.GetAllAsync(
                predicate: predicate,
                orderBy: SortExpressions.OrderStadium(filter.OrderBy),
                descending: filter.Descending);

            int totalCount = await _stadiumRespository.GetCount(predicate);

            return new PaginatedResultDto<StadiumInfoDto>
            {
                Items = _mapper.Map<List<StadiumInfoDto>>(stadiums),
                PageIndex = filter.Page,
                PageSize = filter.PageSize,
                TotalCount = totalCount,
            };
        }
        public async Task<StadiumInfoDto> GetStadium(Guid stadiumId)
        {
            Stadium stadium = await _stadiumRespository.FindOneAsync(s => s.Id == stadiumId) ?? throw new NotFoundException("Stadium");

            return _mapper.Map<StadiumInfoDto>(stadium);
        }
        public async Task DeleteStadium(Guid stadiumId)
        {
            Stadium stadium = await _stadiumRespository.FindOneAsync(s => s.Id == stadiumId) ?? throw new NotFoundException("Stadium");
            _stadiumRespository.DeleteAsync(stadium);
            await _unitOfWork.SaveChangesAsync();
        }
    }
}
