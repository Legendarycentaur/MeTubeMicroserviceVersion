// Purpose: Contains the UserDTO class which is used to transfer user data between the client and server.
namespace MeTube.Web.Entities
{
    public class UserDTO
    {
        public int? Id { get; set; } = 0;
        public string Email { get; set; } = null!;
        public string Password { get; set; } = null!;
        public string Role { get; set; } = null;
                
    }
}
