using Golazo.Backend.Application.Interfaces;
using Golazo.Backend.Domain.Interfaces;

namespace Golazo.Backend.Application.UseCases
{
    public class EventUseCase : IEventUseCase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IEventRepository _eventRepository;

        public EventUseCase(IUnitOfWork unitOfWork, IEventRepository eventRepository)
        {
            _unitOfWork = unitOfWork;
            _eventRepository = eventRepository;
        }
    }
}
