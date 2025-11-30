using Asp.Versioning;
using Golazo.Backend.Application.Interfaces;
using Golazo.Backend.Presentation.Responses;
using Golazo.Backend.Application.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace Golazo.Backend.Presentation.Controllers
{
    [ApiVersion(1)]
    [ApiVersion(2)]
    [ApiController]
    [Route("api/v{v:apiVersion}/[controller]")]

    public class AuthController : ControllerBase
    {
        private readonly IAuthUseCase _authUseCase;

        public AuthController(IAuthUseCase authUseCase)
        {
            _authUseCase = authUseCase;
        }

        [HttpGet]
        [MapToApiVersion(1)]
        public async Task<IActionResult> Get()
        {
            return Ok(ApiResponse<UserInfoResponse>.SuccessResponse("Retrieved User Info Successfully", 200));
        }
        [HttpGet]
        [MapToApiVersion(2)]
        public async Task<IActionResult> GetV2()
        {
            return Ok("Version 2");
        }
    }
}
