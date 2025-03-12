using System.ComponentModel.DataAnnotations;
using System.Data.Common;
using System.Security.Claims;
using System.Security.Principal;
using MeTube.Web.Entities;

namespace MeTube.Web.Entities
{
    public class UserLoginReturn
    {
        public int Id { get; set; }
        public string Role { get; set; } = string.Empty;
        public string Token { get; set; } = null!;
        public string Email { get; set;} = null!;
        public int ExpiresIn { get; set; } = 0;

        private UserLoginReturn(string email, string role, int id, string token)
        {
            this.Id = id;
            this.Role = role;
            this.Email = email;
            this.Token = token;
        }

        public UserLoginReturn(){}

        public static UserLoginReturn Create(User user, string token)
        {
            return new UserLoginReturn(user.Email, user.Role, user.Id, token);
        }

        public static UserLoginReturn CreateFromClaims(ClaimsIdentity identity, string token)
        {
            var role = identity.FindFirst(ClaimTypes.Role)?.Value;
            var email = identity.FindFirst(ClaimTypes.Name)?.Value;
            var id = identity.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return new UserLoginReturn(email , role , int.Parse(id), token);
        }
    }
}