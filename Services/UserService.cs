using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

// BookingApp/Services/UserService.cs
using BookingApp.Domain.IRepositories;
using BookingApp.Domain.Models;
using System;

namespace BookingApp.Services
{
    public class UserService
    {
        private readonly IUserRepository _users;

        public UserService(IUserRepository users)
        {
            _users = users ?? throw new ArgumentNullException(nameof(users));
        }

        public User GetByUsername(string username)
        {
            if (string.IsNullOrWhiteSpace(username)) return null;
            return _users.GetByUsername(username);
        }

        public User GetById(int id) => _users.GetById(id);

        public bool UsernameExists(string username) => GetByUsername(username) != null;

        public User Create(User newUser)
        {
            if (newUser == null) throw new ArgumentNullException(nameof(newUser));
            if (string.IsNullOrWhiteSpace(newUser.Username))
                throw new ArgumentException("Username is required.");

            if (UsernameExists(newUser.Username))
                throw new InvalidOperationException("Username already taken.");

            _users.Add(newUser);
            return newUser;
        }
    }
}
