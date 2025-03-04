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

        [HttpGet("identifier")]
        public async Task<ActionResult<UserIdentiferDTO>> GetIdentifierUser(string email, string password)
        {
            var cancellationTokenSource = new CancellationTokenSource(TimeSpan.FromSeconds(4));
            var cancellationToken = cancellationTokenSource.Token;
            try
            {
                User? user = await _dbContext.Users.Include(x => x.Role).FirstOrDefaultAsync(x => x.Email == email && x.Password == password, cancellationToken);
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
        /// <summary>
        /// 
        /// </summary>
        /// <param name="userId"></param>
        /// <returns>Returns Email</returns>
        public async Task<ActionResult<BasicUserDTO>> GetBasicUser(int userId)
        {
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
        [HttpGet("getuser")]
        public async Task<ActionResult> GetFullUser(int userId)
        {
            try
            {
                User? user = await _dbContext.Users.FirstOrDefaultAsync(x => x.Id == userId);
                if (user is null) return NotFound();
                return Ok(user);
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
        [HttpGet]
        public async Task<ActionResult> GetAllUsers(int pageNumber = 1)
        {
            //await _rabbitPublisher.PublishMessage("test");
            try
            {
                List<User> users = await _dbContext.Users
                .Skip((pageNumber - 1) * 10)
                .Take(10).ToListAsync();

                return Ok(users);
            }
            catch (Exception)
            {
                return StatusCode(500);
            }
        }
        [HttpPost]
        public async Task<ActionResult> CreateUser(CreateUserDTO createUserDTO)
        {
            try
            {

                User user = _mapper.Map<User>(createUserDTO);
                _dbContext.Users.Add(user);
                await _dbContext.SaveChangesAsync();
                return Ok();
            }
            catch (Exception)
            {
                return StatusCode(500);
            }
        }
        [HttpPut]
        public async Task<ActionResult> UpdateUser(CreateUserDTO createUserDTO)
        {
            try
            {
                User? user = _mapper.Map<User>(createUserDTO);
                User? existingUser = await _dbContext.Users.FirstOrDefaultAsync(x => x.Email == user.Email && x.Password == user.Password);
                if (existingUser == null) return NotFound();

                existingUser = user;
                await _dbContext.SaveChangesAsync();
                return Ok();
            }
            catch (Exception)
            {
                return StatusCode(500);
            }
        }
        [HttpDelete]
        public async Task<ActionResult> DeleteUser(int userId)
        {
            try
            {
                User? existingUser = await _dbContext.Users.FirstOrDefaultAsync(x => x.Id == userId);
                if (existingUser == null) return NotFound();

                _dbContext.Users.Remove(existingUser);
                var message = new UserDeletedMessage { Id = userId };
                await _rabbitPublisher.PublishMessage(message);

                return Ok();
            }
            catch (Exception)
            {
                return StatusCode(500);
            }
        }

    }
}
