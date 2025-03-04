using System.Net;
using AuthenticationService.Entities;
using AuthenticationService.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AuthenticationService.Controllers
{
    [Route("")]
    [ApiController]
    public class AuthenticationController : ControllerBase
    {
        private readonly IAuthentication _authenticationService;
        public AuthenticationController(IAuthentication authenticationService)
        {
            _authenticationService = authenticationService;
        }
        /// <summary>
        /// Used for logging in a user
        /// </summary>
        /// <param name="user"></param>
        /// <returns>Login result of type UserLoginReturn</returns>
        [HttpPost]
        public async Task<IActionResult> LoginUser([FromBody] User? user)
        {
            try
            {
                if (user == null) return BadRequest();

                AuthResult? loginResult = await _authenticationService.AuthenticateAsync(user);
                System.Console.WriteLine("StatusCode: " + loginResult.StatusCode);
                System.Console.WriteLine("Email: " + loginResult.User.Email);
                System.Console.WriteLine("Token: " + loginResult.User.Token);
                System.Console.WriteLine("ID: " + loginResult.User.Id);
                if (loginResult.StatusCode != HttpStatusCode.OK)  return StatusCode((int)loginResult.StatusCode);

                return Ok(loginResult);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
    }
}
