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
    [ApiVersion(1)]
    [ApiController]
    [Route("api/v{v:apiVersion}/[controller]")]
    public class MatchController : ControllerBase
    {
        private readonly ILogger<AdminContorller> _logger;
        private readonly IMapper _mapper;
        private readonly IMatchUseCase _matchUseCase;
        public MatchController(ILogger<AdminContorller> logger, IMapper mapper, IMatchUseCase matchUseCase)
        {
            _logger = logger;
            _mapper = mapper;
            _matchUseCase = matchUseCase;
        }

        [Authorize(Roles = "Manager")]
        [HttpPost]
        [Consumes("application/json")]
        [Produces("application/json")]
        [ProducesResponseType<MatchInfoResponse>(StatusCodes.Status201Created)]
        [MapToApiVersion(1)]
        public async Task<IActionResult> CreateMatch(CreateMatchVm body)
        {
            var resultDto = await _matchUseCase.CreateMatch(_mapper.Map<CreateMatchDto>(body));
            return Created("", ApiResponse<MatchInfoResponse>.SuccessResponse("", StatusCodes.Status201Created, _mapper.Map<MatchInfoResponse>(resultDto)));
        }

        [Authorize(Roles = "Manager")]
        [HttpPut("{matchId}")]
        [Consumes("application/json")]
        [Produces("application/json")]
        [ProducesResponseType<MatchInfoResponse>(StatusCodes.Status200OK)]
        [MapToApiVersion(1)]
        public async Task<IActionResult> UpdateMatch([FromRoute] Guid matchId, [FromBody] CreateMatchVm body)
        {
            var resultDto = await _matchUseCase.UpdateMatch(matchId, _mapper.Map<CreateMatchDto>(body));
            return Created("", ApiResponse<MatchInfoResponse>.SuccessResponse("", StatusCodes.Status200OK, _mapper.Map<MatchInfoResponse>(resultDto)));
        }

        [HttpGet]
        [Produces("application/json")]
        [ProducesResponseType<PaginatedResultResponse<MatchInfoResponse>>(StatusCodes.Status200OK)]
        [MapToApiVersion(1)]
        public async Task<IActionResult> GetMatches([FromQuery] GetMatchFilterVm body)
        {
            var resultDto = await _matchUseCase.GetMatch(_mapper.Map<GetMatchFilterDto>(body));
            return Ok(ApiResponse<PaginatedResultResponse<MatchInfoResponse>>.SuccessResponse(
                "",
                StatusCodes.Status200OK,
                _mapper.Map<PaginatedResultResponse<MatchInfoResponse>>(resultDto)));
        }

        [HttpGet("{matchId}")]
        [Produces("application/json")]
        [ProducesResponseType<MatchInfoResponse>(StatusCodes.Status200OK)]
        [MapToApiVersion(1)]
        public async Task<IActionResult> GetMatch([FromRoute] Guid matchId)
        {
            var resultDto = await _matchUseCase.GetMatch(matchId);
            return Ok(ApiResponse<MatchInfoResponse>.SuccessResponse("", StatusCodes.Status200OK, _mapper.Map<MatchInfoResponse>(resultDto)));
        }

        [Authorize(Roles = "Manager")]
        [HttpDelete("{matchId}")]
        [Produces("application/json")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [MapToApiVersion(1)]
        public async Task<IActionResult> DeleteMatch([FromRoute] Guid matchId)
        {
            await _matchUseCase.DeleteMatch(matchId);
            return NoContent();
        }
    }
}
