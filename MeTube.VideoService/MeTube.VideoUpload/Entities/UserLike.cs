namespace MeTube.Web.Entities{
    public class UserLike
    {
        public int userId { get; set; } = 0;
        public string Email { get; set; } = "";
/// <summary>
/// Constructor for UserLike returns a UserLike object with the userId and email
/// </summary>
/// <param name="_userId"></param>
/// <param name="_email"></param>
        public UserLike(int _userId, string _email)
        {
            this.userId = _userId;
            this.Email = _email;
        }
        public UserLike() { }
    }
}