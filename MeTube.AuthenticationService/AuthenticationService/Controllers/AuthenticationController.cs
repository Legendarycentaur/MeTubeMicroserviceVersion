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
        [HttpGet]
        public async Task<IActionResult> HealthCheck(){
            return Ok("Healthy");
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
                Console.WriteLine("Trying to log in"); 
                if (user == null) return BadRequest();
                AuthResult? loginResult = await _authenticationService.AuthenticateAsync(user);
                Console.WriteLine("Tried to Authenticate"); 
                if(loginResult == null) Console.WriteLine("Loginresult is null");
                System.Console.WriteLine("LoginResult: " + loginResult.StatusCode);
                if (loginResult.StatusCode != HttpStatusCode.OK)  return StatusCode((int)loginResult.StatusCode);
                return Ok(loginResult);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet("token")]
        public async Task<IActionResult> GetToken()
        {
            string token = await _authenticationService.GetToken();
            return token != null ? Ok(new
            {
                token
            }) : Unauthorized();
        }
    }
}
