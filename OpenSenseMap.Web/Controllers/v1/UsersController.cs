using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
using ServiceContracts;
using ServiceContracts.DTO;
using System.Security.Claims;

namespace OpenSenseMap.Web.Controllers.v1
{
    [ApiVersion("1.0")]
    [Route("api/v{api-version:apiVersion}/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly IUserRegistration _userRegistration;
        private readonly IUserAuthentication _userAuthentication;
        private readonly IUserSignOut _userSignOut;

        public UsersController(IUserRegistration userRegistration, IUserAuthentication userAuthentication, IUserSignOut userSignOut)
        {
            _userRegistration = userRegistration;
            _userAuthentication = userAuthentication;
            _userSignOut = userSignOut;
        }

        [HttpPost("RegisterUser")]
        public async Task<IActionResult> RegisterUser([FromBody] RegisterUserRequest registerUserRequest)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var response = await _userRegistration.RegisterUser(registerUserRequest);
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpPost("Login")]
        public async Task<IActionResult> Login([FromBody] SignInUserRequest signInUserRequest)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var response = await _userAuthentication.SignInUser(signInUserRequest);
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpPost("Logout")]
        public async Task<IActionResult> Logout([FromBody] SignOutUserRequest signOutUserRequest)
        {
            var email = User.FindFirst(ClaimTypes.Email)?.Value;
            try
            {
                var response = await _userSignOut.SignOutUser(signOutUserRequest);
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
    }
}
