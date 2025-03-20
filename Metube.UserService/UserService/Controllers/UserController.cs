using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using AutoMapper;
using UserService.Data;
using UserService.DTOs;
using UserService.Entities;
using UserService.Messages;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RabbitMQ.Client;
using System.Diagnostics;
using MeTube.UserService.DTOs;
namespace UserService
{
    [Route("")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IMapper _mapper;
        private ApplicationDbContext _dbContext;
        private readonly RabbitPublisher _rabbitPublisher;

        public UserController(IMapper mapper, ApplicationDbContext dbContext, RabbitPublisher publisher)
        {
            _mapper = mapper;
            _dbContext = dbContext;
            _rabbitPublisher = publisher;
        }

        [HttpGet]
        public async Task<ActionResult> HealthCheck()
        {
            var message = new UserDeletedMessage { Id = 1 };
            await _rabbitPublisher.PublishMessage("deleted", message);
            return Ok("Healthy");
        }

        [HttpGet("identifier")]
        public async Task<ActionResult<UserIdentiferDTO>> GetIdentifierUser(string email, string password)
        {

            try
            {
                User? user = await _dbContext.Users.Include(x => x.Role).FirstOrDefaultAsync(x => x.Email == email && x.Password == password);
                if (user is null) return Unauthorized("Invalid Credentials");
                UserIdentiferDTO userDTO = _mapper.Map<UserIdentiferDTO>(user);
                return Ok(userDTO);
            }
            catch (OperationCanceledException)
            {
                return StatusCode(504);
            }
            catch (Exception)
            {
                return StatusCode(500);
            }
        }

        [HttpGet("GetUserIdOnEmail/{email}")]
        public async Task<ActionResult<BasicUserDTO>> GetUserIdOnEmail([FromRoute] string email)
        {
            int userid = await _dbContext.Users.Where(x => x.Email == email).Select(x => x.Id).FirstOrDefaultAsync();
            if (userid == default) return NotFound();
            return Ok(userid);
        }


        /// <summary>
        /// Testing 5
        /// </summary>
        /// <param name="userId"></param>
        /// <returns>Returns Email</returns>
        [HttpGet("getbasicuser/{userId}")]
        public async Task<ActionResult<BasicUserDTO>> GetBasicUser([FromRoute] int userId)
        {
            Console.WriteLine("GetBasicUser:" + userId);
            try
            {
                User? user = _dbContext.Users.FirstOrDefault(x => x.Id == userId);
                if (user == null) return NotFound();
                BasicUserDTO userDto = _mapper.Map<BasicUserDTO>(user);
                return Ok(userDto);
            }
            catch (Exception)
            {
                return StatusCode(500);
            }
        }
        [HttpGet("getuser/{userId}")]
        public async Task<ActionResult> GetFullUser(int userId)
        {
            try
            {
                User? user = await _dbContext.Users.Include(x => x.Role).FirstOrDefaultAsync(x => x.Id == userId);
                if (user is null) return NotFound();
                return Ok(_mapper.Map<UserDTO>(user));
            }
            catch (Exception)
            {
                return StatusCode(500);
            }
        }

        /// <summary>
        /// Returns every user in the database
        /// </summary>
        /// <returns></returns>
        [HttpGet("getusers")]
        public async Task<ActionResult> GetAllUsers(int pageNumber = 1)
        {
            try
            {
                List<User> users = await _dbContext.Users.Include(x => x.Role)
                .Skip((pageNumber - 1) * 10)
                .Take(10).ToListAsync();
                List<UserDTO> userDTOs = _mapper.Map<List<UserDTO>>(users);
                return Ok(userDTOs);
            }
            catch (Exception)
            {
                return StatusCode(500);
            }
        }

        /// <summary>
        /// Used to create a user
        /// </summary>
        /// <param name="user"></param>
        /// <returns>If it worked or not </returns>
        [HttpPost]
        public async Task<IActionResult> CreateUser([FromBody] CreateUserDTO? userDto) // creates users with given details. 
        {
            try
            {
                if (userDto != null)
                {
                    bool userExists = await _dbContext.Users.AnyAsync(x => x.Email == userDto.Email);
                    User user = Entities.User.Create(userDto.Email, userDto.Password, int.Parse(userDto.Role));
                    if (!userExists)
                    {
                        user.Role = null;
                        var result = await _dbContext.Users.AddAsync(user);
                        await _dbContext.SaveChangesAsync();
                        return Ok(result.Entity);
                    }
                }
                return BadRequest();
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }

        }

        [HttpPut]
        public async Task<ActionResult> UpdateUser(CreateUserDTO createUserDTO)
        {
            try
            {
                User? user = _mapper.Map<User>(createUserDTO);
                if(user is null) System.Console.WriteLine("User is null");
                User? existingUser = await _dbContext.Users.FirstOrDefaultAsync(x => x.Email == user.Email && x.Password == user.Password);
                if (existingUser == null) return NotFound();
                System.Console.WriteLine("User Exists with User ID: " + existingUser.Id);
                System.Console.WriteLine("New RoleID: " + user.RoleId);
                existingUser.Email = user.Email;
                existingUser.Password = user.Password;
                existingUser.RoleId = user.RoleId;
                await _dbContext.SaveChangesAsync();
                var message = new UserDeletedMessage { Id = existingUser.Id };
                await _rabbitPublisher.PublishMessage("updated", message);

                return Ok("User Updated");
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
        [HttpDelete("/{userId}")]
        public async Task<ActionResult> DeleteUser(int userId)
        {
            try
            {
                User? existingUser = await _dbContext.Users.FirstOrDefaultAsync(x => x.Id == userId);
                if (existingUser == null) return NotFound();

                _dbContext.Users.Remove(existingUser);
                var message = new UserDeletedMessage { Id = existingUser.Id };
                await _rabbitPublisher.PublishMessage("deleted", message);
                Console.WriteLine(message.Id.ToString());
                await _dbContext.SaveChangesAsync();
                return Ok();
            }
            catch (Exception)
            {
                return StatusCode(500);
            }
        }

    }
}
