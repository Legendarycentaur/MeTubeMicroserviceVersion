namespace MeTube.Web.Entities{
    public class UserLike
    {
        public int userId { get; set; } = 0;
        public string Email { get; set; } = "";

        public UserLike(int _userId, string _email)
        {
            this.userId = _userId;
            this.Email = _email;
        }
        public UserLike() { }
    }
}