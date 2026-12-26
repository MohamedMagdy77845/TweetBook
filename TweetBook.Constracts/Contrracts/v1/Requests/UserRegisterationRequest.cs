using System.ComponentModel.DataAnnotations;

namespace TweetBook.Contrracts.v1.Requests
{
    public class UserRegisterationRequest
    {
        [EmailAddress]
        public string Email { get; set; }
        public string Password { get; set; }
    }
}
