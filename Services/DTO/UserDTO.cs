using BookingApp.Domain.Models;

namespace BookingApp.Services.DTO
{
    public class UserDTO
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string Password { get; set; } 
        public UserType Type { get; set; }

        public UserDTO() { }

        public UserDTO(User user)
        {
            Id = user.Id;
            Username = user.Username;
            Password = user.Password;
            Type = user.Type;
        }

        public User ToUser()
        {
            return new User
            {
                Id = Id,
                Username = Username,
                Password = Password,
                Type = Type
            };
        }
    }
}
