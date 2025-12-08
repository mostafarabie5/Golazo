using Asp.Versioning;
using AutoMapper;
using Golazo.Backend.Application.Dtos;
using Golazo.Backend.Application.Dtos.Stadium;
using Golazo.Backend.Application.Interfaces;
using Golazo.Backend.Presentation.Responses;
using Golazo.Backend.Presentation.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace Golazo.Backend.Presentation.Controllers
{
    [ApiController]
    [ApiVersion(1)]
    [Route("api/v{v:apiversion}/[controller]")]
    public class StadiumController : ControllerBase
    {
        private readonly IStadiumUseCase _stadiumUseCase;
        private readonly IMapper _mapper;
        private readonly ILogger<StadiumController> _logger;

        public StadiumController(IStadiumUseCase stadiumUseCase, IMapper mapper, ILogger<StadiumController> logger)
        {
            _stadiumUseCase = stadiumUseCase;
            _mapper = mapper;
            _logger = logger;
        }

        [Authorize(Roles = "Manager")]
        [HttpPost]
        [Consumes("application/json")]
        [Produces("application/json")]
        [ProducesResponseType<StadiumInfoResponse>(StatusCodes.Status201Created)]
        [MapToApiVersion(1)]
        public async Task<IActionResult> CreateStadium([FromBody] CreateStadiumVm body)
        {
            var resultDto = await _stadiumUseCase.CreateStadiumAsync(_mapper.Map<CreateStadiumDto>(body));

            return Created("",
                ApiResponse<StadiumInfoResponse>.SuccessResponse(
                    "Stadium Created Successfully",
                    StatusCodes.Status201Created,
                    _mapper.Map<StadiumInfoResponse>(resultDto)));
        }

        [HttpGet]
        [Produces("application/json")]
        [ProducesResponseType<PaginatedResultResponse<StadiumInfoResponse>>(StatusCodes.Status200OK)]
        [MapToApiVersion(1)]
        public async Task<IActionResult> GetStadiums([FromQuery] GetStadiumsFilterVm body)
        {
            var resultDto = await _stadiumUseCase.GetStadiums(_mapper.Map<GetStadiumFilterDto>(body));
            return Ok(ApiResponse<PaginatedResultResponse<StadiumInfoResponse>>.SuccessResponse(
                "Retrieving Stadiums Successfully",
                StatusCodes.Status200OK,
                _mapper.Map<PaginatedResultResponse<StadiumInfoResponse>>(resultDto)));
        }

        [HttpGet("{stadiumId}")]
        [Produces("application/json")]
        [ProducesResponseType<StadiumInfoResponse>(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [MapToApiVersion(1)]
        public async Task<IActionResult> GetStadium([FromRoute] Guid stadiumId)
        {
            var resultDto = await _stadiumUseCase.GetStadium(stadiumId);
            return Ok(ApiResponse<StadiumInfoResponse>.SuccessResponse("Getting Stadium Succesfully", StatusCodes.Status200OK, _mapper.Map<StadiumInfoResponse>(resultDto)));
        }

        [Authorize(Roles = "Manager")]
        [HttpDelete("{stadiumId}")]
        [Produces("application/json")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [MapToApiVersion(1)]
        public async Task<IActionResult> DeleteStadium([FromRoute] Guid stadiumId)
        {
            await _stadiumUseCase.DeleteStadium(stadiumId);
            return NoContent();
        }
    }
}
