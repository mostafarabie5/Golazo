using Asp.Versioning;
using Golazo.Backend.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Golazo.Backend.Presentation.ViewModels;
using AutoMapper;
using Golazo.Backend.Application.Dtos;
using Golazo.Backend.Presentation.Responses;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.AspNetCore.Authorization;

namespace Golazo.Backend.Presentation.Controllers
{
    [ApiVersion(1)]
    [ApiController]
    [Route("api/v{v:apiVersion}/[controller]")]

    public class AuthController : ControllerBase
    {
        private readonly IAuthUseCase _authUseCase;
        private readonly ILogger<AuthController> _logger;
        private readonly IMapper _mapper;
        private readonly IConfiguration _configuration;

        public AuthController(IAuthUseCase authUseCase, ILogger<AuthController> logger, IMapper mapper, IConfiguration configuration)
        {
            _authUseCase = authUseCase;
            _logger = logger;
            _mapper = mapper;
            _configuration = configuration;
        }

        [HttpPost("signup")]
        [Consumes("application/json")]
        [Produces("application/json")]
        [ProducesResponseType<SignUpResponse>(StatusCodes.Status201Created)]
        [MapToApiVersion(1)]

        public async Task<IActionResult> SignUP(SignUpVM body)
        {
            var signupDto = await _authUseCase.RegisterFanAsync(_mapper.Map<SignUpDto>(body));

            return Created("", ApiResponse<SignUpResponse>.SuccessResponse(
                "The verficiation email has been sent",
                StatusCodes.Status200OK,
                _mapper.Map<SignUpResponse>(signupDto)));
        }

        [HttpPost("login")]
        [Consumes("application/json")]
        [Produces("application/json")]
        [ProducesResponseType<UserInfoResponse>(StatusCodes.Status200OK)]
        [MapToApiVersion(1)]

        public async Task<IActionResult> Login(LoginUserVM body)
        {
            var resultDto = await _authUseCase.LoginUser(_mapper.Map<LoginUserDto>(body));

            int expiredDuration = _configuration.GetValue<int>("Tokens:AuthTokenDays");

            var cookie = new CookieOptions
            {
                HttpOnly = true,
                Expires = DateTimeOffset.UtcNow.AddDays(expiredDuration),
                Secure = true,
                SameSite = SameSiteMode.Strict
            };

            HttpContext.Response.Cookies.Append("AccessToken", resultDto.Token!, cookie);
            return Ok(ApiResponse<UserInfoResponse>.SuccessResponse(
                "Login Successfully",
                StatusCodes.Status200OK,
                _mapper.Map<UserInfoResponse>(resultDto)));
        }

        [Authorize]
        [HttpPost("logout")]
        [Consumes("application/json")]
        [Produces("application/json")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [MapToApiVersion(1)]
        public IActionResult Logout()
        {
            HttpContext.Response.Cookies.Delete("AccessToken");
            return Ok();
        }
    }
}
