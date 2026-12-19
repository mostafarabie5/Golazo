using Asp.Versioning;
using AutoMapper;
using Golazo.Backend.Application.Dtos;
using Golazo.Backend.Presentation.Responses;
using Golazo.Backend.Presentation.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Golazo.Backend.Application.UseCases.Matches.CreateMatch;
using Golazo.Backend.Application.UseCases.Matches.DeleteMatch;
using Golazo.Backend.Application.UseCases.Matches.GetMatchById;
using Golazo.Backend.Application.UseCases.Matches.GetMatches;
using Golazo.Backend.Application.UseCases.Matches.UpdateMatch;

namespace Golazo.Backend.Presentation.Controllers
{
    [ApiVersion(1)]
    [ApiController]
    [Route("api/v{v:apiVersion}/[controller]")]
    public class MatchController : ControllerBase
    {
        private readonly ILogger<AdminContorller> _logger;
        private readonly IMapper _mapper;
        private readonly ICreateMatchUseCase _createMatchUseCase;
        private readonly IUpdateMatchUseCase _updateMatchUseCase;
        private readonly IGetMatchesUseCase _getMatchesUseCase;
        private readonly IGetMatchByIdUseCase _getMatchByIdUseCase;
        private readonly IDeleteMatchUseCase _deleteMatchUseCase;
        public MatchController(
            ILogger<AdminContorller> logger,
            IMapper mapper,
            ICreateMatchUseCase createMatchUseCase,
            IUpdateMatchUseCase updateMatchUseCase,
            IGetMatchesUseCase getMatchesUseCase,
            IGetMatchByIdUseCase getMatchByIdUseCase,
            IDeleteMatchUseCase deleteMatchUseCase)
        {
            _logger = logger;
            _mapper = mapper;
            _createMatchUseCase = createMatchUseCase;
            _updateMatchUseCase = updateMatchUseCase;
            _getMatchesUseCase = getMatchesUseCase;
            _getMatchByIdUseCase = getMatchByIdUseCase;
            _deleteMatchUseCase = deleteMatchUseCase;
        }

        [Authorize(Roles = "Manager")]
        [HttpPost]
        [Consumes("application/json")]
        [Produces("application/json")]
        [ProducesResponseType<MatchInfoResponse>(StatusCodes.Status201Created)]
        [MapToApiVersion(1)]
        public async Task<IActionResult> CreateMatch(CreateMatchVm body)
        {
            var resultDto = await _createMatchUseCase.ExecuteAsync(_mapper.Map<CreateMatchDto>(body));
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
            var resultDto = await _updateMatchUseCase.ExecuteAsync(matchId, _mapper.Map<CreateMatchDto>(body));
            return Created("", ApiResponse<MatchInfoResponse>.SuccessResponse("", StatusCodes.Status200OK, _mapper.Map<MatchInfoResponse>(resultDto)));
        }

        [HttpGet]
        [Produces("application/json")]
        [ProducesResponseType<PaginatedResultResponse<MatchInfoResponse>>(StatusCodes.Status200OK)]
        [MapToApiVersion(1)]
        public async Task<IActionResult> GetMatches([FromQuery] GetMatchFilterVm body)
        {
            var resultDto = await _getMatchesUseCase.ExecuteAsync(_mapper.Map<GetMatchFilterDto>(body));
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
            var resultDto = await _getMatchByIdUseCase.ExecuteAsync(matchId);
            return Ok(ApiResponse<MatchInfoResponse>.SuccessResponse("", StatusCodes.Status200OK, _mapper.Map<MatchInfoResponse>(resultDto)));
        }

        [Authorize(Roles = "Manager")]
        [HttpDelete("{matchId}")]
        [Produces("application/json")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [MapToApiVersion(1)]
        public async Task<IActionResult> DeleteMatch([FromRoute] Guid matchId)
        {
            await _deleteMatchUseCase.ExecuteAsync(matchId);
            return NoContent();
        }
    }
}
