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
        public async Task<ActionResult> Get(){
            return Ok("Working");
        }
        /// <summary>
        /// Used for logging in a user
        /// </summary>
        /// <param name="user"></param>
        /// <returns>Login result of type UserLoginReturn</returns>
        [HttpPost]
        public async Task<IActionResult> LoginUser([FromBody] User? user)
        {
            System.Console.WriteLine("ENTERED METHOD");
            try
            {
                if (user != null)
                {
                    var loginResult = await _authenticationService.AuthenticateAsync(user);
                    
                    if (loginResult != null)
                    {
                        return Ok(loginResult);
                    }
                    return NotFound();
                }
                else
                    return BadRequest();

            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
    }
}
