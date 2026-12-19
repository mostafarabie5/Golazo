using Asp.Versioning;
using AutoMapper;
using Golazo.Backend.Application.Dtos;
using Golazo.Backend.Presentation.Responses;
using Golazo.Backend.Presentation.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Golazo.Backend.Application.UseCases.Linesmen.CreateLinesman;
using Golazo.Backend.Application.UseCases.Linesmen.DeleteLinesman;
using Golazo.Backend.Application.UseCases.Linesmen.GetLinesmanById;
using Golazo.Backend.Application.UseCases.Linesmen.GetLinesmen;

namespace Golazo.Backend.Presentation.Controllers
{
    [ApiController]
    [ApiVersion(1)]
    [Route("api/v{v:apiVersion}/[controller]")]
    public class LinesmanController : ControllerBase
    {
        private readonly ILogger<LinesmanController> _logger;
        private readonly ICreateLinesmanUseCase _createLinesmanUseCase;
        private readonly IGetLinesmenUseCase _getLinesmenUseCase;
        private readonly IGetLinesmanByIdUseCase _getLinesmanByIdUseCase;
        private readonly IDeleteLinesmanUseCase _deleteLinesmanUseCase;
        private readonly IMapper _mapper;

        public LinesmanController(
            ILogger<LinesmanController> logger,
            ICreateLinesmanUseCase createLinesmanUseCase,
            IGetLinesmenUseCase getLinesmenUseCase,
            IGetLinesmanByIdUseCase getLinesmanByIdUseCase,
            IDeleteLinesmanUseCase deleteLinesmanUseCase,
            IMapper mapper)
        {
            _createLinesmanUseCase = createLinesmanUseCase;
            _getLinesmenUseCase = getLinesmenUseCase;
            _getLinesmanByIdUseCase = getLinesmanByIdUseCase;
            _deleteLinesmanUseCase = deleteLinesmanUseCase;
            _logger = logger;
            _mapper = mapper;
        }

        [Authorize(Roles = "Manager")]
        [HttpPost]
        [Consumes("application/json")]
        [Produces("application/json")]
        [ProducesResponseType<LinesmanInfoResponse>(StatusCodes.Status201Created)]
        [MapToApiVersion(1)]
        public async Task<IActionResult> CreateLinesman([FromBody] CreateLinesmanVm body)
        {
            var resultDto = await _createLinesmanUseCase.ExecuteAsync(_mapper.Map<CreateLinesmanDto>(body));
            return Created("",
                ApiResponse<LinesmanInfoResponse>.SuccessResponse(
                    "Linesman is created successfully",
                    StatusCodes.Status201Created,
                    _mapper.Map<LinesmanInfoResponse>(resultDto)));
        }

        [HttpGet]
        [Produces("application/json")]
        [ProducesResponseType<PaginatedResultResponse<LinesmanInfoResponse>>(StatusCodes.Status200OK)]
        [MapToApiVersion(1)]
        public async Task<IActionResult> GetLinesmen([FromQuery] GetLinesmanFilterVm body)
        {
            var resultDto = await _getLinesmenUseCase.ExecuteAsync(_mapper.Map<GetLinesmanFilterDto>(body));
            return Ok(
                ApiResponse<PaginatedResultResponse<LinesmanInfoResponse>>.SuccessResponse(
                    "Successfully retrieving linesmen",
                    StatusCodes.Status200OK,
                    _mapper.Map<PaginatedResultResponse<LinesmanInfoResponse>>(resultDto)));
        }

        [HttpGet("{linesmanId}")]
        [Produces("application/json")]
        [ProducesResponseType<LinesmanInfoResponse>(StatusCodes.Status200OK)]
        [MapToApiVersion(1)]
        public async Task<IActionResult> GetLinesman([FromRoute] Guid linesmanId)
        {
            var resultDto = await _getLinesmanByIdUseCase.ExecuteAsync(linesmanId);
            return Ok(
                ApiResponse<LinesmanInfoResponse>.SuccessResponse(
                    "Successfully retrieving linesman info",
                    StatusCodes.Status200OK,
                    _mapper.Map<LinesmanInfoResponse>(resultDto)));
        }

        [Authorize(Roles = "Manager")]
        [HttpDelete("{linesmanId}")]
        [Produces("application/json")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [MapToApiVersion(1)]
        public async Task<IActionResult> DeleteLinesman([FromRoute] Guid linesmanId)
        {
            await _deleteLinesmanUseCase.ExecuteAsync(linesmanId);
            return NoContent();
        }
    }
}
