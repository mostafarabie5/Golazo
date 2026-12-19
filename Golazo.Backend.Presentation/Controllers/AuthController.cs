using Asp.Versioning;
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
using Golazo.Backend.Application.UseCases.Auth.ConfirmEmail;
using Golazo.Backend.Application.UseCases.Auth.LoginUser;
using Golazo.Backend.Application.UseCases.Auth.RegisterFan;
using Golazo.Backend.Application.UseCases.Auth.RegisterManager;
using Golazo.Backend.Application.UseCases.Auth.ResendVerificationEmail;

namespace Golazo.Backend.Presentation.Controllers
{
    [ApiVersion(1)]
    [ApiController]
    [Route("api/v{v:apiVersion}/[controller]")]

    public class AuthController : ControllerBase
    {
        private readonly IRegisterFanUseCase _registerFanUseCase;
        private readonly IRegisterManagerUseCase _registerManagerUseCase;
        private readonly ILoginUserUseCase _loginUserUseCase;
        private readonly IConfirmEmailUseCase _confirmEmailUseCase;
        private readonly IResendVerificationEmailUseCase _resendVerificationEmailUseCase;
        private readonly ILogger<AuthController> _logger;
        private readonly IMapper _mapper;
        private readonly IConfiguration _configuration;

        public AuthController(
            IRegisterFanUseCase registerFanUseCase,
            IRegisterManagerUseCase registerManagerUseCase,
            ILoginUserUseCase loginUserUseCase,
            IConfirmEmailUseCase confirmEmailUseCase,
            IResendVerificationEmailUseCase resendVerificationEmailUseCase,
            ILogger<AuthController> logger,
            IMapper mapper,
            IConfiguration configuration)
        {
            _registerFanUseCase = registerFanUseCase;
            _registerManagerUseCase = registerManagerUseCase;
            _loginUserUseCase = loginUserUseCase;
            _confirmEmailUseCase = confirmEmailUseCase;
            _resendVerificationEmailUseCase = resendVerificationEmailUseCase;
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
            var signupDto = await _registerFanUseCase.ExecuteAsync(_mapper.Map<SignUpDto>(body));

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
            var signupDto = await _registerManagerUseCase.ExecuteAsync(_mapper.Map<SignUpDto>(body));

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
            var resultDto = await _loginUserUseCase.ExecuteAsync(_mapper.Map<LoginUserDto>(body));

            int expiredDuration = _configuration.GetValue<int>("Tokens:AuthTokenDays");

            var cookie = new CookieOptions
            {
                HttpOnly = true,
                Expires = DateTimeOffset.UtcNow.AddDays(expiredDuration),
                Secure = true,
                SameSite = SameSiteMode.None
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
            var resultDto = await _confirmEmailUseCase.ExecuteAsync(_mapper.Map<ConfirmEmailDto>(body));
            int expiredDuration = _configuration.GetValue<int>("Tokens:AuthTokenDays");

            var cookie = new CookieOptions
            {
                HttpOnly = true,
                Expires = DateTimeOffset.UtcNow.AddDays(expiredDuration),
                Secure = true,
                SameSite = SameSiteMode.None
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
            await _resendVerificationEmailUseCase.ExecuteAsync(body.Email);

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
