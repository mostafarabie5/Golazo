using Asp.Versioning;
using AutoMapper;
using Golazo.Backend.Application.Dtos;
using Golazo.Backend.Application.Interfaces;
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
    public class TeamController : ControllerBase
    {
        private readonly ITeamUseCase _teamUseCase;
        private readonly IMapper _mapper;
        private readonly ILogger<TeamController> _logger;
        public TeamController(ITeamUseCase teamUseCase, IMapper mapper, ILogger<TeamController> logger)
        {
            _teamUseCase = teamUseCase;
            _mapper = mapper;
            _logger = logger;
        }

        [Authorize(Roles = "Manager")]
        [HttpPost]
        [Consumes("application/json")]
        [Produces("application/json")]
        [ProducesResponseType<TeamInfoResponse>(StatusCodes.Status201Created)]
        public async Task<IActionResult> CreateTeam([FromBody] CreateTeamVm body)
        {
            var resultDto = await _teamUseCase.CreateTeam(_mapper.Map<CreateTeamDto>(body));
            return Created("", ApiResponse<TeamInfoResponse>.SuccessResponse(
                "Team Created Successfully",
                StatusCodes.Status201Created,
                _mapper.Map<TeamInfoResponse>(resultDto)));
        }

        [HttpGet]
        [Consumes("application/json")]
        [Produces("application/json")]
        [ProducesResponseType<PaginatedResultResponse<TeamInfoResponse>>(StatusCodes.Status201Created)]
        public async Task<IActionResult> GetTeams([FromQuery] GetTeamFilterVm body)
        {
            var resultDto = await _teamUseCase.GetTeam(_mapper.Map<GetTeamFilterDto>(body));
            return Ok(ApiResponse<PaginatedResultResponse<TeamInfoResponse>>.SuccessResponse(
                "",
                StatusCodes.Status200OK,
                _mapper.Map<PaginatedResultResponse<TeamInfoResponse>>(resultDto)));
        }

        [HttpGet("{teamId}")]
        [Consumes("application/json")]
        [Produces("application/json")]
        [ProducesResponseType<TeamInfoResponse>(StatusCodes.Status201Created)]
        public async Task<IActionResult> GetTeam(Guid teamId)
        {
            var resultDto = await _teamUseCase.GetTeam(teamId);
            return Ok(ApiResponse<TeamInfoResponse>.SuccessResponse(
                "",
                StatusCodes.Status200OK,
                _mapper.Map<TeamInfoResponse>(resultDto)));
        }

        [Authorize(Roles = "Manager")]
        [HttpDelete("{teamId}")]
        [Produces("application/json")]
        [ProducesResponseType<TeamInfoResponse>(StatusCodes.Status204NoContent)]
        public async Task<IActionResult> DeleteTeam([FromRoute] Guid teamId)
        {
            _logger.LogInformation("Deleting team with ID: {TeamId}", teamId);
            await _teamUseCase.DeleteTeam(teamId);
            return NoContent();
        }

    }
}
