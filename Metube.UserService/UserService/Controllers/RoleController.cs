using MeTube.UserService.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UserService.Data;

namespace MeTube.UserService.Controllers
{
    [Route("")]
    [ApiController]
    public class RoleController : ControllerBase
    {
        private ApplicationDbContext _dbContext;
        public RoleController(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        /// <summary>
        /// Returns every user in the database
        /// </summary>
        /// <returns></returns>
        [HttpGet("roles")]
        public async Task<ActionResult> GetAllRoles()
        {
            //await _rabbitPublisher.PublishMessage("test");
            try
            {
                List<Role> roles = await _dbContext.Roles.ToListAsync();

                return Ok(roles);
            }
            catch (Exception)
            {
                return StatusCode(500);
            }
        }
    }
}
