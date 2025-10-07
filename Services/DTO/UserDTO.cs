using System;
using System.ComponentModel;
using BookingApp.Domain.Models;

namespace BookingApp.Services.DTO
{
    public class UserDTO : INotifyPropertyChanged
    {
        public int Id { get; set; }

        private string username;
        public string Username
        {
            get => username;
            set { username = value; OnPropertyChanged(nameof(Username)); }
        }

        private string password;
        public string Password
        {
            get => password;
            set { password = value; OnPropertyChanged(nameof(Password)); }
        }

        private UserType type;
        public UserType Type
        {
            get => type;
            set { type = value; OnPropertyChanged(nameof(Type)); }
        }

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

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged(string prop)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));
        }
    }
}
