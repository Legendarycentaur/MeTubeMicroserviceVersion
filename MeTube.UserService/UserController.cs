using AutoMapper;
using MeTube.UserService.DTOs;
using MeTube.UserService.Entities;
using MeTube.UserService.Messages;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RabbitMQ.Client;
namespace MeTube.UserService
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IMapper _mapper;
        private IConnection _connection;
        private static List<User> users = new List<User>
        {
            new User { Id = 1, Email = "alice@example.com", Password = "1", RoleId = 1 },
            new User { Id = 2, Email = "bob@example.com", Password = "1", RoleId = 2 },
            new User { Id = 3, Email = "charlie@example.com", Password = "2", RoleId = 2 },
            new User { Id = 4, Email = "diana@example.com", Password = "2", RoleId = 1 }
        };
        public UserController(IMapper mapper)
        {
            _mapper = mapper;
            _= test();
        }
        private async Task test(){
            var factory = new ConnectionFactory();
            _connection = await factory.CreateConnectionAsync();
        }
        public async Task<ActionResult<UserIdentiferDTO>> GetIdentifierUser(string email, string password) //For login
        {
            var user = users.Where(x => x.Email == email && x.Password == password);

            if (!user.Any()) return NotFound();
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
            var user = users.FirstOrDefault(x => x.Id == userId);

            if (user == null) return NotFound();
            BasicUserDTO userDto = _mapper.Map<BasicUserDTO>(user);
            return Ok(userDto);

        }

        public async Task<ActionResult<BasicUserDTO>> GetFullUsers()
        {
            return Ok(users);
        }
        public async Task<ActionResult> CreateUser(CreateUserDTO createUserDTO)
        {
            User user = _mapper.Map<User>(createUserDTO);
            users.Add(user);
            return Ok(users);
        }
        public async Task<ActionResult> UpdateUser(CreateUserDTO createUserDTO)
        {
            User? user = _mapper.Map<User>(createUserDTO);

            User existingUser = users.FirstOrDefault(x => x.Email == user.Email && x.Password == user.Password);
            if(existingUser == null) return NotFound();
           
            existingUser = user;
            return Ok(users);
        }

        public async Task<ActionResult> DeleteUser(int userId)
        {
        
            User? existingUser = users.FirstOrDefault(x => x.Id == userId);
            if(existingUser == null) return NotFound();

            users.Remove(existingUser);
            var message = new UserDeletedMessage {Id = userId};
            // _connection.Publish(message, "userDeleted");
            return Ok(users);
        }
        // public async Task<IActionResult> Test(int userId, string[] fields){
        //     var user = _dbContext.Users.FindAsync(userId);

        //     var myDict = new Dictionary<string,object>();

        //     if(fields.Contains("email")) myDict["email"] = user.Email;
        //     if(fields.Contains("email")) myDict["email"] = user.Email;
        //     if(fields.Contains("email")) myDict["email"] = user.Email;
        //     if(fields.Contains("email")) myDict["email"] = user.Email;
        //     return Ok(myDict);
        // }
    }
}
