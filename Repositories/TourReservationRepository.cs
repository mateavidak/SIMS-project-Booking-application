using BookingApp.Domain.IRepositories;
using BookingApp.Domain.Models;
using BookingApp.Serializer;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BookingApp.Repositories
{
    public class TourReservationRepository : ITourReservationRepository
    {
        private const string FilePath = "../../../Resources/Data/tour_reservations.csv";
        private readonly Serializer<TourReservation> _serializer;
        private readonly TouristRepository _touristRepository;
        private List<TourReservation> _reservations;

        public TourReservationRepository()
        {
            _serializer = new Serializer<TourReservation>();
            _touristRepository = new TouristRepository();
            _reservations = _serializer.FromCSV(FilePath);
            Console.WriteLine($"Loaded {_reservations.Count} reservations from {FilePath}");
        }

        public TourReservation Save(TourReservation reservation)
        {
            try
            {
                Console.WriteLine($"=== STARTING SAVE RESERVATION ===");
                Console.WriteLine($"Reservation data: TourID={reservation.TourId}, TourStartTimeID={reservation.TourStartTimeId}");
                Console.WriteLine($"Number of tourists: {reservation.Tourists.Count}");

                if (reservation.TourReservationId == 0)
                {
                    reservation.TourReservationId = NextId();
                    Console.WriteLine($"Generated new reservation ID: {reservation.TourReservationId}");
                }

                // Sačuvaj turiste prvo
                Console.WriteLine($"=== SAVING TOURISTS ===");
                foreach (var tourist in reservation.Tourists)
                {
                    tourist.ReservationId = reservation.TourReservationId;
                    Console.WriteLine($"About to save tourist: {tourist.FirstName} {tourist.LastName}");

                    if (tourist.TouristId == 0)
                    {
                        tourist.TouristId = _touristRepository.NextId();
                        Console.WriteLine($"Generated tourist ID: {tourist.TouristId}");
                    }

                    var savedTourist = _touristRepository.Save(tourist);
                    Console.WriteLine($"Saved tourist: {savedTourist.FirstName} (ID: {savedTourist.TouristId})");
                }

                // Sačuvaj rezervaciju
                Console.WriteLine($"=== SAVING RESERVATION ===");
                _reservations = _serializer.FromCSV(FilePath);
                Console.WriteLine($"Current reservations count before add: {_reservations.Count}");

                _reservations.Add(reservation);
                Console.WriteLine($"Current reservations count after add: {_reservations.Count}");

                _serializer.ToCSV(FilePath, _reservations);
                Console.WriteLine($"Called ToCSV for file: {FilePath}");

                // Proveri da li je stvarno sačuvano
                var reloadedReservations = _serializer.FromCSV(FilePath);
                Console.WriteLine($"After save, file contains {reloadedReservations.Count} reservations");

                Console.WriteLine($"=== SAVE COMPLETED SUCCESSFULLY ===");
                return reservation;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ERROR in Save: {ex.Message}");
                Console.WriteLine($"Stack trace: {ex.StackTrace}");
                throw;
            }
        }

        public TourReservation Update(TourReservation reservation)
        {
            try
            {
                _reservations = _serializer.FromCSV(FilePath);
                var index = _reservations.FindIndex(r => r.TourReservationId == reservation.TourReservationId);

                if (index >= 0)
                {
                    _reservations[index] = reservation;
                    _serializer.ToCSV(FilePath, _reservations);

                    // Ažuriraj turiste
                    foreach (var tourist in reservation.Tourists)
                    {
                        _touristRepository.Update(tourist);
                    }

                    Console.WriteLine($"Updated reservation ID: {reservation.TourReservationId}");
                }
                else
                {
                    Console.WriteLine($"Reservation ID {reservation.TourReservationId} not found for update");
                }

                return reservation;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error updating reservation: {ex.Message}");
                throw;
            }
        }

        public void Delete(TourReservation reservation)
        {
            try
            {
                _reservations = _serializer.FromCSV(FilePath);
                var removed = _reservations.RemoveAll(r => r.TourReservationId == reservation.TourReservationId);

                if (removed > 0)
                {
                    _serializer.ToCSV(FilePath, _reservations);

                    // Obriši povezane turiste
                    foreach (var tourist in reservation.Tourists)
                    {
                        _touristRepository.Delete(tourist);
                    }

                    Console.WriteLine($"Deleted {removed} reservation(s) with ID: {reservation.TourReservationId}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error deleting reservation: {ex.Message}");
                throw;
            }
        }

        public void SaveAll(List<TourReservation> reservations)
        {
            try
            {
                _serializer.ToCSV(FilePath, reservations);
                Console.WriteLine($"Saved all {reservations.Count} reservations");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error saving all reservations: {ex.Message}");
                throw;
            }
        }

        public List<TourReservation> GetAll()
        {
            try
            {
                _reservations = _serializer.FromCSV(FilePath);

                // Učitaj turiste za svaku rezervaciju
                foreach (var reservation in _reservations)
                {
                    reservation.Tourists = _touristRepository.GetByReservationId(reservation.TourReservationId);
                }

                return _reservations;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting all reservations: {ex.Message}");
                return new List<TourReservation>();
            }
        }

        public TourReservation GetById(int id)
        {
            try
            {
                _reservations = _serializer.FromCSV(FilePath);
                var reservation = _reservations.FirstOrDefault(r => r.TourReservationId == id);

                if (reservation != null)
                {
                    reservation.Tourists = _touristRepository.GetByReservationId(id);
                }

                return reservation;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting reservation by ID {id}: {ex.Message}");
                return null;
            }
        }

        public int NextId()
        {
            try
            {
                _reservations = _serializer.FromCSV(FilePath);
                if (_reservations.Count < 1)
                {
                    return 1;
                }
                return _reservations.Max(r => r.TourReservationId) + 1;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting next ID: {ex.Message}");
                return 1;
            }
        }
    }
}