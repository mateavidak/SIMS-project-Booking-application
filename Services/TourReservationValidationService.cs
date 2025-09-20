using BookingApp.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingApp.Services
{
    public class TourReservationValidationService
    {
        public bool ValidatePeopleCount(string input, out int numberOfPeople, out string message)
        {
            if (int.TryParse(input, out numberOfPeople) && numberOfPeople > 0)
            {
                message = null;
                return true;
            }

            numberOfPeople = 0;
            message = "Please enter a valid number of people.";
            return false;
        }

        public bool ValidateEnteredTourists(int enteredCount, int expectedCount, out string message)
        {
            if (enteredCount != expectedCount)
            {
                message = $"You have entered {enteredCount} out of {expectedCount} people.";
                return false;
            }

            message = null;
            return true;
        }

        public bool ValidateTourStartTime(TourStartTime tourStartTime, out string message)
        {
            if (tourStartTime == null)
            {
                message = "Please select a tour time.";
                return false;
            }

            message = null;
            return true;
        }

        public bool ValidateCapacity(TourStartTime tourStartTime, int numberOfPeople, out string message, out bool shouldClose)
        {
            shouldClose = false;

            if (tourStartTime.EmptySpots == 0)
            {
                message = "Tour is fully booked.";
                return false;
            }

            if (numberOfPeople > tourStartTime.EmptySpots)
            {
                message = $"Unfortunately, there are only {tourStartTime.EmptySpots} available spots.\nDo you want to change the number of people?";
                return false;
            }

            message = null;
            return true;
        }
    }
}

