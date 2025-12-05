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
using Golazo.Backend.Presentation.ViewModels.Auth;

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

        [HttpPost("signup-fan")]
        [Consumes("application/json")]
        [Produces("application/json")]
        [ProducesResponseType<SignUpResponse>(StatusCodes.Status201Created)]
        [MapToApiVersion(1)]
        public async Task<IActionResult> RegisterFanUser(SignUpVM body)
        {
            var signupDto = await _authUseCase.RegisterFanAsync(_mapper.Map<SignUpDto>(body));

            return Created("", ApiResponse<SignUpResponse>.SuccessResponse(
                "The verficiation email has been sent",
                StatusCodes.Status200OK,
                _mapper.Map<SignUpResponse>(signupDto)));
        }

        [HttpPost("signup-manager")]
        [Consumes("application/json")]
        [Produces("application/json")]
        [ProducesResponseType<SignUpResponse>(StatusCodes.Status201Created)]
        [MapToApiVersion(1)]
        public async Task<IActionResult> RegisterManagerUser(SignUpVM body)
        {
            var signupDto = await _authUseCase.RegisterManagerAsync(_mapper.Map<SignUpDto>(body));

            return Created("", ApiResponse<SignUpResponse>.SuccessResponse(
                "The account has been created. Please wait until admin approval",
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
            var resultDto = await _authUseCase.LoginUserAsync(_mapper.Map<LoginUserDto>(body));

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

        [HttpPatch("confirm-email")]
        [Consumes("application/json")]
        [Produces("application/json")]
        [ProducesResponseType<UserInfoResponse>(StatusCodes.Status200OK)]
        [MapToApiVersion(1)]
        public async Task<IActionResult> ConfirmEmail(ConfirmEmailVm body)
        {
            var resultDto = await _authUseCase.ConfirmEmailAsync(_mapper.Map<ConfirmEmailDto>(body));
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
                "Confirming Email Successfully",
                StatusCodes.Status200OK,
                _mapper.Map<UserInfoResponse>(resultDto)));
        }

        [HttpPatch("resend-verification-code")]
        [Consumes("application/json")]
        [Produces("application/json")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [MapToApiVersion(1)]
        public async Task<IActionResult> ResendEmailVerificationCode(ResendEmailVerificationCodeVm body)
        {
            await _authUseCase.ResendVerificationEmailAsync(body.Email);

            return Ok(ApiResponse<UserInfoResponse>.SuccessResponse(
                "Email Verification Code have been sent",
                StatusCodes.Status200OK));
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
