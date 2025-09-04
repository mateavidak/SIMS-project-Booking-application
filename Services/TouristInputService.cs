using BookingApp.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingApp.Services
{
    public class TouristInputService
    {
        private int _currentTouristId;

        public TouristInputService(int startingId = 1)
        {
            _currentTouristId = startingId;
        }

        public (bool success, Tourists turist, string message) TryCreateTourist(string name, string surname, string ageText)
        {
            name = name?.Trim();
            surname = surname?.Trim();

            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(surname))
                return (false, null, "All fields must be filled.");

            if (!int.TryParse(ageText, out int age) || age <= 0)
                return (false, null, "Please enter a valid age.");

            var turist = new Tourists
            {
                TouristId = GenerateUniqueTouristId(),
                FirstName = name,
                LastName = surname,
                Age = age
            };

            return (true, turist, null);
        }

        private int GenerateUniqueTouristId() => _currentTouristId++;
    }
}

