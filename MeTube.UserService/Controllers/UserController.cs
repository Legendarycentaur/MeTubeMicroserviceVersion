using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using AutoMapper;
using MeTube.UserService.Data;
using MeTube.UserService.DTOs;
using MeTube.UserService.Entities;
using MeTube.UserService.Messages;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RabbitMQ.Client;
namespace MeTube.UserService
{
    [Route("[controller]")]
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
            User? user = _dbContext.Users.FirstOrDefault(x => x.Email == email && x.Password == password);

            if(user is null) return NotFound();
            UserIdentiferDTO userDto = _mapper.Map<UserIdentiferDTO>(user);
            return Ok(userDto);
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="userId"></param>
        /// <returns>Returns Email</returns>
        public async Task<ActionResult<BasicUserDTO>> GetBasicUser(int userId)
        {
            User? user = _dbContext.Users.FirstOrDefault(x => x.Id == userId);
            if (user == null) return NotFound();
            BasicUserDTO userDto = _mapper.Map<BasicUserDTO>(user);
            return Ok(userDto);
        }
        [HttpGet]
        public async Task<ActionResult<string>> GetFullUsers()
        {
            await _rabbitPublisher.PublishMessage("test");
            List<User> users = new List<User>();
            try{

              users = await _dbContext.Users.ToListAsync();
            }
            catch (Exception ex) {
                return Ok(ex.Message);
            }
            if(users.Count == 0) return Ok("No users");
            return Ok(users);
        }
        public async Task<ActionResult> CreateUser(CreateUserDTO createUserDTO)
        {
            User user = _mapper.Map<User>(createUserDTO);
            _dbContext.Users.Add(user);
            await _dbContext.SaveChangesAsync();
            return Ok();
        }
        public async Task<ActionResult> UpdateUser(CreateUserDTO createUserDTO)
        {
            User? user = _mapper.Map<User>(createUserDTO);

            User? existingUser = await _dbContext.Users.FirstOrDefaultAsync(x => x.Email == user.Email && x.Password == user.Password);
            if (existingUser == null) return NotFound();

            existingUser = user;
            await _dbContext.SaveChangesAsync();
            return Ok();
        }

        public async Task<ActionResult> DeleteUser(int userId)
        {

            User? existingUser = await _dbContext.Users.FirstOrDefaultAsync(x => x.Id == userId);
            if (existingUser == null) return NotFound();

            _dbContext.Users.Remove(existingUser);
            var message = new UserDeletedMessage { Id = userId };
            //await _rabbitPublisher.PublishMessage(message);

            return Ok();
        }

    }
}
