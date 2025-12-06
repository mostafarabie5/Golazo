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
using System.Security.Claims;

namespace Golazo.Backend.Presentation.Controllers
{
    [ApiVersion(1)]
    [ApiController]
    [Route("api/v{v:apiVersion}/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly IMapper _mapper;
        private readonly ILogger<UserController> _logger;
        private readonly IUserUseCase _userUseCase;

        public UserController(IMapper mapper, ILogger<UserController> logger, IUserUseCase userUseCase)
        {
            _mapper = mapper;
            _logger = logger;
            _userUseCase = userUseCase;
        }

        [Authorize]
        [HttpPut]
        [Consumes("application/json")]
        [Produces("application/json")]
        [ProducesResponseType<UserInfoResponse>(StatusCodes.Status200OK)]
        [MapToApiVersion(1)]
        public async Task<IActionResult> UpdateUserInfo([FromBody] UpdateUserInfoVm body)
        {
            Guid userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var resultDto = await _userUseCase.UpdateUserInfo(userId, _mapper.Map<UpdateUserInfoDto>(body));
            return Ok(ApiResponse<UserInfoResponse>.SuccessResponse("Update the info successfully", StatusCodes.Status200OK, _mapper.Map<UserInfoResponse>(resultDto)));
        }

        [Authorize]
        [HttpGet]
        [Produces("application/json")]
        [ProducesResponseType<UserInfoResponse>(StatusCodes.Status200OK)]
        [MapToApiVersion(1)]
        public async Task<IActionResult> GetUserInfo()
        {
            Guid userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var resultDto = await _userUseCase.GetUserInfo(userId);
            return Ok(ApiResponse<UserInfoResponse>.SuccessResponse("Update the info successfully", StatusCodes.Status200OK, _mapper.Map<UserInfoResponse>(resultDto)));
        }
    }
}
