using Asp.Versioning;
using AutoMapper;
using Golazo.Backend.Application.Dtos;
using Golazo.Backend.Application.Interfaces;
using Golazo.Backend.Application.UseCases;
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
    [Route("api/v{v:apiVersion}/[controller]")]

    public class RefereeController : ControllerBase
    {
        private readonly ILogger<RefereeController> _logger;
        private readonly IRefereeUseCase _refereeUseCase;
        private readonly IMapper _mapper;

        public RefereeController(ILogger<RefereeController> logger, IRefereeUseCase refereeUseCase, IMapper mapper)
        {
            _refereeUseCase = refereeUseCase;
            _logger = logger;
            _mapper = mapper;
        }

        [Authorize(Roles = "Manager")]
        [HttpPost]
        [Consumes("application/json")]
        [Produces("application/json")]
        [ProducesResponseType<RefereeInfoResponse>(StatusCodes.Status201Created)]
        [MapToApiVersion(1)]
        public async Task<IActionResult> CreateReferee([FromBody] CreateRefereeVm body)
        {
            var resultDto = await _refereeUseCase.CreateReferee(_mapper.Map<CreateRefereeDto>(body));
            return Created("",
                ApiResponse<RefereeInfoResponse>.SuccessResponse(
                    "Referee is created successfully",
                    StatusCodes.Status201Created,
                    _mapper.Map<RefereeInfoResponse>(resultDto)));
        }

        [HttpGet]
        [Produces("application/json")]
        [ProducesResponseType<PaginatedResultResponse<RefereeInfoResponse>>(StatusCodes.Status200OK)]
        [MapToApiVersion(1)]
        public async Task<IActionResult> GetReferees([FromQuery] GetRefereeFilterVm body)
        {
            var resultDto = await _refereeUseCase.GetReferee(_mapper.Map<GetRefereeFilterDto>(body));
            return Ok(
                ApiResponse<PaginatedResultResponse<RefereeInfoResponse>>.SuccessResponse(
                    "Successfully retrieving referees",
                    StatusCodes.Status200OK,
                    _mapper.Map<PaginatedResultResponse<RefereeInfoResponse>>(resultDto)));
        }

        [HttpGet("{refereeId}")]
        [Produces("application/json")]
        [ProducesResponseType<RefereeInfoResponse>(StatusCodes.Status200OK)]
        [MapToApiVersion(1)]
        public async Task<IActionResult> GetReferee([FromRoute] Guid refereeId)
        {
            var resultDto = await _refereeUseCase.GetReferee(refereeId);
            return Ok(
                ApiResponse<RefereeInfoResponse>.SuccessResponse(
                    "Successfully retrieving referee info",
                    StatusCodes.Status200OK,
                    _mapper.Map<RefereeInfoResponse>(resultDto)));
        }

        [Authorize(Roles = "Manager")]
        [HttpDelete("{refereeId}")]
        [Produces("application/json")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [MapToApiVersion(1)]
        public async Task<IActionResult> DeleteReferee([FromRoute] Guid refereeId)
        {
            await _refereeUseCase.DeleteReferee(refereeId);
            return NoContent();
        }
    }
}
