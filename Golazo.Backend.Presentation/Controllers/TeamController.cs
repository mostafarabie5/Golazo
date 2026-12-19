using Asp.Versioning;
using AutoMapper;
using Golazo.Backend.Application.Dtos;
using Golazo.Backend.Presentation.Responses;
using Golazo.Backend.Presentation.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Golazo.Backend.Application.UseCases.Teams.CreateTeam;
using Golazo.Backend.Application.UseCases.Teams.DeleteTeam;
using Golazo.Backend.Application.UseCases.Teams.GetTeamById;
using Golazo.Backend.Application.UseCases.Teams.GetTeams;

namespace Golazo.Backend.Presentation.Controllers
{
    [ApiVersion(1)]
    [ApiController]
    [Route("api/v{v:apiVersion}/[controller]")]
    public class TeamController : ControllerBase
    {
        private readonly ICreateTeamUseCase _createTeamUseCase;
        private readonly IGetTeamsUseCase _getTeamsUseCase;
        private readonly IGetTeamByIdUseCase _getTeamByIdUseCase;
        private readonly IDeleteTeamUseCase _deleteTeamUseCase;
        private readonly IMapper _mapper;
        private readonly ILogger<TeamController> _logger;
        public TeamController(
            ICreateTeamUseCase createTeamUseCase,
            IGetTeamsUseCase getTeamsUseCase,
            IGetTeamByIdUseCase getTeamByIdUseCase,
            IDeleteTeamUseCase deleteTeamUseCase,
            IMapper mapper,
            ILogger<TeamController> logger)
        {
            _createTeamUseCase = createTeamUseCase;
            _getTeamsUseCase = getTeamsUseCase;
            _getTeamByIdUseCase = getTeamByIdUseCase;
            _deleteTeamUseCase = deleteTeamUseCase;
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
            var resultDto = await _createTeamUseCase.ExecuteAsync(_mapper.Map<CreateTeamDto>(body));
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
            var resultDto = await _getTeamsUseCase.ExecuteAsync(_mapper.Map<GetTeamFilterDto>(body));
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
            var resultDto = await _getTeamByIdUseCase.ExecuteAsync(teamId);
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
            await _deleteTeamUseCase.ExecuteAsync(teamId);
            return NoContent();
        }

    }
}
