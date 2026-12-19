using Asp.Versioning;
using AutoMapper;
using Golazo.Backend.Application.Dtos;
using Golazo.Backend.Presentation.Responses;
using Golazo.Backend.Presentation.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Golazo.Backend.Application.UseCases.Admin.ConfirmAccount;
using Golazo.Backend.Application.UseCases.Admin.DeleteUser;
using Golazo.Backend.Application.UseCases.Admin.GetUnconfirmedAccounts;
using Golazo.Backend.Application.UseCases.Admin.GetUsers;

namespace Golazo.Backend.Presentation.Controllers
{
    [ApiVersion(1)]
    [ApiController]
    [Route("api/v{v:apiVersion}/[controller]")]
    public class AdminContorller : ControllerBase
    {
        private readonly ILogger<AdminContorller> _logger;
        private readonly IMapper _mapper;
        private readonly IGetUnconfirmedAccountsUseCase _getUnconfirmedAccountsUseCase;
        private readonly IConfirmAccountUseCase _confirmAccountUseCase;
        private readonly IDeleteUserUseCase _deleteUserUseCase;
        private readonly IGetUsersUseCase _getUsersUseCase;
        public AdminContorller(
            ILogger<AdminContorller> logger,
            IMapper mapper,
            IGetUnconfirmedAccountsUseCase getUnconfirmedAccountsUseCase,
            IConfirmAccountUseCase confirmAccountUseCase,
            IDeleteUserUseCase deleteUserUseCase,
            IGetUsersUseCase getUsersUseCase)
        {
            _logger = logger;
            _mapper = mapper;
            _getUnconfirmedAccountsUseCase = getUnconfirmedAccountsUseCase;
            _confirmAccountUseCase = confirmAccountUseCase;
            _deleteUserUseCase = deleteUserUseCase;
            _getUsersUseCase = getUsersUseCase;
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("unconfirmed-accounts")]
        [Produces("application/json")]
        [ProducesResponseType<PaginatedResultResponse<UserInfoResponse>>(StatusCodes.Status200OK)]
        [MapToApiVersion(1)]
        public async Task<IActionResult> GetUnConfirmedAccounts([FromQuery] UnconfirmedAccountFilterVm filter)
        {
            var resultDto = await _getUnconfirmedAccountsUseCase.ExecuteAsync(_mapper.Map<UnconfirmedAccountFilterDto>(filter));
            return Ok(ApiResponse<PaginatedResultResponse<UserInfoResponse>>.SuccessResponse(
                "Successfully retrieving unconfirmed account",
                StatusCodes.Status200OK,
                _mapper.Map<PaginatedResultResponse<UserInfoResponse>>(resultDto)));
        }

        [Authorize(Roles = "Admin")]
        [HttpPatch("confirm-account/{userId}")]
        [Produces("application/json")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [MapToApiVersion(1)]
        public async Task<IActionResult> ConfirmAccount([FromRoute] Guid userId)
        {
            await _confirmAccountUseCase.ExecuteAsync(userId);
            return NoContent();
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("users/{userId}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public async Task<IActionResult> DeleteUser([FromRoute] Guid userId)
        {
            await _deleteUserUseCase.ExecuteAsync(userId);
            return NoContent();
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("users")]
        [ProducesResponseType<PaginatedResultResponse<UserInfoResponse>>(StatusCodes.Status200OK)]
        [MapToApiVersion(1)]
        public async Task<IActionResult> GetUsers([FromQuery] UserFilterVm filter)
        {
            var resultDto = await _getUsersUseCase.ExecuteAsync(_mapper.Map<UserFilterDto>(filter));
            return Ok(ApiResponse<PaginatedResultResponse<UserInfoResponse>>.SuccessResponse(
               "Successfully retrieving users",
               StatusCodes.Status200OK,
               _mapper.Map<PaginatedResultResponse<UserInfoResponse>>(resultDto)));
        }
    }
}
