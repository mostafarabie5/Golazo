using Asp.Versioning;
using AutoMapper;
using Golazo.Backend.Application.Dtos;
using Golazo.Backend.Presentation.Responses;
using Golazo.Backend.Presentation.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Golazo.Backend.Application.UseCases.Reservations.CancelReservation;
using Golazo.Backend.Application.UseCases.Reservations.CreateReservation;
using Golazo.Backend.Application.UseCases.Reservations.GetReservationById;
using Golazo.Backend.Application.UseCases.Reservations.GetReservations;

namespace Golazo.Backend.Presentation.Controllers
{
    [ApiVersion(1)]
    [ApiController]
    [Route("api/v{v:apiVersion}/[controller]")]
    public class ReservationController : ControllerBase
    {
        private readonly ICreateReservationUseCase _createReservationUseCase;
        private readonly ICancelReservationUseCase _cancelReservationUseCase;
        private readonly IGetReservationsUseCase _getReservationsUseCase;
        private readonly IGetReservationByIdUseCase _getReservationByIdUseCase;
        private readonly IMapper _mapper;

        public ReservationController(
            ICreateReservationUseCase createReservationUseCase,
            ICancelReservationUseCase cancelReservationUseCase,
            IGetReservationsUseCase getReservationsUseCase,
            IGetReservationByIdUseCase getReservationByIdUseCase,
            IMapper mapper)
        {
            _createReservationUseCase = createReservationUseCase;
            _cancelReservationUseCase = cancelReservationUseCase;
            _getReservationsUseCase = getReservationsUseCase;
            _getReservationByIdUseCase = getReservationByIdUseCase;
            _mapper = mapper;
        }

        [Authorize(Roles = "Fan")]
        [HttpPost]
        [Consumes("application/json")]
        [Produces("application/json")]
        [ProducesResponseType<ReservationInfoResponse>(StatusCodes.Status201Created)]
        [MapToApiVersion(1)]
        public async Task<IActionResult> CreateReservation(CreateReservationVm body)
        {
            Guid userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var createReservationDto = _mapper.Map<CreateReservationDto>(body);
            createReservationDto.UserId = userId;
            var resultDto = await _createReservationUseCase.ExecuteAsync(createReservationDto);
            return Created("", ApiResponse<ReservationInfoResponse>.SuccessResponse("", StatusCodes.Status201Created, _mapper.Map<ReservationInfoResponse>(resultDto)));
        }

        [Authorize(Roles = "Fan")]
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [MapToApiVersion(1)]
        public async Task<IActionResult> CancelReservation([FromRoute] Guid id)
        {
            Guid userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            await _cancelReservationUseCase.ExecuteAsync(userId, id);
            return NoContent();
        }


        [Authorize(Roles = "Fan")]
        [HttpGet]
        [Produces("application/json")]
        [ProducesResponseType<PaginatedResultResponse<ReservationInfoResponse>>(StatusCodes.Status200OK)]
        [MapToApiVersion(1)]
        public async Task<IActionResult> GetReservation([FromQuery] ReservationFilterVm body)
        {
            Guid userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var resultDto = await _getReservationsUseCase.ExecuteAsync(userId, _mapper.Map<ReservationFilterDto>(body));
            return Ok(ApiResponse<PaginatedResultResponse<ReservationInfoResponse>>.SuccessResponse(
                "",
                StatusCodes.Status200OK,
                _mapper.Map<PaginatedResultResponse<ReservationInfoResponse>>(resultDto)));
        }

        [Authorize(Roles = "Fan")]
        [HttpGet("{reservationId}")]
        [Produces("application/json")]
        [ProducesResponseType<ReservationInfoResponse>(StatusCodes.Status200OK)]
        [MapToApiVersion(1)]
        public async Task<IActionResult> GetReservationById([FromRoute] Guid reservationId)
        {
            Guid userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var resultDto = await _getReservationByIdUseCase.ExecuteAsync(userId, reservationId);
            return Ok(ApiResponse<ReservationInfoResponse>.SuccessResponse(
                "",
                StatusCodes.Status200OK,
                _mapper.Map<ReservationInfoResponse>(resultDto)));
        }
    }
}
