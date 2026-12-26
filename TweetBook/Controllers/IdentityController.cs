using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ActionConstraints;
using System.Security.Principal;
using TweetBook.Contrracts.v1;
using TweetBook.Contrracts.v1.Requests;
using TweetBook.Contrracts.v1.Responses;
using TweetBook.Services;

namespace TweetBook.Controllers
{
    public class IdentityController : Controller
    {

        private readonly IIdentityService _identityService;

        public IdentityController(IIdentityService identityService)
        {
            _identityService = identityService;
        }

        [HttpPost(ApiRoutes.identity.Register)]
        public async Task<IActionResult> Register([FromBody] UserRegisterationRequest request)
        {
            if(!ModelState.IsValid)
            {
                return BadRequest(new AuthFailedResponse
                {
                    ErrorMessage = ModelState.Values.SelectMany(x => x.Errors.Select(y => y.ErrorMessage))
                });
            }

            var AuthResponse = await _identityService.RegisterAsync( request.Email, request.Password);

            if (!AuthResponse.Success)
            {
                return BadRequest(new AuthFailedResponse
                {
                    ErrorMessage = AuthResponse.Errors
                });
            }

            return Ok(new AuthSuccessResponse
            {
                Token = AuthResponse.Token,
                RefreshToken = AuthResponse.RefreshToken

            });
        }

        [HttpPost(ApiRoutes.identity.Login)]
        public async Task<IActionResult> Login([FromBody] UserLoginRequest request)
        {
            var AuthResponse = await _identityService.LoginAsync(request.Email, request.Password);

            if (!AuthResponse.Success)
            {
                return BadRequest(new AuthFailedResponse
                {
                    ErrorMessage = AuthResponse.Errors
                });
            }

            return Ok(new AuthSuccessResponse
            {
                Token = AuthResponse.Token,
                RefreshToken = AuthResponse.RefreshToken

            });
        }

        [HttpPost(ApiRoutes.identity.Refresh)]
        public async Task<IActionResult> Refresh([FromBody] RefreshTokenRequest request)
        {
            var AuthResponse = await _identityService.RefreshTokenAsync(request.Token, request.RefreshToken);

            if (!AuthResponse.Success)
            {
                return BadRequest(new AuthFailedResponse
                {
                    ErrorMessage = AuthResponse.Errors
                });
            }

            return Ok(new AuthSuccessResponse
            {
                Token = AuthResponse.Token,
                RefreshToken = AuthResponse.RefreshToken

            });
        }

    }
}
